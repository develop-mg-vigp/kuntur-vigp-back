using System;
using System.Globalization;

namespace WSPlataforma.Util
{
    public class FileSecurityService
    {
        internal static long MbToBytesOrDefault(string mbValue, int defaultMb)
        {
            decimal mb;
            if (!decimal.TryParse((mbValue ?? string.Empty).Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out mb))
            {
                decimal.TryParse((mbValue ?? string.Empty).Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out mb);
            }

            if (mb <= 0)
            {
                mb = defaultMb;
            }

            return (long)(mb * 1024m * 1024m);
        }

        internal static string BytesToMb(long bytes)
        {
            decimal mb = bytes / (1024m * 1024m);
            return Math.Round(mb, 2).ToString(CultureInfo.InvariantCulture);
        }
    }
}
