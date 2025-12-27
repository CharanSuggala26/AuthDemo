using Microsoft.AspNetCore.Identity;

namespace AuthEx.Data
{
    public class DataSeeder
    {
        private IServiceProvider _serviceProvider;
        private AuthDBContext _context;

        public DataSeeder(IServiceProvider serviceProvider, AuthDBContext context)
        {
            _serviceProvider = serviceProvider;
            _context = context;
        }

        public async Task CreateRolesAsync()
        {
            _context.Database.EnsureCreated();
            var UserManager = _serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var RoleManager = _serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
  
            string[] roleNames = { "Admin", "User", "HR" };
            IdentityResult roleResult;

            foreach (var roleName in roleNames)
            {
                var roleExist = await RoleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                { 
                    roleResult = await RoleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            IdentityUser user = await UserManager.FindByEmailAsync("adminuser@gmail.com");

            if (user == null)
            {
                user = new IdentityUser()
                {
                    UserName = "adminuser@gmail.com",
                    Email = "adminuser@gmail.com",
                };
                await UserManager.CreateAsync(user, "Test@1234");
            }
            await UserManager.AddToRoleAsync(user, "Admin");

            IdentityUser user1 = await UserManager.FindByEmailAsync("generaluser@gmail.com");

            if (user1 == null)
            {
                user1 = new IdentityUser()
                {
                    UserName = "generaluser@gmail.com",
                    Email = "generaluser@gmail.com",
                };
                await UserManager.CreateAsync(user1, "Test@1234");
            }
            await UserManager.AddToRoleAsync(user1, "User");

            IdentityUser user2 = await UserManager.FindByEmailAsync("HRuser@gmail.com");

            if (user2 == null)
            {
                user2 = new IdentityUser()
                {
                    UserName = "HRuser@gmail.com",
                    Email = "HRuser@gmail.com",
                };
                await UserManager.CreateAsync(user2, "Test@1234");
            }
            await UserManager.AddToRoleAsync(user2, "HR");

        }
    }
}
