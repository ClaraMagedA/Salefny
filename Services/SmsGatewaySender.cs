using Microsoft.Extensions.Options;
using SalefnyMVC.Models.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SalefnyMVC.Services
{
    /// <summary>
    /// Sends real SMS messages through SMS Misr (default) or Twilio.
    /// Credentials come from configuration/environment variables and are never logged.
    /// </summary>
    public class SmsGatewaySender : ISmsSender
    {
        private const string SmsMisrSuccessCode = "1901";
        private const string TwilioApiBase = "https://api.twilio.com/2010-04-01/Accounts";

        private readonly SmsGatewayOptions _options;
        private readonly HttpClient _http;
        private readonly ILogger<SmsGatewaySender> _logger;

        public SmsGatewaySender(
            IOptions<SmsGatewayOptions> options,
            HttpClient http,
            ILogger<SmsGatewaySender> logger)
        {
            _options = options.Value;
            _http = http;
            _logger = logger;
        }

        public async Task<(bool Success, string? Error)> SendSmsAsync(string phoneNumber, string message)
        {
            if (!_options.IsConfigured)
                return (false, "بوابة الرسائل غير مُعدّة في إعدادات التطبيق.");

            var local = SmsPhoneNumber.ToLocal(phoneNumber);
            if (local is null)
                return (false, "صيغة رقم الهاتف غير صحيحة. استخدم رقماً مصرياً مثل 01012345678.");

            if (string.IsNullOrWhiteSpace(message))
                return (false, "نص الرسالة فارغ.");

            try
            {
                return _options.UseTwilio
                    ? await SendViaTwilioAsync(local, message)
                    : await SendViaSmsMisrAsync(local, message);
            }
            catch (OperationCanceledException)
            {
                _logger.LogError("SMS gateway timed out for {Phone}.", Mask(local));
                return (false, "انتهت مهلة الاتصال ببوابة الرسائل. حاول مرة أخرى.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SMS gateway request failed for {Phone}.", Mask(local));
                return (false, "تعذر الاتصال ببوابة الرسائل.");
            }
        }

        private async Task<(bool Success, string? Error)> SendViaSmsMisrAsync(string localPhone, string message)
        {
            var form = new Dictionary<string, string>
            {
                ["environment"] = _options.Environment,
                ["username"] = _options.Username,
                ["password"] = _options.Password,
                ["sender"] = _options.Sender,
                ["mobile"] = SmsPhoneNumber.ToInternationalDigits(localPhone) ?? localPhone,
                ["language"] = _options.Language,
                ["message"] = message
            };

            using var content = new FormUrlEncodedContent(form);
            using var response = await _http.PostAsync(_options.BaseUrl, content);
            var body = (await response.Content.ReadAsStringAsync()).Trim();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "SMS Misr returned HTTP {Status} for {Phone}. Provider body: {Body}",
                    (int)response.StatusCode, Mask(localPhone), Truncate(body));
                return (false, "فشل إرسال الرسالة من بوابة الرسائل.");
            }

            var code = ReadJsonString(body, "code");
            if (string.Equals(code, SmsMisrSuccessCode, StringComparison.Ordinal))
            {
                _logger.LogInformation("SMS Misr accepted a message for {Phone}.", Mask(localPhone));
                return (true, null);
            }

            _logger.LogWarning(
                "SMS Misr rejected a message for {Phone}. Code: {Code}. Body: {Body}",
                Mask(localPhone), code ?? "(none)", Truncate(body));
            return (false, BuildProviderError(body) ?? "لم تؤكد بوابة الرسائل إرسال الرسالة. حاول مرة أخرى.");
        }

        private async Task<(bool Success, string? Error)> SendViaTwilioAsync(string localPhone, string message)
        {
            var to = SmsPhoneNumber.ToE164(localPhone);
            if (to is null)
                return (false, "صيغة رقم الهاتف غير صحيحة. استخدم رقماً مصرياً مثل 01012345678.");

            var url = $"{TwilioApiBase}/{Uri.EscapeDataString(_options.AccountSid)}/Messages.json";
            var form = new Dictionary<string, string>
            {
                ["To"] = to,
                ["Body"] = message
            };

            if (!string.IsNullOrWhiteSpace(_options.MessagingServiceSid))
                form["MessagingServiceSid"] = _options.MessagingServiceSid.Trim();
            else
                form["From"] = NormalizeTwilioFrom(_options.FromNumber);

            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new FormUrlEncodedContent(form)
            };
            var credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{_options.AccountSid}:{_options.AuthToken}"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);

            using var response = await _http.SendAsync(request);
            var body = (await response.Content.ReadAsStringAsync()).Trim();

            if (response.IsSuccessStatusCode)
            {
                var sid = ReadJsonString(body, "sid");
                if (!string.IsNullOrWhiteSpace(sid))
                {
                    _logger.LogInformation("Twilio accepted message {Sid} for {Phone}.", sid, Mask(localPhone));
                    return (true, null);
                }
            }

            _logger.LogError(
                "Twilio returned HTTP {Status} for {Phone}. Body: {Body}",
                (int)response.StatusCode, Mask(localPhone), Truncate(body));
            return (false, BuildProviderError(body) ?? "فشل إرسال الرسالة من بوابة الرسائل.");
        }

        private static string NormalizeTwilioFrom(string? from)
        {
            var value = (from ?? string.Empty).Trim();
            if (value.Length == 0) return value;
            if (value.StartsWith('+')) return value;

            // A plain number is treated as an international number; an alphanumeric
            // sender ID is passed through unchanged.
            return value.All(char.IsDigit) ? "+" + value : value;
        }

        private static string? BuildProviderError(string body)
        {
            var providerMessage = ReadJsonString(body, "message");
            if (string.IsNullOrWhiteSpace(providerMessage))
                return null;
            providerMessage = providerMessage.Trim();
            return providerMessage.Length <= 160 ? providerMessage : providerMessage[..160];
        }

        private static string? ReadJsonString(string body, string property)
        {
            if (string.IsNullOrWhiteSpace(body)) return null;
            try
            {
                using var document = JsonDocument.Parse(body);
                if (document.RootElement.ValueKind != JsonValueKind.Object) return null;
                if (!document.RootElement.TryGetProperty(property, out var value)) return null;
                return value.ValueKind switch
                {
                    JsonValueKind.String => value.GetString(),
                    JsonValueKind.Number => value.ToString(),
                    _ => null
                };
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static string Truncate(string value) =>
            value.Length <= 300 ? value : value[..300] + "...";

        private static string Mask(string localPhone) =>
            localPhone.Length <= 5 ? "***" : localPhone[..3] + "****" + localPhone[^2..];
    }
}
