using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;

namespace Dotnethub_BussinessLayer.Interfaces
{
    public interface IImageService
    {
        Task<ImageUploadResult> UploadPhotoAsync(IFormFile file);
        Task<ImageUploadResult> UploadProfilePic(IFormFile file);
        Task<ImageUploadResult> UploadIconImage(IFormFile file);
        Task<DeletionResult> DeletePhotoAsync(string publicId);
    }
}
