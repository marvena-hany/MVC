using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Entites.Identity;
using MVC.Profiles;
using MVC.Repositories.Classes;
using MVC.Repositories.Interfaces;
using MVC.Services.Classess;
using MVC.Services.Interfaces;
using GymManagement;
using MVC.DataSeeding;
using MVC.MailHelpers;


namespace MVC
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

           
            builder.Services.AddControllersWithViews();

            #region Identity
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail= true;
                options.Password.RequiredLength = 6;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
               
            }).AddEntityFrameworkStores<GymDbContext>()
               .AddDefaultTokenProviders();

            #endregion
            #region Services
            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddAutoMapper(config => { config.AddProfile<MappingProfile>(); });
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>() ;
            builder.Services.AddScoped<IMailService, MailService>();
            #endregion



            var app = builder.Build();
            await app.MigrateAndSeedAsync();
          
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
