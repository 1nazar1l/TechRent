using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechRent.Data;
using Microsoft.AspNetCore.Identity.UI;
using TechRent.Services; // �������� ��� ������

namespace TechRent
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.Configure<SeedAccountsOptions>(
                builder.Configuration.GetSection(SeedAccountsOptions.SectionName));

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            // ��������� IDENTITY
            //builder.Services.AddDefaultIdentity<IdentityUser>(options =>
            //{
            //    options.SignIn.RequireConfirmedAccount = true; // ������ �� true ��� ������������� email
            //    options.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultEmailProvider;
            //})
            //.AddRoles<IdentityRole>()
            //.AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddDefaultIdentity<IdentityUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false; // �������� ��� ������������
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddRazorPages(); // �����: ��������� ��������� Razor Pages ��� Identity

            // ����������� EmailSender (�������� ��� ������)
            builder.Services.AddTransient<IEmailSender, EmailSender>();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication(); // ����������� ��� Identity
            app.UseAuthorization();

            // Admin users can access only the admin panel (and logout).
            app.Use(async (context, next) =>
            {
                var user = context.User;
                if (user.Identity?.IsAuthenticated == true && user.IsInRole("Admin"))
                {
                    var path = context.Request.Path.Value ?? string.Empty;
                    var canAccess = path.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase)
                        || path.StartsWith("/Account/Logout", StringComparison.OrdinalIgnoreCase);

                    if (!canAccess)
                    {
                        context.Response.Redirect("/Admin/Index");
                        return;
                    }
                }

                await next();
            });

            // �����: ��������� �������� ��� Razor Pages Identity
            app.MapRazorPages(); // ��� ����� ��������!
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // ������������� ��
            using (var scope = app.Services.CreateScope())
            {
                await DbInitializer.Initialize(scope.ServiceProvider);
            }

            app.Run();
        }
    }
}