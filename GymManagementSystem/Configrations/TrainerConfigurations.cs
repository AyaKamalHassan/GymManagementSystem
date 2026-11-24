using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configrations
{
    public class TrainerConfigurations:GymUserConfigurtions<Trainer> ,IEntityTypeConfiguration<Trainer>
    {
       public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            base.Configure(builder);
        }

    }
}
