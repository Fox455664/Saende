using Microsoft.AspNetCore.Http;
using Sanad.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserProfileDto> GetProfileAsync(int userId);
        Task UpdateProfileAsync(int userId, UpdateUserProfileDto dto);
        Task UpdateProfileImageAsync(int userId, string imageUrl);

    }
}
