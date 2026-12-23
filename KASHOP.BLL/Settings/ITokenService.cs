using KASHOP.DAL.Models;

namespace KASHOP.BLL.Settings
{
    public interface ITokenService
    {
        Task<string> GenerateJwt(ApplictionUser user);
        string GenerateRefreshToken();
        string HashToken(string token);
    }
}
