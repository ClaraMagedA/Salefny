using System.Text;
using System.Text.RegularExpressions;

namespace SalefnyMVC.Services
{
    /// <summary>
    /// Validates the structured transfer proof entered at checkout. The platform cannot
    /// read a wallet provider's API yet, so the proof is reviewed by an admin; this class
    /// stops obviously fake input ("0", "10XXX", "1,2,3", reused transaction ids) before
    /// it ever reaches the review queue.
    /// </summary>
    public static class PaymentProofValidator
    {
        // Egyptian mobile numbers: 010, 011, 012 or 015 followed by 8 digits.
        private static readonly Regex EgyptianMobile = new(@"^01[0125][0-9]{8}$", RegexOptions.Compiled);
        private static readonly Regex InstaPayAddress = new(@"^[a-z0-9._%+\-]+@([a-z0-9.\-]+\.[a-z]{2,}|instapay)$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex TransactionCharacters = new(@"^[A-Z0-9\-_/.]+$", RegexOptions.Compiled);

        private static readonly HashSet<string> Placeholders = new(StringComparer.OrdinalIgnoreCase)
        {
            "0", "1", "2", "3", "10", "100", "123", "1234", "12345", "123456", "1234567", "12345678",
            "0000", "00000", "000000", "1111", "11111", "111111", "9999", "99999", "999999",
            "test", "testing", "fake", "none", "null", "abc", "abcd", "xxxx", "xxxxx", "xxxxxx",
            "10xxx", "10xxxx", "xxxxxx10", "n/a", "na"
        };

        private static readonly string[] Sequences =
        {
            "012345", "123456", "234567", "345678", "456789", "567890", "678901", "789012", "890123", "901234",
            "987654", "876543", "765432", "654321", "543210", "abcdef", "bcdefg", "cdefgh"
        };

        public static string NormalizeDigits(string? value) => OtpNormalizer.Normalize(value ?? string.Empty);

        /// <summary>
        /// Accepts 01xxxxxxxxx as well as +20/0020/20 prefixes and spaces, dashes or
        /// parentheses. Returns the canonical 11-digit local form.
        /// </summary>
        public static (bool Valid, string? Error, string Normalized) NormalizeMobile(string? value)
        {
            var digits = NormalizeDigits(value);
            var builder = new StringBuilder();
            foreach (var c in digits)
            {
                if (char.IsAsciiDigit(c)) builder.Append(c);
            }

            var number = builder.ToString();
            if (number.StartsWith("0020", StringComparison.Ordinal) && number.Length == 14)
                number = "0" + number[4..];
            else if (number.StartsWith("20", StringComparison.Ordinal) && number.Length == 12)
                number = "0" + number[2..];
            else if (number.StartsWith("+20", StringComparison.Ordinal) && number.Length == 13)
                number = "0" + number[3..];

            if (number.Length != 11)
                return (false, "رقم المحفظة يجب أن يتكون من 11 رقماً (مثال: 01012345678).", number);

            if (!EgyptianMobile.IsMatch(number))
                return (false, "رقم المحفظة غير صحيح. يجب أن يبدأ بـ 010 أو 011 أو 012 أو 015 ثم 8 أرقام.", number);

            return (true, null, number);
        }

        public static (bool Valid, string? Error, string Normalized) ValidateWalletSender(string? value)
        {
            var result = NormalizeMobile(value);
            return result.Valid
                ? (true, null, result.Normalized)
                : (false, result.Error, result.Normalized);
        }

        /// <summary>
        /// InstaPay accepts a mobile number or an IPA address such as name@instapay.
        /// </summary>
        public static (bool Valid, string? Error, string Normalized) ValidateInstaPaySender(string? value)
        {
            var trimmed = (value ?? string.Empty).Trim();
            if (trimmed.Length == 0)
                return (false, "أدخل رقم الموبايل أو عنوان InstaPay الذي حوّلت منه.", string.Empty);

            if (trimmed.Contains('@'))
            {
                return InstaPayAddress.IsMatch(trimmed)
                    ? (true, null, trimmed.ToLowerInvariant())
                    : (false, "عنوان InstaPay غير صحيح. اكتبه بالشكل name@instapay.", trimmed);
            }

            var mobile = NormalizeMobile(trimmed);
            if (mobile.Valid) return (true, null, mobile.Normalized);

            return (false, "أدخل رقم موبايل مصري صحيح (11 رقماً) أو عنوان InstaPay صحيح.", trimmed);
        }

        public static (bool Valid, string? Error, string Normalized) ValidateTransactionId(string? value, string? sender)
        {
            var normalized = NormalizeDigits(value).Trim().ToUpperInvariant().Replace(" ", string.Empty);
            if (normalized.Length == 0)
                return (false, "أدخل رقم العملية الظاهر في إيصال التحويل.", string.Empty);

            if (normalized.Length < 6 || normalized.Length > 40)
                return (false, "رقم العملية يجب أن يكون بين 6 و40 حرفاً/رقماً.", normalized);

            if (!TransactionCharacters.IsMatch(normalized))
                return (false, "رقم العملية يحتوي على رموز غير مسموحة. استخدم الحروف الإنجليزية والأرقام والشرطة فقط.", normalized);

            if (Placeholders.Contains(normalized))
                return (false, "رقم العملية غير صالح. انسخ الرقم الحقيقي من إيصال أو رسالة التحويل.", normalized);

            var digitCount = normalized.Count(char.IsAsciiDigit);
            if (digitCount < 4)
                return (false, "رقم العملية يجب أن يحتوي على 4 أرقام على الأقل حتى يمكن التحقق منه.", normalized);

            var distinctCount = normalized.Distinct().Count();
            if (distinctCount < 4)
                return (false, "رقم العملية مكرر أو غير حقيقي. أدخل الرقم الفعلي من الإيصال.", normalized);

            if (Sequences.Any(s => normalized.Contains(s, StringComparison.Ordinal)))
                return (false, "رقم العملية يبدو تسلسلاً وهمياً. أدخل الرقم الفعلي من الإيصال.", normalized);

            var senderMobile = NormalizeMobile(sender).Normalized;
            if (senderMobile.Length == 11 && string.Equals(normalized, senderMobile, StringComparison.Ordinal))
                return (false, "رقم العملية لا يمكن أن يكون نفس رقم المحفظة. انسخ رقم العملية من الإيصال.", normalized);

            return (true, null, normalized);
        }

        /// <summary>
        /// Builds the human-readable reference kept for older views and notifications.
        /// </summary>
        public static string BuildReference(string? method, string? sender, string? transactionId)
            => $"{method} | From: {sender} | Tx: {transactionId}";
    }
}
