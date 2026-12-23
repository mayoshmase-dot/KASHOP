using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Models
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string TokenHash { get; set; } = null;
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; } 
        public DateTime? RevokedAt { get; set; }
        public string UserId { get; set; }
        public ApplictionUser User { get; set; }
        public bool IsActive => RevokedAt is null && DateTime.UtcNow < ExpiresAt;
    }
}
