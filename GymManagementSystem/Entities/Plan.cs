using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
       
        public string Description { get; set; } = default!;

        public int DurationDays {  get; set; }

        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        //RelationShip
        public ICollection<MemberShip> PlanSubscrptions { get; set; } = default!;
    }
}
