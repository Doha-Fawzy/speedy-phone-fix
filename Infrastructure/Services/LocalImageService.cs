//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Http;
//using System;
//using System.IO;
//using System.Threading.Tasks;
//using SPEEDYPHONEFIX.v2.Application.Interfaces;

//namespace SPEEDYPHONEFIX.v2.Infrastructure.Services
//{
//    /// <summary>
//    /// Implements local file system image storage with IImageService contract.
//    /// Saves images to wwwroot/{folderName} and stores relative URLs in the database.
//    /// </summary>
//    public class LocalImageService : IImageService
//    {
//        private readonly IWebHostEnvironment _webHostEnvironment;

//        /// <summary>
//        /// Initializes a new instance of the LocalImageService class.
//        /// </summary>
//        /// <param name="webHostEnvironment">Provides access to the web application's file system paths.</param>
//        /// <exception cref="ArgumentNullException">Thrown when webHostEnvironment is null.</exception>
//        public LocalImageService(IWebHostEnvironment webHostEnvironment)
//        {
//            _webHostEnvironment = webHostEnvironment ?? throw new ArgumentNullException(nameof(webHostEnvironment));
//        }

//        /// <summary>
//        /// Uploads an image file to the specified folder within wwwroot asynchronously.
//        /// </summary>
//        /// <param name="file">The image file to upload.</param>
//        /// <param name="folderName">The target folder relative to wwwroot (e.g., "images/products").</param>
//        /// <returns>Relative URL of the uploaded file, or null if validation fails.</returns>
//        /// <exception cref="ArgumentNullException">Thrown when file or folderName is null.</exception>
//        /// <exception cref="InvalidOperationException">Thrown when file is empty or directory creation fails.</exception>
//        public async Task<string?> UploadImageAsync(IFormFile file, string folderName)
//        {
//            // Validate input parameters
//            if (file == null)
//                throw new ArgumentNullException(nameof(file), "File cannot be null.");

//            if (string.IsNullOrWhiteSpace(folderName))
//                throw new ArgumentNullException(nameof(folderName), "Folder name cannot be null or empty.");

//            if (file.Length == 0)
//                throw new InvalidOperationException("Uploaded file is empty.");

//            try
//            {
//                // Construct the full directory path within wwwroot
//                string webRootPath = _webHostEnvironment.WebRootPath;
//                string targetDirectory = Path.Combine(webRootPath, folderName);

//                // Create directory if it doesn't exist
//                if (!Directory.Exists(targetDirectory))
//                {
//                    Directory.CreateDirectory(targetDirectory);
//                }

//                // Generate a unique filename using GUID + original file extension
//                string fileExtension = Path.GetExtension(file.FileName);
//                string uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
//                string filePath = Path.Combine(targetDirectory, uniqueFileName);

//                // Save file to disk using FileStream for efficient async I/O
//                using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
//                {
//                    await file.CopyToAsync(fileStream);
//                }

//                // Return relative URL path
//                string relativeUrl = $"/{folderName}/{uniqueFileName}".Replace("\\", "/");
//                return relativeUrl;
//            }
//            catch (UnauthorizedAccessException ex)
//            {
//                throw new InvalidOperationException(
//                    $"Access denied when writing to directory: {folderName}. " +
//                    "Ensure the application has write permissions to the wwwroot folder.",
//                    ex);
//            }
//            catch (DirectoryNotFoundException ex)
//            {
//                throw new InvalidOperationException(
//                    $"Directory path is invalid: {folderName}. " +
//                    "Check that the wwwroot path is correctly configured.",
//                    ex);
//            }
//            catch (IOException ex)
//            {
//                throw new InvalidOperationException(
//                    $"An I/O error occurred while uploading the file: {file.FileName}. " +
//                    "The file may be in use by another process.",
//                    ex);
//            }
//        }

//        /// <summary>
//        /// Deletes an image file from disk based on its relative URL.
//        /// </summary>
//        /// <param name="imageUrl">The relative URL of the image to delete (e.g., "/images/products/guid-filename.ext").</param>
//        public void DeleteImage(string imageUrl)
//        {
//            // Handle null or empty URLs gracefully
//            if (string.IsNullOrWhiteSpace(imageUrl))
//                return;

//            try
//            {
//                string webRootPath = _webHostEnvironment.WebRootPath;

//                // Convert relative URL back to physical path
//                // Remove leading slash if present
//                string relativePath = imageUrl.TrimStart('/');
//                string physicalPath = Path.Combine(webRootPath, relativePath);

//                // Normalize path to prevent directory traversal attacks
//                string fullPath = Path.GetFullPath(physicalPath);
//                string fullWebRootPath = Path.GetFullPath(webRootPath);

//                // Ensure the file is within wwwroot for security
//                if (!fullPath.StartsWith(fullWebRootPath, StringComparison.OrdinalIgnoreCase))
//                {
//                    // File is outside wwwroot, don't delete for security reasons
//                    return;
//                }

//                // Delete the file if it exists
//                if (File.Exists(fullPath))
//                {
//                    File.Delete(fullPath);
//                }
//            }
//            catch (UnauthorizedAccessException)
//            {
//                // Log silently in case of permission issues during deletion
//                // This prevents exceptions from blocking other operations
//            }
//            catch (IOException)
//            {
//                // Log silently in case file is in use or other I/O issues
//                // Allows cleanup operations to continue
//            }
//            catch (ArgumentException)
//            {
//                // Invalid path characters or other path-related issues
//                // Silently ignore to prevent exceptions during cleanup
//            }
//        }
//    }
//}

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Infrastructure.Services
{
    public class LocalImageService : IImageService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<LocalImageService> _logger;

        // قائمة بالامتدادات المسموح بها للصور
        private static readonly HashSet<string> _allowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp"
        };

        public LocalImageService(IWebHostEnvironment webHostEnvironment, ILogger<LocalImageService> logger)
        {
            _webHostEnvironment = webHostEnvironment ?? throw new ArgumentNullException(nameof(webHostEnvironment));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<string?> UploadImageAsync(IFormFile file, string folderName)
        {
            if (file == null)
                throw new ArgumentNullException(nameof(file), "File cannot be null.");

            if (string.IsNullOrWhiteSpace(folderName))
                throw new ArgumentNullException(nameof(folderName), "Folder name cannot be null or empty.");

            if (file.Length == 0)
                throw new InvalidOperationException("Uploaded file is empty.");

            // 1. التحقق من امتداد الملف لأسباب أمنية
            string fileExtension = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(fileExtension) || !_allowedExtensions.Contains(fileExtension))
            {
                throw new InvalidOperationException($"Invalid image format '{fileExtension}'. Only JPG, PNG, GIF, and WEBP are allowed.");
            }

            try
            {
                string webRootPath = _webHostEnvironment.WebRootPath
                    ?? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");

                // تنظيف اسم المجلد لتفادي تكرار الشرطات المائلة
                string sanitizedFolder = folderName.Trim('/', '\\');
                string targetDirectory = Path.Combine(webRootPath, sanitizedFolder);

                if (!Directory.Exists(targetDirectory))
                {
                    Directory.CreateDirectory(targetDirectory);
                }

                string uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                string filePath = Path.Combine(targetDirectory, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    await file.CopyToAsync(fileStream);
                }

                // ارجاع المسار بشكل نظيف
                return $"/{sanitizedFolder}/{uniqueFileName}".Replace("\\", "/");
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Access denied when writing to directory: {FolderName}", folderName);
                throw new InvalidOperationException($"Access denied when writing to directory: {folderName}.", ex);
            }
            catch (Exception ex) when (ex is DirectoryNotFoundException || ex is IOException)
            {
                _logger.LogError(ex, "I/O error occurred while uploading file: {FileName}", file.FileName);
                throw new InvalidOperationException($"An error occurred while uploading the file: {file.FileName}.", ex);
            }
        }

        public void DeleteImage(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            try
            {
                string webRootPath = _webHostEnvironment.WebRootPath
                    ?? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");

                string relativePath = imageUrl.TrimStart('/', '\\');
                string physicalPath = Path.Combine(webRootPath, relativePath);

                string fullPath = Path.GetFullPath(physicalPath);
                string fullWebRootPath = Path.GetFullPath(webRootPath);

                if (!fullPath.StartsWith(fullWebRootPath, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Security Alert: Attempted path traversal deletion: {ImageUrl}", imageUrl);
                    return;
                }

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ مع عدم إيقاف التنفيذ
                _logger.LogError(ex, "Failed to delete image at path: {ImageUrl}", imageUrl);
            }
        }
    }
}
