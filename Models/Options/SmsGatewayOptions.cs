namespace SalefnyMVC.Models.Options
{
    public class SmsGatewayOptions
    {
        // "SmsMisr" (default) or "Twilio".
        public string Provider { get; set; } = "SmsMisr";

        // ---------- SMS Misr (https://sms.com.eg) ----------
        // Current API base URL per SMS Misr: https://sync.smsmisr.com/api/SMS/
        public string BaseUrl { get; set; } = "https://sync.smsmisr.com/api/SMS/";
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Sender { get; set; } = "Salefny";
        // 1 = English, 2 = Arabic, 3 = Unicode.
        public string Language { get; set; } = "3";
        // 2 = test environment, 1 = live environment (after sender approval).
        public string Environment { get; set; } = "2";

        // ---------- Twilio (https://www.twilio.com) ----------
        public string AccountSid { get; set; } = string.Empty;
        public string AuthToken { get; set; } = string.Empty;
        // A Twilio number in E.164 (+1...) or an approved alphanumeric sender ID.
        public string FromNumber { get; set; } = string.Empty;
        // Optional: use a Messaging Service instead of a single From number.
        public string MessagingServiceSid { get; set; } = string.Empty;

        public bool UseTwilio =>
            string.Equals(Provider?.Trim(), "Twilio", StringComparison.OrdinalIgnoreCase);

        public bool IsConfigured => UseTwilio
            ? !string.IsNullOrWhiteSpace(AccountSid) &&
              !string.IsNullOrWhiteSpace(AuthToken) &&
              (!string.IsNullOrWhiteSpace(FromNumber) || !string.IsNullOrWhiteSpace(MessagingServiceSid))
            : !string.IsNullOrWhiteSpace(BaseUrl) &&
              !string.IsNullOrWhiteSpace(Username) &&
              !string.IsNullOrWhiteSpace(Password);
    }
}
