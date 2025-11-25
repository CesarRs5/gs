using System.Globalization;

namespace Gamestore.Helpers;

public static partial class DateHelper
{
    public static DateTime? ParseWeirdDate(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        raw = raw.Replace(" (hora estándar central)", string.Empty);

        // Normalizar zona horaria: GMT-0600 → GMT-06:00
        raw = DateRegexHelper.NormalizeGmt(raw);

        string format = "ddd MMM dd yyyy HH:mm:ss 'GMT'zzz";
        var provider = CultureInfo.InvariantCulture;
        var date = DateTime.TryParseExact(raw, format, provider, DateTimeStyles.None, out DateTime parsed)
            ? parsed : throw new Exception("kf");

        return date;
    }
}
