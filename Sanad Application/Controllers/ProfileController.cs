using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.Shared;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;


namespace Sanad_Application.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/profile")]
    public class ProfileController : ControllerBase
    {
        private readonly IUserService _userService;

        public ProfileController(IUserService userService)
        {
            _userService = userService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var profile = await _userService.GetProfileAsync(userId);

            return Ok(new ApiResponse<UserProfileDto>
            {
                StatusCode = 200,
                Message = "تم جلب بيانات الملف الشخصي",
                Data = profile
            });
        }

        //[HttpGet]
        //public async Task<IActionResult> GetProfile()
        //{
        //    var profile = await _userService.GetProfileAsync(GetUserId());

        //    return Ok(new ApiResponse<UserProfileDto>
        //    {
        //        StatusCode = 200,
        //        Message = "تم جلب بيانات الملف الشخصي",
        //        Data = profile
        //    });
        //}

        [HttpPut]
        public async Task<IActionResult> UpdateProfile(UpdateUserProfileDto dto)
        {
            await _userService.UpdateProfileAsync(GetUserId(), dto);

            return Ok(new ApiResponse<string>
            {
                StatusCode = 200,
                Message = "تم تعديل البيانات بنجاح",
                Data = null
            });
         
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile image)
        {
            if (image == null || image.Length == 0)
                return BadRequest("الصورة غير صالحة");

            var allowed = new[] { ".jpg", ".jpeg", ".png" };
            var ext = Path.GetExtension(image.FileName).ToLower();

            if (!allowed.Contains(ext))
                return BadRequest("نوع الصورة غير مدعوم");

            var userId = GetUserId();

            // 1️⃣ نجيب البروفايل الحالي
            var profile = await _userService.GetProfileAsync(userId);

            // 2️⃣ نحذف الصورة القديمة لو موجودة ومش default
            if (!string.IsNullOrEmpty(profile.ProfileImageUrl) &&
                !profile.ProfileImageUrl.Contains("default.png"))
            {
                var oldImagePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    profile.ProfileImageUrl.TrimStart('/').Replace("/", "\\")
                );

                if (System.IO.File.Exists(oldImagePath))
                    System.IO.File.Delete(oldImagePath);
            }

            // 3️⃣ نرفع الصورة الجديدة
            var fileName = $"{Guid.NewGuid()}{ext}";
            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/images/profile"
            );

            Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await image.CopyToAsync(stream);

            // 4️⃣ نحدّث الـ DB بالمسار الجديد
            var imageUrl = $"/images/profile/{fileName}";
            await _userService.UpdateProfileImageAsync(userId, imageUrl);

            return Ok(new ApiResponse<string>
            {
                StatusCode = 200,
                Message = "تم رفع الصورة بنجاح",
                Data = imageUrl
            });
        }




    }

}
