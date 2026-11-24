using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.Entities
{
    public class MemberShip:BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        //relationships
        public Member MemberId { get; set; }
        public Member Member { get; set; } = default!;

        public int PlanId { get; set; } 
        public Plan Plan { get; set; } = default!;

        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "UpComing" :
            EndDate > DateTime.Now ? "Active" : "Expired";


    }
}
