using EventTicketAPI.Entities;
using Microsoft.AspNetCore.Identity;

namespace EventTicketAPI.Data.Seed
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

            string[] roleNames = { "Admin", "Member" };

            foreach(var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if(!roleExist)
                {
                    //rol oluşturma
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            //varsayılan bir admin kullanıcısı oluşturma
            var adminUser = await userManager.FindByEmailAsync("admin@example.com");
            if(adminUser == null)
            {
                var newAdminUser = new User()
                {
                    UserName = "admin",
                    Email = "admin@example.com",
                    EmailConfirmed = true //e-posta onayı gerekirse
                };

                var createAdminResult = await userManager.CreateAsync(newAdminUser, "Admin123!");
                if(createAdminResult.Succeeded)
                {
                    //oluşturulan admin kullanıcısına "admin" rolüne atıcaz
                    await userManager.AddToRoleAsync(newAdminUser, "Admin");
                }
            }
        }
    }
}
