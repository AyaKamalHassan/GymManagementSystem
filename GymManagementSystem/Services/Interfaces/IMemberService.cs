using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        //Get All Member [id,name,email,phone,gender]
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct);

        //Get Member Details with plan [Active -Upcomming] if exist
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int memberId,CancellationToken ct);
        //create member
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct);
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct);
        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);

        Task<bool> RemoveMemberAsync (int id, CancellationToken ct);

    }
}
