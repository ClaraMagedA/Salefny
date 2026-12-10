using System.Globalization;
using System.Text;

namespace SalefnyMVC.Services
{
    /// <summary>
    /// Structural check of the 14-digit Egyptian national ID: C YYMMDD GG SSSS G K
    /// (C = century 2 or 3, YYMMDD = birth date, GG = governorate, SSSS+G = serial where
    /// the 13th digit is odd for males and even for females, K = check digit).
    /// This proves the number is well formed and plausible, not that it was issued.
    /// </summary>
    public static class EgyptianNationalId
    {
        public const int MinimumAge = 18;

        private static readonly HashSet<int> GovernorateCodes = new()
        {
            1, 2, 3, 4,                                  // Cairo, Alexandria, Port Said, Suez
            11, 12, 13, 14, 15, 16, 17, 18, 19,          // Damietta .. Ismailia
            21, 22, 23, 24, 25, 26, 27, 28, 29,          // Giza .. Luxor
            31, 32, 33, 34, 35,                          // Red Sea .. South Sinai
            88                                           // born abroad
        };

        public static (bool Valid, string? Error, DateTime? BirthDate, bool? IsMale) Check(string? id, DateTime today)
        {
            if (string.IsNullOrEmpty(id) || id.Length != 14 || !id.All(char.IsAsciiDigit))
                return (false, "الرقم القومي يجب أن يتكون من 14 رقماً.", null, null);

            if (id[0] != '2' && id[0] != '3')
                return (false, "أول رقم في الرقم القومي يجب أن يكون 2 أو 3. راجع القراءة.", null, null);

            var year = (id[0] == '2' ? 1900 : 2000) + int.Parse(id.AsSpan(1, 2), CultureInfo.InvariantCulture);
            var month = int.Parse(id.AsSpan(3, 2), CultureInfo.InvariantCulture);
            var day = int.Parse(id.AsSpan(5, 2), CultureInfo.InvariantCulture);

            if (month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
                return (false, "تاريخ الميلاد داخل الرقم القومي غير صحيح. راجع القراءة أو أعد التقاط الصورة.", null, null);

            var birth = new DateTime(year, month, day);
            if (birth > today)
                return (false, "تاريخ الميلاد داخل الرقم القومي في المستقبل. راجع القراءة.", null, null);

            var governorate = int.Parse(id.AsSpan(7, 2), CultureInfo.InvariantCulture);
            if (!GovernorateCodes.Contains(governorate))
                return (false, "كود المحافظة داخل الرقم القومي غير صحيح. راجع القراءة.", null, null);

            var age = today.Year - birth.Year - (birth.Date > today.AddYears(-(today.Year - birth.Year)) ? 1 : 0);
            if (age < MinimumAge)
                return (false, $"يجب أن يكون عمرك {MinimumAge} سنة أو أكثر لتوثيق الهوية.", birth, null);

            var isMale = (id[12] - '0') % 2 == 1;
            return (true, null, birth, isMale);
        }

        /// <summary>
        /// The read name must contain the profile name's tokens (order ignored, extra tokens such as a
        /// fourth name allowed). Floor: at least two tokens and at least half of the profile tokens.
        /// </summary>
        public static bool NameMatches(IReadOnlyCollection<string> readTokens, IReadOnlyCollection<string> profileTokens)
        {
            if (profileTokens.Count == 0 || readTokens.Count < 2) return false;

            var matched = profileTokens.Distinct().Count(t => readTokens.Contains(t));
            var required = Math.Max(Math.Min(2, profileTokens.Distinct().Count()),
                                    (int)Math.Ceiling(profileTokens.Distinct().Count() / 2.0));
            return matched >= required;
        }

        /// <summary>What kind of letters a name is written in: arabic, latin, mixed or none.</summary>
        public static string ScriptOf(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "none";
            var arabic = value.Any(c => c >= '\u0621' && c <= '\u064A');
            var latin = value.Any(c => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'));
            if (arabic && !latin) return "arabic";
            if (latin && !arabic) return "latin";
            return arabic || latin ? "mixed" : "none";
        }

        public enum NameCheck
        {
            /// <summary>The read name contains the profile name's tokens.</summary>
            Matched,
            /// <summary>Same script, but the names do not line up.</summary>
            Mismatch,
            /// <summary>The profile name is in another script (for example "bella" against an
            /// Arabic card), so they cannot be compared automatically; an admin reviews it.</summary>
            DifferentScript,
            /// <summary>Nothing usable was read from the card.</summary>
            Unreadable
        }

        /// <summary>
        /// Compares the name read from the document with the profile name. A profile name in
        /// another script is not a failure: the read name is kept and the request is flagged
        /// for admin review instead of being rejected.
        /// </summary>
        public static NameCheck CheckName(string? readName, string? profileName)
        {
            var readTokens = TokensOf(readName);
            var profileTokens = TokensOf(profileName);
            if (readTokens.Count == 0 || profileTokens.Count == 0) return NameCheck.Unreadable;

            var readScript = ScriptOf(readName);
            var profileScript = ScriptOf(profileName);
            if (readScript != "none" && profileScript != "none" && readScript != profileScript)
                return NameCheck.DifferentScript;

            return NameMatches(readTokens, profileTokens) ? NameCheck.Matched : NameCheck.Mismatch;
        }

        /// <summary>The tokens of a name after folding away the spelling differences that OCR
        /// and typing introduce (tatweel, the alef forms, ta marbuta, alef maqsura).</summary>
        public static List<string> TokensOf(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return new List<string>();
            var builder = new StringBuilder();
            foreach (var c in value)
            {
                if (c == '\u0640') continue;
                builder.Append(c switch
                {
                    '\u0622' or '\u0623' or '\u0625' => '\u0627',
                    '\u0629' => '\u0647',
                    '\u0649' => '\u064A',
                    _ => c
                });
            }
            return builder.ToString()
                .Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(t => t.Length >= 2)
                .ToList();
        }

        public static bool HasImageSignature(byte[] header, string extension)
        {
            if (header.Length < 12) return false;
            return extension switch
            {
                ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
                ".png" => header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
                          && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
                ".webp" => header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46
                           && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50,
                _ => false
            };
        }
    }
}
