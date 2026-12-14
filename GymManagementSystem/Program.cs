using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using GymManagementSystem.Profiles;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews(o =>
            {
                o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                // options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

            });

            builder.Services.AddScoped<IPlanService, PlanService>();
            //builder.Services.AddKeyedScoped<IPlanRepository, PlanRepository>("First");
           // builder.Services.AddKeyedScoped<IPlanRepository, mockPlanRepository>("2nd");
           builder.Services.AddScoped<IMemberRepository,MemberRepository>();
           builder.Services.AddScoped<IMemberService,MemberService>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();

            #region Trainer
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            #endregion

            builder.Services.AddAutoMapper(mapper => mapper.AddProfile(new MappingProfile()));
            var app = builder.Build();

            #region Data Seeding And Migrate Database
            await app.MigrateAndSeedingDatabaseAsync();
            #endregion
      




            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
