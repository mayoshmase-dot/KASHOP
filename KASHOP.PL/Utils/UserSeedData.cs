using KASHOP.BLL.Common;
using KASHOP.DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace KASHOP.PL.Utils
{
    public class UserSeedData : ISeedData
    {
        private readonly UserManager<ApplictionUser> _userManager;
        private readonly IConfiguration _configuration;

        public UserSeedData(UserManager<ApplictionUser> userManager, IConfiguration configuration)
        {

            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task DataSeed()
        {
           await  CreateUserAsync("super@admin.com","Super Admin", "superadmin", _configuration["SeedUsers:SuperAdminPassword"],AppRoles.SuperAdmin);
           await CreateUserAsync("admin@admin.com", "Admin", "admin", _configuration["SeedUsers:AdminPassword"], AppRoles.Admin);
           await CreateUserAsync("user@admin.com", "User", "user", _configuration["SeedUsers:UserPassword"], AppRoles.User);

        }

        private async Task CreateUserAsync(string Email, string FullName, string UserName, string Password, string Role)
        {

            if (await _userManager.FindByEmailAsync(Email) is not null) return;


            var user = new ApplictionUser { Email = Email, FullName = FullName, UserName = UserName, EmailConfirmed = true };
            var createResult = await _userManager.CreateAsync (user, Password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException($"faild to seed user {Email} : {GetErrors(createResult)}");
            }
            var roleResult = await _userManager.AddToRoleAsync(user, Role);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException($"faild to seed user { Email } : {GetErrors(roleResult)}");
            }
        }

        private static string GetErrors(IdentityResult result)
        {
            return string.Join(" , " , result.Errors.Select(e =>e.Description));
        }
    }
};