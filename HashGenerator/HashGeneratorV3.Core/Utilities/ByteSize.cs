using System.Globalization;

namespace HashGeneratorV3.Core.Utilities;

public static class ByteSize
{
    private static readonly string[] Units = { "B", "KB", "MB", "GB", "TB" };

    /// <summary>Formatta una dimensione (base 1024), es. "1.5 MB".</summary>
    public static string Format(long bytes, IFormatProvider? provider = null)
    {
        if (bytes < 0) bytes = 0;

        double value = bytes;
        int unit = 0;
        while (value >= 1024 && unit < Units.Length - 1)
        {
            value /= 1024;
            unit++;
        }

        return unit == 0
            ? bytes.ToString(CultureInfo.InvariantCulture) + " B"
            : string.Format(provider ?? CultureInfo.CurrentCulture, "{0:0.0} {1}", value, Units[unit]);
    }
}
