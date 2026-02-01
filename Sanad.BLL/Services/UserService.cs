using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.DAL.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace Sanad.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepo.GetAllUsersAsync();

            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Email = u.Email,
                FullName = u.FullName,
                Role = u.Role
            }).ToList();
        }

        public async Task<UserProfileDto> GetProfileAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId)
                ?? throw new Exception("User not found");

            return new UserProfileDto
            {
                FullName = user.FullName,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber!,
                Age = user.Age,
                Role = user.Role,
                ProfileImageUrl = string.IsNullOrEmpty(user.ProfileImageUrl)
                    ? "/images/profiles/default.png"
                    : user.ProfileImageUrl
            };
        }

        public async Task UpdateProfileAsync(int userId, UpdateUserProfileDto dto)
        {
            var user = await _userRepo.GetByIdAsync(userId)
                ?? throw new Exception("User not found");

            user.FullName = dto.FullName;
            user.PhoneNumber = dto.PhoneNumber;
            user.Age = dto.Age;

            await _userRepo.UpdateAsync(user);
        }

        public async Task UpdateProfileImageAsync(int userId, string imageUrl)
        {
            var user = await _userRepo.GetByIdAsync(userId)
                ?? throw new Exception("User not found");

            user.ProfileImageUrl = imageUrl;
            await _userRepo.UpdateAsync(user);
        }

      
    }

    

}
