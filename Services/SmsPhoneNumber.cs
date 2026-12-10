namespace SalefnyMVC.Services
{
    /// <summary>
    /// Normalizes Egyptian mobile numbers for SMS providers:
    /// local 01012345678, international digits 201012345678 and E.164 +201012345678.
    /// </summary>
    public static class SmsPhoneNumber
    {
        public static string? ToLocal(string? phone)
        {
            var digits = DigitsOnly(phone);
            if (digits.Length == 0) return null;

            if (digits.StartsWith("0020", StringComparison.Ordinal))
                digits = digits[4..];
            else if (digits.StartsWith("20", StringComparison.Ordinal) && digits.Length == 12)
                digits = digits[2..];

            if (digits.Length == 10 && digits.StartsWith('1'))
                digits = "0" + digits;

            if (digits.Length != 11 || !digits.StartsWith("01", StringComparison.Ordinal))
                return null;

            // Egyptian mobile prefixes: 010, 011, 012, 015.
            return digits[2] is '0' or '1' or '2' or '5' ? digits : null;
        }

        public static string? ToInternationalDigits(string? phone)
        {
            var local = ToLocal(phone);
            return local is null ? null : "20" + local[1..];
        }

        public static string? ToE164(string? phone)
        {
            var international = ToInternationalDigits(phone);
            return international is null ? null : "+" + international;
        }

        private static string DigitsOnly(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            var buffer = new System.Text.StringBuilder(value.Length);
            foreach (var c in value)
            {
                if (char.IsDigit(c) && c <= '9')
                    buffer.Append(c);
                else if (c >= '\u0660' && c <= '\u0669')
                    buffer.Append((char)('0' + (c - '\u0660')));
                else if (c >= '\u06F0' && c <= '\u06F9')
                    buffer.Append((char)('0' + (c - '\u06F0')));
            }
            return buffer.ToString();
        }
    }
}
