using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    
    public interface IImageService
    {
        
        /// <param name="file">The image file to upload from an HTTP request.</param>
        /// <param name="folderName">The target folder name relative to wwwroot (e.g., "images/products").</param>
        /// <returns>The relative URL path of the uploaded file (e.g., "/images/products/guid-filename.ext"), or null if upload fails.</returns>
        /// <exception cref="ArgumentNullException">Thrown when file is null or folderName is null/empty.</exception>
        /// <exception cref="InvalidOperationException">Thrown when file size is zero or directory creation fails.</exception>
        Task<string?> UploadImageAsync(IFormFile file, string folderName);

     
        /// <param name="imageUrl">The relative URL of the image to delete (e.g., "/images/products/guid-filename.ext").</param>
        void DeleteImage(string imageUrl);
    }
}
