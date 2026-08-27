using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using PharmaApplication.Services;
using PharmaComponents;
using PharmaComponents.Models;
using PharmaDatabase;

namespace PharmaApplication
{
    public class Program
    {
        public async static Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<CategoryService>();
            builder.Services.AddScoped<MedicineService>();
            builder.Services.AddScoped<SupplierService>();
            builder.Services.AddScoped<PrescriptionService>();

            builder.Services.AddHttpClient<IEmailService, ResendEmailService>();

            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("ForgotPassword", opt =>
                {
                    opt.PermitLimit = 3;
                    opt.Window = TimeSpan.FromMinutes(1);
                });
            });

            builder.Services.AddDbContext<PharmaAppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            // ASP.NET Core Identity
            builder.Services.AddIdentity<Users, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;

                options.User.RequireUniqueEmail = true;

                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedPhoneNumber = false;
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddEntityFrameworkStores<PharmaAppDbContext>()
            .AddDefaultTokenProviders();

            // Google Authentication
            builder.Services
                .AddAuthentication()
                .AddGoogle(options =>
                {
                    options.ClientId =
                        builder.Configuration["Authentication:Google:ClientId"]!;

                    options.ClientSecret =
                        builder.Configuration["Authentication:Google:ClientSecret"]!;

                    options.CallbackPath = "/Account/GoogleCallback";

                    // Ensure correlation cookie works over local HTTP
                    options.CorrelationCookie.SameSite = SameSiteMode.Lax;
                    options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                });

            builder.Services.AddSession();

            var app = builder.Build();

            await SeedService.SeedDatabase(app.Services);

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }

            app.UseSession();

            app.UseRouting();

            app.UseRateLimiter();

            // Authentication must come before Authorization.
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            )
            .WithStaticAssets();

            app.Run();
        }
    }
}