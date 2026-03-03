using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace PoliceMitraBlog.Helpers;

/// <summary>
/// Generates URL-safe slugs from mixed Marathi/English titles.
/// Transliterates Devanagari to Latin approximation for SEO-friendly URLs.
/// </summary>
internal static partial class SlugHelper
{
    /// <summary>
    /// Converts a title like "IP Address कसा ट्रेस करतात?" to "ip-address-kasa-tres-kartat".
    /// </summary>
    internal static string GenerateSlug(string title)
    {
        ArgumentNullException.ThrowIfNull(title);

        var normalized = title.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);

            if (category == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsLetterOrDigit(ch))
            {
                // Transliterate Devanagari to approximate Latin
                var mapped = TransliterateDevanagari(ch);
                sb.Append(mapped);
            }
            else if (char.IsWhiteSpace(ch) || ch is '-' or '_')
            {
                sb.Append('-');
            }
        }

        var slug = sb.ToString().ToLowerInvariant();

        // Collapse multiple hyphens, trim leading/trailing
        slug = MultipleHyphens().Replace(slug, "-").Trim('-');

        // Limit length
        if (slug.Length > 200)
            slug = slug[..200].TrimEnd('-');

        return slug;
    }

    private static string TransliterateDevanagari(char ch) => ch switch
    {
        'अ' => "a", 'आ' => "aa", 'इ' => "i", 'ई' => "ee",
        'उ' => "u", 'ऊ' => "oo", 'ए' => "e", 'ऐ' => "ai",
        'ओ' => "o", 'औ' => "au",
        'क' => "k", 'ख' => "kh", 'ग' => "g", 'घ' => "gh", 'ङ' => "ng",
        'च' => "ch", 'छ' => "chh", 'ज' => "j", 'झ' => "jh", 'ञ' => "ny",
        'ट' => "t", 'ठ' => "th", 'ड' => "d", 'ढ' => "dh", 'ण' => "n",
        'त' => "t", 'थ' => "th", 'द' => "d", 'ध' => "dh", 'न' => "n",
        'प' => "p", 'फ' => "ph", 'ब' => "b", 'भ' => "bh", 'म' => "m",
        'य' => "y", 'र' => "r", 'ल' => "l", 'व' => "v", 'श' => "sh",
        'ष' => "sh", 'स' => "s", 'ह' => "h",
        'ा' => "a", 'ि' => "i", 'ी' => "ee", 'ु' => "u", 'ू' => "oo",
        'े' => "e", 'ै' => "ai", 'ो' => "o", 'ौ' => "au",
        '्' => "", 'ं' => "n", 'ः' => "h",
        'ृ' => "ri", 'ॅ' => "e", 'ॉ' => "o",
        _ => char.IsAsciiLetterOrDigit(ch) ? ch.ToString() : ch.ToString()
    };

    [GeneratedRegex(@"-{2,}")]
    private static partial Regex MultipleHyphens();
}
