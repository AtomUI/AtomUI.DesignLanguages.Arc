using System.Text;

namespace ThemeArcGallery.Features.Editing;

internal sealed record PhoneCountry(
    string Iso, string Name, string Dial, string[] Patterns, string Example, string Trunk, string[]? AreaCodes = null)
{
    public override string ToString() => $"{Name} (+{Dial})";
}

internal static class PhoneFormats
{
    // National patterns and area codes from arc-library 8302b52. The Arc MIT notice ships with this repository.
    private static readonly string[] CanadianAreaCodes =
        "204 226 236 249 250 263 289 306 343 354 365 367 368 382 387 403 416 418 428 431 437 438 450 468 474 506 514 519 548 579 581 584 587 604 613 639 647 672 683 705 709 742 753 778 780 782 807 819 825 867 873 879 902 905".Split(' ');

    internal static IReadOnlyList<PhoneCountry> Countries { get; } =
    [
        new("US", "United States", "1", ["(###) ###-####"], "2015550123", "1"),
        new("CA", "Canada", "1", ["(###) ###-####"], "5065550123", "1", CanadianAreaCodes),
        new("MX", "Mexico", "52", ["## #### ####"], "2221234567", ""),
        new("BR", "Brazil", "55", ["(##) ####-####", "(##) #####-####"], "11961234567", "0"),
        new("AR", "Argentina", "54", ["## ####-####"], "1123456789", "0"),
        new("CO", "Colombia", "57", ["### ### ####"], "3211234567", ""),
        new("CL", "Chile", "56", ["# #### ####"], "221234567", ""),
        new("PE", "Peru", "51", ["### ### ###"], "912345678", "0"),
        new("GB", "United Kingdom", "44", ["#### ######"], "7400123456", "0"),
        new("IE", "Ireland", "353", ["## ### ####"], "850123456", "0"),
        new("FR", "France", "33", ["# ## ## ## ##"], "612345678", "0"),
        new("DE", "Germany", "49", ["### #######", "### ########"], "15123456789", "0"),
        new("ES", "Spain", "34", ["### ## ## ##"], "612345678", ""),
        new("IT", "Italy", "39", ["### ### ###", "### ### ####"], "3123456789", ""),
        new("PT", "Portugal", "351", ["### ### ###"], "912345678", ""),
        new("NL", "Netherlands", "31", ["# ########"], "612345678", "0"),
        new("BE", "Belgium", "32", ["### ## ## ##"], "470123456", "0"),
        new("CH", "Switzerland", "41", ["## ### ## ##"], "781234567", "0"),
        new("AT", "Austria", "43", ["### #######", "### ########"], "6641234567", "0"),
        new("SE", "Sweden", "46", ["## ### ## ##"], "701234567", "0"),
        new("NO", "Norway", "47", ["### ## ###"], "40612345", ""),
        new("DK", "Denmark", "45", ["## ## ## ##"], "32123456", ""),
        new("FI", "Finland", "358", ["## ### ####", "## ### #####"], "412345678", "0"),
        new("PL", "Poland", "48", ["### ### ###"], "512345678", ""),
        new("CZ", "Czechia", "420", ["### ### ###"], "601123456", ""),
        new("GR", "Greece", "30", ["### ### ####"], "6912345678", ""),
        new("UA", "Ukraine", "380", ["## ### ## ##"], "501234567", "0"),
        new("TR", "Turkey", "90", ["### ### ## ##"], "5012345678", "0"),
        new("IL", "Israel", "972", ["##-###-####"], "502345678", "0"),
        new("AE", "United Arab Emirates", "971", ["## ### ####"], "501234567", "0"),
        new("SA", "Saudi Arabia", "966", ["## ### ####"], "512345678", "0"),
        new("EG", "Egypt", "20", ["### ### ####"], "1001234567", "0"),
        new("NG", "Nigeria", "234", ["### ### ####"], "8021234567", "0"),
        new("KE", "Kenya", "254", ["### ######"], "712123456", "0"),
        new("ZA", "South Africa", "27", ["## ### ####"], "711234567", "0"),
        new("IN", "India", "91", ["#####-#####"], "8123456789", "0"),
        new("PK", "Pakistan", "92", ["### #######"], "3012345678", "0"),
        new("CN", "China", "86", ["### #### ####"], "13123456789", "0"),
        new("JP", "Japan", "81", ["##-####-####"], "9012345678", "0"),
        new("KR", "South Korea", "82", ["##-###-####", "##-####-####"], "1020000000", "0"),
        new("TW", "Taiwan", "886", ["### ### ###"], "912345678", "0"),
        new("HK", "Hong Kong", "852", ["#### ####"], "51234567", ""),
        new("SG", "Singapore", "65", ["#### ####"], "81234567", ""),
        new("PH", "Philippines", "63", ["### ### ####"], "9051234567", "0"),
        new("ID", "Indonesia", "62", ["###-###-####", "###-####-####", "###-####-#####"], "81234567890", "0"),
        new("TH", "Thailand", "66", ["## ### ####"], "812345678", "0"),
        new("VN", "Vietnam", "84", ["## ### ## ##"], "912345678", "0"),
        new("AU", "Australia", "61", ["### ### ###"], "412345678", "0"),
        new("NZ", "New Zealand", "64", ["# ### ####", "## ### ####", "## #### ####"], "211234567", "0"),
    ];

    internal static string Digits(string text) => new(text.Where(char.IsAsciiDigit).ToArray());

    internal static string Format(PhoneCountry country, string digits)
    {
        var national = National(country, digits);
        var hasTrunk = national.Length != digits.Length;
        var pattern = country.Patterns.FirstOrDefault(item => Capacity(item) >= national.Length) ?? country.Patterns[^1];
        var result = new StringBuilder();
        if (hasTrunk)
        {
            result.Append(country.Trunk);
            if (national.Length > 0 && pattern[0] != '#')
            {
                result.Append(' ');
            }
        }
        var index = 0;
        foreach (var part in pattern)
        {
            if (index == national.Length)
            {
                break;
            }
            result.Append(part == '#' ? national[index++] : part);
        }
        return result.ToString();
    }

    internal static string Limit(PhoneCountry country, string digits)
    {
        var trunk = digits.Length - National(country, digits).Length;
        return digits[..Math.Min(digits.Length, trunk + country.Patterns.Max(Capacity))];
    }

    internal static string? ToInternational(PhoneCountry country, string digits)
    {
        var national = National(country, digits);
        return country.Patterns.Any(pattern => Capacity(pattern) == national.Length)
            ? $"+{country.Dial}{national}" : null;
    }

    internal static bool TryInternational(string text, out PhoneCountry country, out string national)
    {
        var digits = Digits(text);
        if (text.StartsWith("00", StringComparison.Ordinal))
        {
            digits = digits[2..];
        }
        var matches = Countries.Where(item => digits.StartsWith(item.Dial, StringComparison.Ordinal)).ToArray();
        if (matches.Length == 0)
        {
            country = Countries[0];
            national = string.Empty;
            return false;
        }
        var dial = matches.MaxBy(item => item.Dial.Length)!.Dial;
        var rest = digits[dial.Length..];
        var sameDial = matches.Where(item => item.Dial == dial).ToArray();
        country = sameDial.FirstOrDefault(item => item.AreaCodes?.Any(area => rest.StartsWith(area, StringComparison.Ordinal)) == true)
            ?? sameDial[0];
        if (country.Trunk.Length > 0 && rest.StartsWith(country.Trunk, StringComparison.Ordinal) &&
            rest.Length - country.Trunk.Length >= country.Patterns.Min(Capacity))
        {
            rest = rest[country.Trunk.Length..];
        }
        national = Limit(country, rest);
        return true;
    }

    internal static int CaretAfterDigits(string value, int count)
    {
        var offset = 0;
        for (; offset < value.Length && count > 0; offset++)
        {
            if (char.IsAsciiDigit(value[offset]))
            {
                count--;
            }
        }
        return offset;
    }

    private static string National(PhoneCountry country, string digits) =>
        country.Trunk.Length > 0 && digits.StartsWith(country.Trunk, StringComparison.Ordinal)
            ? digits[country.Trunk.Length..] : digits;

    private static int Capacity(string format) => format.Count(character => character == '#');
}
