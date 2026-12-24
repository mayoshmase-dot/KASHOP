namespace KASHOP.DAL.DTO.Responses
{
    public class UserDetailsResponse
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool IsBlocked { get; set; }
        public bool EmailConfirmed { get; set; }
        public string? Password { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }

        public DateTimeOffset? LockOutEnd { get; set; }
        public int AccessFaildCount { get; set; }
    }
}
