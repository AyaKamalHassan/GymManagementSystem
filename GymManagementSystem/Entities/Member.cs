namespace GymManagementSystem.Entities
{
    public class Member:GymUser
    {
        public string? Photo {  get; set; }

        //relationship
        public ICollection<MemberShip> MemberSubscriptions { get; set; } = default!;
    }
}
