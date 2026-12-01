using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Description Is Required")]
        [StringLength(200,MinimumLength =5,ErrorMessage = "Description must be between 5 and 200")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "DurationDayes Is Required")]

        [Range(1,365, ErrorMessage = "DurationDays must be between 1 and 365")]
        public int DurationDays {  get; set; }
        [Required(ErrorMessage = "Price Is Required")]

        [Range(0.1, 10000, ErrorMessage = "Price must Greater than 0")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        //RelationShip
        public ICollection<MemberShip> PlanSubscrptions { get; set; } = default!;
    }
}
