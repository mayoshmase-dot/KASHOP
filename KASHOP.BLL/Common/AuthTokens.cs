using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL.Common
{
    public class AuthTokens
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public DateTime RefreshTokenExpiresAt { get; set; }
    }
}
