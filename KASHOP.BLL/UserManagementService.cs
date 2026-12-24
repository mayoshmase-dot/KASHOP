using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Mapster;

namespace KASHOP.BLL
{
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<ApplictionUser> _userManager;

        public UserManagementService(UserManager<ApplictionUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<List<UserResponse>> GetUsersAsync(CancellationToken cancellationToken = default)
        {
            var users= await _userManager.Users.AsNoTracking().ToListAsync(cancellationToken);
            var response = new List<UserResponse>();
            foreach (var user in users)
            {
                var role = await _userManager.GetRolesAsync(user);
                var userResponse = user.Adapt<UserResponse>();
                userResponse.Role = role.FirstOrDefault();
                userResponse.IsBlocked = IsBlocked(user);
                response.Add(userResponse);
            }
            return response;
        }

        private static bool IsBlocked (ApplictionUser user)
        {
            return user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow.AddYears(100);

        }
    }
}
