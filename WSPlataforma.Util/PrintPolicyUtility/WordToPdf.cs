using Microsoft.Office.Interop.Word;
using System;
using System.Runtime.InteropServices;

namespace WSPlataforma.Util.PrintPolicyUtility
{
    public class WordToPdf
    {
        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool ImpersonateLoggedOnUser(IntPtr hToken);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool RevertToSelf();

        public void Convert(string wordFileName, string pdfFileName)
        {
            Microsoft.Office.Interop.Word.Application _Word = null;
            Document doc = null;
            bool isImpersonated = false;

            try
            {
                IntPtr token = new ActiveDirectoryHelper2().GetAuthenticationHandle("materiagris3", "Pr0t3ct4$$", "protecta.com.pe");
                isImpersonated = ImpersonateLoggedOnUser(token);

                _Word = new Microsoft.Office.Interop.Word.Application();
                object _MissingValue = System.Reflection.Missing.Value;

                _Word.Visible = false;
                _Word.ScreenUpdating = false;

                object filename = wordFileName;
                doc = _Word.Documents.Open(ref filename, ref _MissingValue,
                  ref _MissingValue, ref _MissingValue, ref _MissingValue, ref _MissingValue, ref _MissingValue,
                  ref _MissingValue, ref _MissingValue, ref _MissingValue, ref _MissingValue, ref _MissingValue,
                  ref _MissingValue, ref _MissingValue, ref _MissingValue, ref _MissingValue);

                doc.Activate();

                object outputFileName = pdfFileName;
                object fileFormat = WdSaveFormat.wdFormatPDF;

                doc.SaveAs(ref outputFileName,
                  ref fileFormat, ref _MissingValue, ref _MissingValue,
                  ref _MissingValue, ref _MissingValue, ref _MissingValue, ref _MissingValue,
                  ref _MissingValue, ref _MissingValue, ref _MissingValue, ref _MissingValue,
                  ref _MissingValue, ref _MissingValue, ref _MissingValue, ref _MissingValue);

                object saveChanges = WdSaveOptions.wdDoNotSaveChanges;
                doc.Close(ref saveChanges, ref _MissingValue, ref _MissingValue);
                _Word.Quit(ref _MissingValue, ref _MissingValue, ref _MissingValue);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (OperatingSystem.IsWindows())
                {
                    if (doc != null) Marshal.ReleaseComObject(doc);
                    if (_Word != null) Marshal.ReleaseComObject(_Word);
                    if (isImpersonated) RevertToSelf();
                }
            }
        }

        public bool Valida(string pathFile)
        {
            try
            {
                Microsoft.Office.Interop.Word.Application app = GetActiveWordApplication();
                if (app == null) return true;

                foreach (Microsoft.Office.Interop.Word.Document d in app.Documents)
                {
                    if (d.FullName.ToLower() == pathFile.ToLower())
                    {
                        object saveOption = Microsoft.Office.Interop.Word.WdSaveOptions.wdDoNotSaveChanges;
                        object originalFormat = Microsoft.Office.Interop.Word.WdOriginalFormat.wdOriginalDocumentFormat;
                        object routeDocument = false;
                        d.Close(ref saveOption, ref originalFormat, ref routeDocument);
                        return true;
                    }
                }
            }
            catch
            {
                return true;
            }

            return true;
        }

        private Microsoft.Office.Interop.Word.Application GetActiveWordApplication()
        {
            try
            {
                CLSIDFromProgID("Word.Application", out Guid clsid);
                GetActiveObject(ref clsid, IntPtr.Zero, out object obj);
                return obj as Microsoft.Office.Interop.Word.Application;
            }
            catch
            {
                return null;
            }
        }

        [DllImport("ole32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int CLSIDFromProgID(string lpszProgID, out Guid clsid);

        [DllImport("oleaut32.dll", PreserveSig = false)]
        private static extern void GetActiveObject(ref Guid rclsid, IntPtr pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);
    }

    public class ActiveDirectoryHelper2
    {
        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool LogonUser(
            string lpszUsername,
            string lpszDomain,
            string lpszPassword,
            int dwLogonType,
            int dwLogonProvider,
            out IntPtr phToken
            );

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseHandle(IntPtr hObject);

        public static bool Authenticate(string userName, string password, string domain)
        {
            IntPtr token;
            LogonUser(userName, domain, password, 2, 0, out token);
            bool isAuthenticated = token != IntPtr.Zero;
            CloseHandle(token);
            return isAuthenticated;
        }

        public IntPtr GetAuthenticationHandle(string userName, string password, string domain)
        {
            IntPtr token;
            LogonUser(userName, domain, password, 9, 0, out token);
            return token;
        }
    }
}