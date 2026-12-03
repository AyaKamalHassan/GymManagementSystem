using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members =await _memberRepository.GetAllMembersAsync(ct);

            //map
            return members.Select(m => new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int memberId, CancellationToken ct)
        {
            var now= DateTime.UtcNow;
            var member= await _memberRepository.GetMemberByIdWithCurrentOrUpcommingMembershipAsync(memberId,now,ct);
            if (member is null) return null;
            var memberViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} -{member.Address.City}",
                PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan.Name,
                MembershipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
                MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
                MembershipStatus = member.MemberSubscriptions.FirstOrDefault()?.Status



            };
            return memberViewModel;
        }
    }
}
