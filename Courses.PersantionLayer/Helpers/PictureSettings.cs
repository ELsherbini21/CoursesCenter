using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.AspNetCore.Hosting;
namespace Dummy.NewProject.Helpers
{
    public class PictureSettings
    {
        private IWebHostEnvironment _env;
        private IUnitOfWork unitOfWork;
        private readonly UserManager<AppUser> userManager;

        public PictureSettings(IWebHostEnvironment env, UserManager<AppUser> userManager, IUnitOfWork unitOfWork)
        {
            _env = env;
            this.userManager = userManager;
            this.unitOfWork = unitOfWork;
        }

        public async Task<string> UpdateProfilePictureAsync(string userId, IFormFile file)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user == null) return null;

            // Delete old photo
            if (!string.IsNullOrEmpty(user.ProfilePicturePath))
            {
                var oldPath = Path.Combine(_env.WebRootPath, user.ProfilePicturePath.TrimStart('/'));
                if (File.Exists(oldPath)) File.Delete(oldPath);
            }

            // Upload new one
            var folder = Path.Combine(_env.WebRootPath, "images/users");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

            string fullPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            user.ProfilePicturePath = "/images/users/" + fileName;

            await userManager.UpdateAsync(user);

            unitOfWork.Commit();

            return user.ProfilePicturePath;
        }
    }
}


