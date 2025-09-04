using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System.Text;
using Microsoft.IdentityModel.Tokens;
namespace CandidateApi.Data
{
    public class SeedData : IHostedService
    {
        private readonly IServiceProvider _services;
        public SeedData(IServiceProvider services) => _services = services;
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = _services.CreateScope();
            var roleMgr =
            scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr =
            scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            string[] roles = new[] { "Admin", "User" };
            foreach (var r in roles)
            {
                if (!await roleMgr.RoleExistsAsync(r))
                    await roleMgr.CreateAsync(new IdentityRole(r));
            }
            var adminEmail = "admin@local";
            var admin = await userMgr.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email =
                adminEmail,
                    EmailConfirmed = true
                };
                await userMgr.CreateAsync(admin, "Admin123!");
                await userMgr.AddToRoleAsync(admin, "Admin");
            }
        }
        public Task StopAsync(CancellationToken cancellationToken) =>
        Task.CompletedTask;
    }
}