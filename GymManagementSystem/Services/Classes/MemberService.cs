using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;
using System.Security.Policy;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;

        public MemberService(IMemberRepository memberRepository,IMapper mapper ,IMembershipRepository membershipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
          _membershipRepository = membershipRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct)
        {
            var IsOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!IsOld) return false;
            var EmailExist=await _memberRepository.AnyAsync(m=>m.Email == model.Email,ct);
            var PhoneExist=await _memberRepository.AnyAsync(m=>m.Phone == model.Phone,ct);
            if(EmailExist ||PhoneExist) return false;
            var member=_mapper.Map<CreateMemberViewModel,Member>(model);
            return await _memberRepository.AddAsync(member)>0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members =await _memberRepository.GetAllMembersAsync(ct);

            //map
            //return members.Select(m => new MemberViewModel()
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //    Gender = m.Gender.ToString()
            //});

           return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int memberId, CancellationToken ct)
        {
            var now= DateTime.UtcNow;
            var member= await _memberRepository.GetMemberByIdWithCurrentOrUpcommingMembershipAsync(memberId,now,ct);
            if (member is null) return null;
            var memberViewModel =_mapper.Map<MemberDetailsViewModel>(member);
            //new MemberDetailsViewModel()
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Address = $"{member.Address.BuildingNumber} - {member.Address.Street} -{member.Address.City}",
            //    PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan.Name,
            //    MembershipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    MembershipStatus = member.MemberSubscriptions.FirstOrDefault()?.Status



            //};
            return memberViewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct)
        {
           //Get data=>repo
          var member=await _memberRepository.FirstOrDefaultAsync(m=>m.Id==id,ct:ct);
            if(member is not null)
            {
                return _mapper.Map<Member, UpdateMemberViewModel>(member);

            }
            else
            {
                return null;
            }

            //mapinng
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct)
        {
            //Check Active MemberShip
            var HasActiveMemberShip=await _membershipRepository.AnyAsync(m=>m.MemberId==id&&m.EndDate>DateTime.Now,ct);

            if(HasActiveMemberShip)
            {
                return false;
            }

            //remove
            var member =await _memberRepository.FirstOrDefaultAsync(x=>x.Id==id,true,ct);
        return await _memberRepository.DeleteAsync(member,ct)>0;

        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var EmailExist=await _memberRepository.AnyAsync(m=>m.Email==model.Email&&m.Id!=id);
            if (EmailExist) return false;
            var PhoneExist = await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id);
            if (PhoneExist) return false;

            //getmember
            var member =await _memberRepository.FirstOrDefaultAsync(x => x.Id==id,true, ct);
            if (member is null) { 
            
            return false;
            }

            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.Now;
            return await _memberRepository.UpdateAsync(ct)>0;
        }
    }
}
