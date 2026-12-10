using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SalefnyMVC.Data;
using SalefnyMVC.Models.Enums;
using SalefnyMVC.Models.Entities;
using SalefnyMVC.Models.Options;
using SalefnyMVC.Models.ViewModels;
using SalefnyMVC.Services;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace SalefnyMVC.Controllers
{
    [Authorize]
    public class VerificationController : Controller
    {
        private const string OtpKey = "Verification.Otp";
        private const string OtpExpiryKey = "Verification.OtpExpiry";
        private const string PhoneKey = "Verification.Phone";
        private const string EmailKey = "Verification.Email";
        private const string DocTypeKey = "Verification.DocType";
        private const string DocNumberKey = "Verification.DocNumber";
        private const string DocExpiryKey = "Verification.DocExpiry";
        private const string DocNameKey = "Verification.DocName";
        private const string DocImageKey = "Verification.DocImage";
        private const string VerificationIdKey = "Verification.RecordId";
        private const string SmsSentKey = "Verification.OtpSent"; // "true" = at least one real channel delivered the OTP
        private const string EmailSentKey = "Verification.EmailSent";
        private const string PhoneSentKey = "Verification.PhoneSent";

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SalefnyDbContext _context;
        private readonly IEmailSender _emailSender;
        private readonly EmailOptions _emailOptions;
        private readonly ISmsSender _smsSender;
        private readonly SmsGatewayOptions _smsOptions;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<VerificationController> _logger;
        private readonly INotificationService _notifications;

        public VerificationController(
            UserManager<ApplicationUser> userManager,
            SalefnyDbContext context,
            IEmailSender emailSender,
            IOptions<EmailOptions> emailOptions,
            ISmsSender smsSender,
            IOptions<SmsGatewayOptions> smsOptions,
            IWebHostEnvironment environment,
            ILogger<VerificationController> logger,
            INotificationService notifications)
        {
            _userManager = userManager;
            _context = context;
            _emailSender = emailSender;
            _emailOptions = emailOptions.Value;
            _smsSender = smsSender;
            _smsOptions = smsOptions.Value;
            _environment = environment;
            _logger = logger;
            _notifications = notifications;
        }

        [HttpGet]
        public async Task<IActionResult> Verify()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null && user.IsVerified)
            {
                TempData["VerificationInfo"] = "هويتك موثقة بالفعل.";
                return RedirectToAction("Profile", "Account");
            }

            ViewBag.ProfileFullName = user?.FullName ?? string.Empty;
            return View(new VerificationViewModel
            {
                PhoneNumber = user?.PhoneNumber ?? string.Empty
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Verify(VerificationViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            ViewBag.ProfileFullName = user.FullName ?? string.Empty;

            if (!ModelState.IsValid) return View(model);

            // Store and use one normalized Egyptian mobile number for every channel.
            var localPhone = SmsPhoneNumber.ToLocal(model.PhoneNumber);
            if (localPhone is null)
            {
                ModelState.AddModelError(nameof(model.PhoneNumber),
                    "أدخل رقم موبايل مصري صحيحاً مثل 01012345678 (يبدأ بـ 010 أو 011 أو 012 أو 015).");
                return View(model);
            }
            model.PhoneNumber = localPhone;

            if (model.DocumentType is not ("NationalId" or "Passport"))
            {
                ModelState.AddModelError(nameof(model.DocumentType), "اختر بطاقة الرقم القومي أو جواز السفر.");
                return View(model);
            }

            var isNationalId = model.DocumentType == "NationalId";
            var documentNumber = OtpNormalizer.Normalize(model.DocumentNumber).Replace(" ", string.Empty).Replace("-", string.Empty);

            if (isNationalId && !Regex.IsMatch(documentNumber, @"^\d{14}$"))
            {
                ModelState.AddModelError(nameof(model.DocumentNumber), "رقم المستند المقروء يجب أن يتكون من 14 رقماً. أعد التقاط الصورة أو عدّل القراءة.");
                return View(model);
            }

            if (isNationalId)
            {
                var structure = EgyptianNationalId.Check(documentNumber, DateTime.Today);
                if (!structure.Valid)
                {
                    ModelState.AddModelError(nameof(model.DocumentNumber), structure.Error ?? "الرقم القومي غير صحيح.");
                    return View(model);
                }
            }

            var numberUsedByAnother = await _context.IdentityVerifications.AnyAsync(v =>
                v.NationalIdNumber == documentNumber &&
                v.UserId != user.Id &&
                v.Status != VerificationStatus.Rejected);
            if (numberUsedByAnother)
            {
                ModelState.AddModelError(nameof(model.DocumentNumber), "هذا الرقم مستخدم بالفعل في حساب آخر. إذا كان هذا خطأ تواصل مع الإدارة.");
                return View(model);
            }

            if (!isNationalId && !Regex.IsMatch(documentNumber, @"^[A-Za-z0-9]{6,20}$"))
            {
                ModelState.AddModelError(nameof(model.DocumentNumber), "رقم جواز السفر يجب أن يكون بين 6 و20 حرفاً أو رقماً.");
                return View(model);
            }

            if (model.ExpiryDate <= DateTime.Today)
            {
                ModelState.AddModelError(nameof(model.ExpiryDate), "تاريخ انتهاء المستند المقروء يجب أن يكون في المستقبل.");
                return View(model);
            }

            var documentName = NormalizeIdentityName(model.DocumentHolderName);
            if (isNationalId && !IdentityNameMatcher.ContainsArabic(documentName))
            {
                ModelState.AddModelError(nameof(model.DocumentHolderName),
                    "الاسم المقروء من بطاقة الرقم القومي يجب أن يكون بالعربية. أعد التقاط الصورة أو اكتب الاسم العربي الظاهر على البطاقة.");
                return View(model);
            }

            if (!IdentityNameMatcher.Matches(model.DocumentHolderName, user.FullName))
            {
                ModelState.AddModelError(nameof(model.DocumentHolderName),
                    $"الاسم المقروء من المستند لا يطابق اسمك في الملف الشخصي ({user.FullName}). يجب أن يحتوي على أسماء ملفك الشخصي (اسمان على الأقل)، ويُسمح باسم إضافي. راجع القراءة أو عدّلها.");
                return View(model);
            }

            if (model.DocumentImage == null || model.DocumentImage.Length == 0)
            {
                ModelState.AddModelError(nameof(model.DocumentImage), "يرجى التقاط صورة واضحة لوجه المستند (الأمامي).");
                return View(model);
            }

            if (model.BackDocumentImage == null || model.BackDocumentImage.Length == 0)
            {
                ModelState.AddModelError(nameof(model.BackDocumentImage), "يرجى التقاط صورة ظهر المستند (الخلفي) لقراءة تاريخ الانتهاء.");
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(user.Email))
            {
                ModelState.AddModelError("", "لا يوجد بريد إلكتروني مسجل لحسابك لإرسال رمز التحقق إليه.");
                return View(model);
            }

            var frontUpload = await SaveDocumentImageAsync(model.DocumentImage, "front");
            if (frontUpload.Path == null)
            {
                ModelState.AddModelError(nameof(model.DocumentImage), frontUpload.Error ?? "تعذر حفظ صورة وجه المستند.");
                return View(model);
            }

            var backUpload = await SaveDocumentImageAsync(model.BackDocumentImage, "back");
            if (backUpload.Path == null)
            {
                DeleteDocumentImage(frontUpload.Path);
                ModelState.AddModelError(nameof(model.BackDocumentImage), backUpload.Error ?? "تعذر حفظ صورة ظهر المستند.");
                return View(model);
            }

            var savedDocumentPath = frontUpload.Path;
            var savedBackPath = backUpload.Path;

            // Save the captured document and the data read from it right now. The OTP step
            // only confirms the email; it must not be the step that decides whether the
            // capture is stored, because a lost session or a closed tab used to drop it.
            var verification = await _context.IdentityVerifications
                .FirstOrDefaultAsync(v => v.UserId == user.Id);
            var previousImagePath = verification?.FrontIdImagePath;
            var previousBackPath = verification?.BackIdImagePath;
            if (verification == null)
            {
                verification = new IdentityVerification { UserId = user.Id };
                _context.IdentityVerifications.Add(verification);
            }

            verification.DocumentType = model.DocumentType;
            verification.DocumentHolderName = documentName;
            verification.NationalIdNumber = documentNumber;
            verification.NationalIdExpiryDate = model.ExpiryDate;
            verification.FrontIdImagePath = savedDocumentPath;
            verification.BackIdImagePath = savedBackPath;
            if (string.IsNullOrWhiteSpace(verification.SelfieImagePath))
                verification.SelfieImagePath = "/images/verification/selfie-placeholder.svg";
            verification.Status = VerificationStatus.Pending;
            verification.AdminNote = null;
            verification.ReviewedByAdminId = null;
            verification.ReviewedAt = null;
            verification.SubmittedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "تعذر حفظ بيانات توثيق الهوية للمستخدم {UserId}", user.Id);
                DeleteDocumentImage(savedDocumentPath);
                DeleteDocumentImage(savedBackPath);
                ModelState.AddModelError("", "تعذر حفظ بيانات المستند في قاعدة البيانات. حاول مرة أخرى.");
                return View(model);
            }

            HttpContext.Session.SetString(VerificationIdKey, verification.Id.ToString(CultureInfo.InvariantCulture));

            // The replaced captures are no longer referenced by any record.
            if (!string.IsNullOrWhiteSpace(previousImagePath)
                && !string.Equals(previousImagePath, savedDocumentPath, StringComparison.OrdinalIgnoreCase)
                && previousImagePath.StartsWith("/uploads/verifications/", StringComparison.OrdinalIgnoreCase))
            {
                DeleteDocumentImage(previousImagePath);
            }
            if (!string.IsNullOrWhiteSpace(previousBackPath)
                && !string.Equals(previousBackPath, savedBackPath, StringComparison.OrdinalIgnoreCase)
                && previousBackPath.StartsWith("/uploads/verifications/", StringComparison.OrdinalIgnoreCase))
            {
                DeleteDocumentImage(previousBackPath);
            }

            _logger.LogInformation("تم حفظ صورتي مستند التوثيق للمستخدم {UserId} في {Front} و {Back}", user.Id, savedDocumentPath, savedBackPath);

            // Generate a 6-digit one-time password and keep it in the server-side session.
            var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString(CultureInfo.InvariantCulture);
            HttpContext.Session.SetString(OtpKey, otp);
            HttpContext.Session.SetString(OtpExpiryKey, DateTime.UtcNow.AddMinutes(5).ToString("O", CultureInfo.InvariantCulture));
            HttpContext.Session.SetString(PhoneKey, model.PhoneNumber);
            HttpContext.Session.SetString(EmailKey, user.Email);
            HttpContext.Session.SetString(DocTypeKey, model.DocumentType);
            HttpContext.Session.SetString(DocNumberKey, documentNumber);
            HttpContext.Session.SetString(DocExpiryKey, model.ExpiryDate.ToString("O", CultureInfo.InvariantCulture));
            HttpContext.Session.SetString(DocNameKey, documentName);
            HttpContext.Session.SetString(DocImageKey, savedDocumentPath);

            ViewBag.OtpEmail = user.Email;
            ViewBag.OtpPhone = model.PhoneNumber;

            var emailConfigured = _emailOptions.IsConfigured;
            var smsConfigured = _smsOptions.IsConfigured;

            if (!emailConfigured && !smsConfigured)
            {
                // Clearly-labelled local fallback: no OTP channel is actually configured.
                _logger.LogWarning("Email (SMTP) and SMS gateway are not configured. Demo verification OTP for {Email}: {Otp}", user.Email, otp);
                HttpContext.Session.SetString(SmsSentKey, "false");
                HttpContext.Session.SetString(EmailSentKey, "false");
                HttpContext.Session.SetString(PhoneSentKey, "false");
                ViewBag.SmsSent = false;
                ViewBag.EmailSent = false;
                ViewBag.PhoneSent = false;
                ViewBag.DemoOtp = otp;
                return View("ConfirmOtp");
            }

            var safeName = System.Net.WebUtility.HtmlEncode(user.FullName ?? string.Empty);
            var body = $@"<div dir=""rtl"" style=""font-family:Tahoma,Arial,sans-serif;max-width:480px;margin:auto;border:1px solid #e2e8f0;border-radius:12px;padding:24px;text-align:right"">
<h2 style=""color:#0d9488;margin-top:0"">سَلِّفني</h2>
<p>مرحباً {safeName}،</p>
<p>رمز توثيق هويتك هو:</p>
<p dir=""ltr"" style=""font-size:32px;font-weight:bold;letter-spacing:8px;text-align:center;color:#0f172a"">{otp}</p>
<p style=""color:#64748b;font-size:13px"">الرمز صالح لمدة 5 دقائق. إذا لم تطلب هذا الرمز فتجاهل الرسالة ولا تشاركه مع أحد.</p>
</div>";

            var emailSent = emailConfigured &&
                            await _emailSender.SendEmailAsync(user.Email, "رمز توثيق هويتك - سَلِّفني", body);
            if (emailConfigured && !emailSent)
                _logger.LogWarning("Verification OTP email could not be delivered to {Email}.", user.Email);

            var phoneSent = false;
            if (smsConfigured)
            {
                var smsBody = $"رمز توثيق هويتك في سَلِّفني هو {otp}. صالح 5 دقائق. لا تشاركه مع أحد.";
                var sms = await _smsSender.SendSmsAsync(model.PhoneNumber, smsBody);
                phoneSent = sms.Success;
                if (!sms.Success)
                    _logger.LogWarning("Verification SMS could not be delivered to {Phone}: {Error}", model.PhoneNumber, sms.Error);
            }

            if (!emailSent && !phoneSent)
            {
                // The capture is already stored; keep it so an email/SMS outage does not
                // lose the document the user just photographed.
                ModelState.AddModelError("", "تعذر إرسال رمز التحقق عبر البريد أو الرسائل النصية. بيانات المستند محفوظة، حاول مرة أخرى.");
                ViewBag.SmsSent = false;
                ViewBag.EmailSent = false;
                ViewBag.PhoneSent = false;
                ViewBag.DemoOtp = null;
                return View(model);
            }

            HttpContext.Session.SetString(SmsSentKey, "true");
            HttpContext.Session.SetString(EmailSentKey, emailSent ? "true" : "false");
            HttpContext.Session.SetString(PhoneSentKey, phoneSent ? "true" : "false");
            ViewBag.SmsSent = true;
            ViewBag.EmailSent = emailSent;
            ViewBag.PhoneSent = phoneSent;
            ViewBag.DemoOtp = null;
            return View("ConfirmOtp");
        }

        [HttpGet]
        public IActionResult ConfirmOtp()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString(OtpKey)))
                return RedirectToAction(nameof(Verify));

            ViewBag.PhoneNumber = HttpContext.Session.GetString(PhoneKey);
            ViewBag.OtpEmail = HttpContext.Session.GetString(EmailKey);
            var sent = HttpContext.Session.GetString(SmsSentKey) == "true";
            ViewBag.SmsSent = sent;
            ViewBag.EmailSent = HttpContext.Session.GetString(EmailSentKey) == "true";
            ViewBag.PhoneSent = HttpContext.Session.GetString(PhoneSentKey) == "true";
            ViewBag.DemoOtp = sent ? null : HttpContext.Session.GetString(OtpKey);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmOtp(string otp)
        {
            ViewBag.PhoneNumber = HttpContext.Session.GetString(PhoneKey);
            ViewBag.OtpEmail = HttpContext.Session.GetString(EmailKey);
            var smsSent = HttpContext.Session.GetString(SmsSentKey) == "true";
            ViewBag.SmsSent = smsSent;
            ViewBag.EmailSent = HttpContext.Session.GetString(EmailSentKey) == "true";
            ViewBag.PhoneSent = HttpContext.Session.GetString(PhoneSentKey) == "true";
            ViewBag.DemoOtp = smsSent ? null : HttpContext.Session.GetString(OtpKey);

            var expected = HttpContext.Session.GetString(OtpKey);
            var expiryRaw = HttpContext.Session.GetString(OtpExpiryKey);

            if (string.IsNullOrEmpty(expected) || string.IsNullOrEmpty(otp))
            {
                ModelState.AddModelError("", "انتهت جلسة التحقق. يرجى بدء التوثيق من جديد.");
                return View();
            }

            if (!DateTime.TryParse(expiryRaw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var expiry) || expiry < DateTime.UtcNow)
            {
                ModelState.AddModelError("", "انتهت صلاحية رمز التحقق. اطلب رمزاً جديداً.");
                return View();
            }

            if (!string.Equals(OtpNormalizer.Normalize(otp), expected, StringComparison.Ordinal))
            {
                ModelState.AddModelError("", "رمز التحقق غير صحيح. تأكد من الرمز المكون من 6 أرقام.");
                return View();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // The OTP confirms email ownership only. Identity badges are granted by an admin
            // after reviewing the submitted document, so IsVerified stays unchanged here.
            user.PhoneNumber = HttpContext.Session.GetString(PhoneKey);
            user.EmailConfirmed = true;
            await _userManager.UpdateAsync(user);

            // The capture was stored when the document was uploaded, so this step only
            // confirms the email and moves that same record to the admin review queue.
            var verification = await FindSavedVerificationAsync(user.Id);
            if (verification == null)
            {
                ModelState.AddModelError("", "لم يتم العثور على بيانات المستند المحفوظة. أعد التقاط الصورة مرة أخرى.");
                return View();
            }

            // Session values are the exact values that were validated; use them when present.
            var documentType = HttpContext.Session.GetString(DocTypeKey);
            var documentHolderName = HttpContext.Session.GetString(DocNameKey);
            var documentNumber = HttpContext.Session.GetString(DocNumberKey);
            var documentImagePath = HttpContext.Session.GetString(DocImageKey);
            var documentExpiryRaw = HttpContext.Session.GetString(DocExpiryKey);

            if (!string.IsNullOrWhiteSpace(documentType)) verification.DocumentType = documentType;
            if (!string.IsNullOrWhiteSpace(documentHolderName)) verification.DocumentHolderName = documentHolderName;
            if (!string.IsNullOrWhiteSpace(documentNumber)) verification.NationalIdNumber = documentNumber;
            if (!string.IsNullOrWhiteSpace(documentImagePath)) verification.FrontIdImagePath = documentImagePath;
            if (!string.IsNullOrWhiteSpace(documentExpiryRaw)
                && DateTime.TryParse(documentExpiryRaw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsedExpiry))
                verification.NationalIdExpiryDate = parsedExpiry;
            if (string.IsNullOrWhiteSpace(verification.SelfieImagePath))
                verification.SelfieImagePath = "/images/verification/selfie-placeholder.svg";

            verification.Status = VerificationStatus.Pending;
            verification.AdminNote = null;
            verification.ReviewedByAdminId = null;
            verification.ReviewedAt = null;
            verification.SubmittedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await _notifications.NotifyAdminsAsync(
                $"طلب توثيق هوية جديد قيد مراجعة الإدارة للمستخدم {user.FullName}.",
                "verification", "/Admin/Verifications");
            await _notifications.NotifyAsync(user.Id,
                "تم إرسال مستند الهوية: قيد مراجعة الإدارة.",
                "verification", "/Account/Profile");

            ClearOtpSession();
            TempData["VerificationSuccess"] = "تم تأكيد بريدك الإلكتروني وإرسال الهوية للمراجعة. الحالة قيد مراجعة الإدارة.";
            return RedirectToAction("Profile", "Account");
        }

        /// <summary>
        /// Returns the verification record saved for this user, preferring the row id kept in
        /// session. The user's existing row is the fallback, so a lost session still finds the
        /// captured document instead of dropping the submission.
        /// </summary>
        private async Task<IdentityVerification?> FindSavedVerificationAsync(string userId)
        {
            var idRaw = HttpContext.Session.GetString(VerificationIdKey);
            if (int.TryParse(idRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var verificationId))
            {
                var byId = await _context.IdentityVerifications
                    .FirstOrDefaultAsync(v => v.Id == verificationId && v.UserId == userId);
                if (byId != null) return byId;
            }

            return await _context.IdentityVerifications
                .FirstOrDefaultAsync(v => v.UserId == userId);
        }

        private async Task<(string? Path, string? Error)> SaveDocumentImageAsync(IFormFile file, string side)
        {
            if (file.Length == 0)
                return (null, "الصورة فارغة.");

            if (file.Length > 5 * 1024 * 1024)
                return (null, "حجم الصورة يجب ألا يتجاوز 5 ميجابايت.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp"))
                return (null, "يرجى استخدام صورة بصيغة JPG أو PNG أو WebP.");

            var header = new byte[12];
            await using (var probe = file.OpenReadStream())
            {
                var read = 0;
                while (read < header.Length)
                {
                    var n = await probe.ReadAsync(header.AsMemory(read, header.Length - read));
                    if (n == 0) break;
                    read += n;
                }
            }
            if (!EgyptianNationalId.HasImageSignature(header, extension))
                return (null, "الملف ليس صورة JPG أو PNG أو WebP صحيحة. التقط صورة جديدة للمستند.");

            var webRoot = _environment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
                // WebRootPath can be null on some hosting setups; fall back to the
                // conventional folder instead of refusing to store the capture.
                webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");

            var folderName = Guid.NewGuid().ToString("N");
            var folder = Path.Combine(webRoot, "uploads", "verifications", folderName);
            Directory.CreateDirectory(folder);

            var fileName = side + extension;
            var relativePath = $"/uploads/verifications/{folderName}/{fileName}";

            try
            {
                using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                await file.CopyToAsync(stream);
                return (relativePath, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "تعذر حفظ صورة المستند في {Folder}", folder);
                if (Directory.Exists(folder)) Directory.Delete(folder, true);
                return (null, "تعذر حفظ صورة المستند. حاول مرة أخرى.");
            }
        }

        private void DeleteDocumentImage(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || string.IsNullOrWhiteSpace(_environment.WebRootPath)) return;

            var fullPath = Path.Combine(_environment.WebRootPath, relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (!System.IO.File.Exists(fullPath)) return;

            System.IO.File.Delete(fullPath);
            var folder = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(folder) && !Directory.EnumerateFileSystemEntries(folder).Any())
                Directory.Delete(folder);
        }

        private static string NormalizeIdentityName(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;

            var normalized = OtpNormalizer.Normalize(value);
            var builder = new StringBuilder();

            foreach (var c in normalized)
            {
                if (c == '\u0640') continue; // Arabic tatweel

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

        private void ClearOtpSession()
        {
            HttpContext.Session.Remove(OtpKey);
            HttpContext.Session.Remove(OtpExpiryKey);
            HttpContext.Session.Remove(PhoneKey);
            HttpContext.Session.Remove(EmailKey);
            HttpContext.Session.Remove(DocTypeKey);
            HttpContext.Session.Remove(DocNumberKey);
            HttpContext.Session.Remove(DocExpiryKey);
            HttpContext.Session.Remove(DocNameKey);
            HttpContext.Session.Remove(DocImageKey);
            HttpContext.Session.Remove(VerificationIdKey);
            HttpContext.Session.Remove(SmsSentKey);
            HttpContext.Session.Remove(EmailSentKey);
            HttpContext.Session.Remove(PhoneSentKey);
        }
    }
}
