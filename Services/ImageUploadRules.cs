using SalefnyMVC.Services;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
namespace SalefnyMVC.Services
{
           /// <summary>
          /// One set of rules for every six-angle photo upload: listing photos, owner-request photos and
         /// booking inspection photos. It checks the real file content, not only the file name.
        /// </summary>
        public static class ImageUploadRules
        {
            public const int AngleCount = 6;
            public const long MaxFileBytes = 5 * 1024 * 1024;
            public const string AcceptAttribute = ".jpg,.jpeg,.png,.webp";
    
            private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    
            /// <summary>True for photos stored by this app for listings (directly or via an approved owner request).</summary>
            public static bool IsStoredItemPhoto([NotNullWhen(true)] string? webPath) =>
                   !string.IsNullOrWhiteSpace(webPath)
                   && (webPath.StartsWith("/uploads/items/", StringComparison.Ordinal)
                       || webPath.StartsWith("/uploads/owner-requests/", StringComparison.Ordinal));
    
            /// <summary>
            /// Validates every non-null file (extension, size, real image signature) and rejects the same photo
            /// used for two angles. Returns an Arabic error message (or null) and the hash of each file keyed by
            /// its angle number (1-based).
            /// </summary>
            public static async Task<(string? Error, Dictionary<int, string> Hashes)> ValidateSetAsync(
                IReadOnlyList<IFormFile?> files)
            {
                var hashes = new Dictionary<int, string>();
                for (var i = 0; i<files.Count; i++)
                {
                    var file = files[i];
                    if (file == null) continue;
    
                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!AllowedExtensions.Contains(extension))
                        return ("صور الفحص يجب أن تكون بصيغة JPG أو PNG أو WebP.", hashes);
    
                    if (file.Length > MaxFileBytes)
                        return ("حجم كل صورة يجب ألا يتجاوز 5 ميجابايت.", hashes);
    
                    if (!await HasImageSignatureAsync(file, extension))
                        return ("أحد الملفات ليس صورة صالحة. ارفع صور JPG أو PNG أو WebP حقيقية.", hashes);
    
                    var hash = await HashAsync(file);
                    if (hashes.ContainsValue(hash))
                        return ("يجب أن تكون الصور الست لزوايا مختلفة فعلية. لا يمكن استخدام الصورة نفسها لأكثر من زاوية.", hashes);
    
                    hashes[i + 1] = hash;
                }

             return (null, hashes);
            }
   
        public static async Task<string> HashAsync(IFormFile file)
        {
                 await using var stream = file.OpenReadStream();
                 return Convert.ToHexString(await SHA256.HashDataAsync(stream));
        }

        private static async Task<bool> HasImageSignatureAsync(IFormFile file, string extension)
        {
                var header = new byte[12];
                await using var stream = file.OpenReadStream();
                var read = 0;
                 while (read < header.Length)
                 {
                        var n = await stream.ReadAsync(header.AsMemory(read, header.Length - read));
                        if (n == 0) break;
                        read += n;
                 }
    
                 return EgyptianNationalId.HasImageSignature(header, extension);
        }
     }
}