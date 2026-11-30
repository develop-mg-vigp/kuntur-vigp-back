using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace WSPlataforma.Util
{
    public sealed class UserImpersonation : IDisposable
    {
        private IntPtr _userHandle = IntPtr.Zero;

        private const int LOGON32_LOGON_NEW_CREDENTIALS = 9;
        private const int LOGON32_PROVIDER_DEFAULT = 0;

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool LogonUser(string lpszUsername, string lpszDomain, string lpszPassword, int dwLogonType, int dwLogonProvider, out IntPtr phToken);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool ImpersonateLoggedOnUser(IntPtr hToken);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool RevertToSelf();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        public UserImpersonation(string domain, string username, string password)
        {
            if (!LogonUser(username, domain, password, LOGON32_LOGON_NEW_CREDENTIALS, LOGON32_PROVIDER_DEFAULT, out _userHandle))
            {
                int err = Marshal.GetLastWin32Error();
                throw new Win32Exception(err, "LogonUser failed");
            }

            if (!ImpersonateLoggedOnUser(_userHandle))
            {
                int err = Marshal.GetLastWin32Error();
                CloseHandle(_userHandle);
                _userHandle = IntPtr.Zero;
                throw new Win32Exception(err, "ImpersonateLoggedOnUser failed");
            }
        }

        public void Dispose()
        {
            RevertToSelf();
            if (_userHandle != IntPtr.Zero)
            {
                CloseHandle(_userHandle);
                _userHandle = IntPtr.Zero;
            }
        }
    }
}