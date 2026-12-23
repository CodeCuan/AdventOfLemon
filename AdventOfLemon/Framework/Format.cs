using System.Globalization;

namespace AdventOfLemon.Framework;

public static class Format
{
    public static string Duration(TimeSpan time)
    {
        return time.TotalSeconds >= 1
            ? string.Create(CultureInfo.InvariantCulture, $"{time.TotalSeconds:0.00} s")
            : string.Create(CultureInfo.InvariantCulture, $"{time.TotalMilliseconds:0.00} ms");
    }

    public static string Bytes(long bytes)
    {
        return bytes switch
        {
            >= 1024 * 1024 => $"{bytes / (1024 * 1024)} MB",
            >= 1024 => $"{bytes / 1024} KB",
            _ => $"{bytes} B",
        };
    }
}
