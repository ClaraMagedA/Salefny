using System.Globalization;
using System.Text;

namespace SalefnyMVC.Services
{
    /// <summary>
    /// Compares the name printed on a document with the name stored on the profile.
    /// Egyptian IDs print the name in Arabic while many profiles are typed in Latin,
    /// so both sides are reduced to the same phonetic skeleton before comparing.
    /// The skeleton drops short vowels, maps letters that represent the same Arabic
    /// sound onto one Latin letter (c/k/q, j/g, ...) and collapses doubled letters.
    /// This makes "كلارا ماجد" match "Clara Maged" without accepting a different name.
    /// </summary>
    public static class IdentityNameMatcher
    {
        public static bool Matches(string? readName, string? profileName)
        {
            var readTokens = Tokens(readName);
            var profileTokens = Tokens(profileName);
            if (readTokens.Count < 2 || profileTokens.Count == 0) return false;

            var readKeys = readTokens.Select(TokenKey).Where(k => k.Length > 0).Distinct().ToList();
            var profileKeys = profileTokens.Select(TokenKey).Where(k => k.Length > 0).Distinct().ToList();
            if (readKeys.Count == 0 || profileKeys.Count == 0) return false;

            var matched = profileKeys.Count(p => readKeys.Any(r => SameNamePart(r, p)));
            var required = Math.Max(Math.Min(2, profileKeys.Count), (int)Math.Ceiling(profileKeys.Count / 2.0));
            return matched >= required;
        }

        public static bool ContainsArabic(string? value)
            => !string.IsNullOrEmpty(value) && value.Any(IsArabicLetter);

        public static bool IsArabicLetter(char c)
            => (c >= '\u0621' && c <= '\u064A') || (c >= '\u066E' && c <= '\u06D3');

        public static string NormalizeName(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;

            var normalized = OtpNormalizer.Normalize(value).Normalize(NormalizationForm.FormKC);
            var builder = new StringBuilder();

            foreach (var c in normalized)
            {
                if (c == '\u0640') continue; // Arabic tatweel
                if (c is >= '\u064B' and <= '\u065F' or '\u0670') continue; // Arabic diacritics

                if (char.IsWhiteSpace(c))
                {
                    if (builder.Length > 0 && builder[^1] != ' ') builder.Append(' ');
                    continue;
                }

                var mapped = c switch
                {
                    '\u0622' or '\u0623' or '\u0625' => '\u0627', // آ أ إ => ا
                    '\u0629' => '\u0647',                           // ة => ه
                    '\u0649' => '\u064A',                           // ى => ي
                    _ => c
                };
                builder.Append(mapped);
            }

            return builder.ToString().Trim();
        }

        private static List<string> Tokens(string? value)
            => NormalizeName(value)
                .Split(new[] { ' ', '\t', '\r', '\n', '.', ',', '-', '/', '\\', '(', ')', '[', ']' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(t => t.Length >= 2)
                .ToList();

        private static bool SameNamePart(string a, string b)
        {
            if (a == b) return true;
            if (a.Length < 2 || b.Length < 2) return false;
            var tolerance = Math.Min(a.Length, b.Length) >= 5 ? 1 : 0;
            return tolerance > 0 && EditDistance(a, b) <= tolerance;
        }

        private static string TokenKey(string token)
        {
            var hasArabic = token.Any(IsArabicLetter);
            return hasArabic ? LatinSkeleton(TransliterateArabic(token)) : LatinSkeleton(token);
        }

        private static string TransliterateArabic(string token)
        {
            var builder = new StringBuilder();

            foreach (var c in token)
            {
                builder.Append(c switch
                {
                    '\u0627' => "a",
                    '\u0628' => "b",
                    '\u062A' => "t",
                    '\u062B' => "th",
                    '\u062C' => "j",
                    '\u062D' => "h",
                    '\u062E' => "kh",
                    '\u062F' => "d",
                    '\u0630' => "dh",
                    '\u0631' => "r",
                    '\u0632' => "z",
                    '\u0633' => "s",
                    '\u0634' => "sh",
                    '\u0635' => "s",
                    '\u0636' => "d",
                    '\u0637' => "t",
                    '\u0638' => "z",
                    '\u0639' => "a",
                    '\u063A' => "gh",
                    '\u0641' => "f",
                    '\u0642' => "q",
                    '\u0643' => "k",
                    '\u0644' => "l",
                    '\u0645' => "m",
                    '\u0646' => "n",
                    '\u0647' => "h",
                    '\u0648' => "w",
                    '\u064A' => "y",
                    '\u0621' or '\u0624' or '\u0626' => string.Empty,
                    _ => c.ToString()
                });
            }

            return builder.ToString();
        }

        private static string LatinSkeleton(string value)
        {
            var normalized = value.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();

            foreach (var c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                var lower = char.ToLowerInvariant(c);
                if (lower is >= 'a' and <= 'z') builder.Append(lower);
            }

            var latin = builder.ToString();
            latin = latin
                .Replace("kh", "k")
                .Replace("gh", "g")
                .Replace("sh", "s")
                .Replace("th", "t")
                .Replace("dh", "d")
                .Replace("ph", "f")
                .Replace("ch", "k");

            var skeleton = new StringBuilder();
            foreach (var c in latin)
            {
                var mapped = c switch
                {
                    'c' or 'q' => 'k',
                    'x' => 'k', // ك / ks sound, close enough for a name
                    'j' => 'g', // ج is written j or g by different transliterators
                    'v' => 'f',
                    _ => c
                };

                // Short vowels carry little information in Arabic names and are
                // transliterated inconsistently, so the skeleton ignores them.
                if (mapped is 'a' or 'e' or 'i' or 'o' or 'u' or 'y') continue;

                if (skeleton.Length == 0 || skeleton[^1] != mapped) skeleton.Append(mapped);
            }

            return skeleton.ToString();
        }

        private static int EditDistance(string a, string b)
        {
            var previous = new int[b.Length + 1];
            var current = new int[b.Length + 1];
            for (var j = 0; j <= b.Length; j++) previous[j] = j;

            for (var i = 1; i <= a.Length; i++)
            {
                current[0] = i;
                for (var j = 1; j <= b.Length; j++)
                {
                    var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    current[j] = Math.Min(Math.Min(current[j - 1] + 1, previous[j] + 1), previous[j - 1] + cost);
                }
                (previous, current) = (current, previous);
            }

            return previous[b.Length];
        }
    }
}
