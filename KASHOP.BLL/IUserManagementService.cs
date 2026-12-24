using KASHOP.DAL.DTO.Responses;

namespace KASHOP.BLL
{
    public interface IUserManagementService
    {
        Task<List<UserResponse>>GetUsersAsync(CancellationToken cancellationToken = default);
    }
}
