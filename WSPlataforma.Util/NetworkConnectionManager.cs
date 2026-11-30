using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace WSPlataforma.Util
{
    public sealed class NetworkConnectionManager : IDisposable
    {
        private static readonly Lazy<NetworkConnectionManager> _instance =
            new Lazy<NetworkConnectionManager>(() => new NetworkConnectionManager());

        public static NetworkConnectionManager Instance => _instance.Value;

        private class ConnectionInfo
        {
            public int RefCount = 0;
            public string Username;
            public string Password;
            public string LocalDrive;
            public bool IsPersistent = false;
        }

        private readonly ConcurrentDictionary<string, ConnectionInfo> _connections =
            new ConcurrentDictionary<string, ConnectionInfo>();

        private readonly Mutex _globalMutex = new Mutex(false, @"Global\NAS_Connection_Mutex");
        private bool _disposed = false;

        [DllImport("mpr.dll")]
        private static extern int WNetAddConnection2(ref NETRESOURCE netResource,
                                                   string password,
                                                   string username,
                                                   int flags);

        [DllImport("mpr.dll")]
        private static extern int WNetCancelConnection2(string name, int flags, bool force);

        [StructLayout(LayoutKind.Sequential)]
        private struct NETRESOURCE
        {
            public int dwScope;
            public int dwType;
            public int dwDisplayType;
            public int dwUsage;
            public string lpLocalName;
            public string lpRemoteName;
            public string lpComment;
            public string lpProvider;
        }

        private NetworkConnectionManager() { }

        public IDisposable Connect(string networkPath, string username, string password, string localDrive = null, bool makePersistent = true)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(NetworkConnectionManager));

            bool mutexAcquired = false;
            try
            {
                mutexAcquired = _globalMutex.WaitOne(TimeSpan.FromSeconds(30));
                if (!mutexAcquired)
                    LogControl.save("NetworkConnectionManager", $"No se pudo adquirir acceso exclusivo al recurso NAS", "3");


                ConnectionInfo conn = _connections.GetOrAdd(networkPath, key => new ConnectionInfo
                {
                    Username = username,
                    Password = password,
                    LocalDrive = localDrive,
                    IsPersistent = makePersistent
                });

                lock (conn)
                {
                    if (conn.RefCount == 0 || !conn.IsPersistent)
                    {
                        NETRESOURCE netResource = new NETRESOURCE
                        {
                            dwType = 1,
                            lpLocalName = localDrive,
                            lpRemoteName = networkPath
                        };

                        int flags = makePersistent ? 0x1 | 0x800 : 0;
                        int result = WNetAddConnection2(ref netResource, password, username, flags);

                        if (result != 0 && result != 1219)
                        {
                            LogControl.save("NetworkConnectionManager", $"Error al conectar al recurso de red ({result}).", "3");
                        }

                        conn.IsPersistent = makePersistent;
                    }

                    conn.RefCount++;
                }

                if (makePersistent)
                    return new NoOpDisposable();
                else
                    return new ConnectionHandle(this, networkPath);
            }
            finally
            {
                if (mutexAcquired)
                    _globalMutex.ReleaseMutex();
            }
        }

        private void Disconnect(string networkPath, bool force = false)
        {
            bool mutexAcquired = false;
            try
            {
                mutexAcquired = _globalMutex.WaitOne(TimeSpan.FromSeconds(30));
                if (!mutexAcquired)
                    return;

                if (_connections.TryGetValue(networkPath, out ConnectionInfo conn))
                {
                    lock (conn)
                    {
                        conn.RefCount--;
                        if (conn.RefCount <= 0 && (!conn.IsPersistent || force))
                        {
                            WNetCancelConnection2(networkPath, 0, true);
                            _connections.TryRemove(networkPath, out _);
                        }
                    }
                }
            }
            finally
            {
                if (mutexAcquired)
                    _globalMutex.ReleaseMutex();
            }
        }

        public bool EnsureConnected(string networkPath)
        {
            try
            {
                // Verificación más robusta que solo Directory.Exists
                return Directory.EnumerateFiles(networkPath).Any();
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                try
                {
                    // Forzar desconexión de todas las conexiones al destruir el manager
                    foreach (var networkPath in _connections.Keys)
                    {
                        Disconnect(networkPath, force: true);
                    }
                    _globalMutex?.Dispose();
                }
                catch (Exception ex)
                {
                    LogControl.save("NetworkConnectionManager", $"Error al Dispose ({ex}).", "3");
                }
            }
        }

        private class ConnectionHandle : IDisposable
        {
            private readonly NetworkConnectionManager _manager;
            private readonly string _networkPath;
            private bool _disposed = false;

            public ConnectionHandle(NetworkConnectionManager manager, string path)
            {
                _manager = manager;
                _networkPath = path;
            }

            public void Dispose()
            {
                if (!_disposed)
                {
                    _manager.Disconnect(_networkPath);
                    _disposed = true;
                }
            }
        }

        private class NoOpDisposable : IDisposable
        {
            public void Dispose() { /* Intencionalmente no hacer nada */ }
        }
    }
}
