using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialtiescs Specialtiescs { get; set; }
        #region Relation

        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
        #endregion
    }
}
