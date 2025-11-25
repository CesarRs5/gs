using System.Text.RegularExpressions;

namespace Gamestore.Helpers;

public static partial class DateRegexHelper
{
    public static string NormalizeGmt(string raw)
    {
        return GmtFixRegex().Replace(raw, "GMT$1:$2");
    }

    [GeneratedRegex(@"GMT([+-]\d{2})(\d{2})")]
    internal static partial Regex GmtFixRegex();
}
