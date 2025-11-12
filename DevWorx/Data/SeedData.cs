using DevWorx.Models;
using Microsoft.AspNetCore.Identity;

namespace DevWorx.Data
{
    public class SeedData
    {
        public static async Task Initialize(ApplicationDbContext dbContext, UserManager<ApplicationUsers> userManager, RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                var roleExist = await roleManager.RoleExistsAsync(role);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>
                    {
                        Id = Guid.NewGuid(),
                        Name = role,
                        NormalizedName = role.ToUpper()
                    });
                }
            }

            await AddUserToRole(userManager, "admin@your-domain.com", "Admin", "Admin@@1234", "+03:00", "Asia/Riyadh");
        }

        private static async Task AddUserToRole(UserManager<ApplicationUsers> userManager, string userEmail, string roleName, string password, string timeZoneOffset,
   string timeZoneName)
        {
            var user = await userManager.FindByEmailAsync(userEmail);
            IdentityResult createResult = IdentityResult.Success;

            if (user == null)
            {
                user = new ApplicationUsers
                {
                    Id = Guid.NewGuid(),
                    UserName = userEmail,
                    Email = userEmail,
                    EmailConfirmed = true,
                    TimeZoneOffset = timeZoneOffset,
                    TimeZoneName = timeZoneName,
                    fullName = "Admin"
                };
                createResult = await userManager.CreateAsync(user, password);

                if (!createResult.Succeeded)
                {
                    foreach (var err in createResult.Errors)
                        Console.WriteLine(err.Description);
                    return; // لا تكمل إذا فشل الإنشاء
                }
            }
            else
            {
                try
                {
                    var token = await userManager.GeneratePasswordResetTokenAsync(user);
                    await userManager.ResetPasswordAsync(user, token, password);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while resetting the password.");
                    Console.WriteLine(ex.Message);
                }
            }

            // ✅ أضف المستخدم إلى الدور فقط إذا نجح الإنشاء أو كان المستخدم موجودًا مسبقًا
            if (createResult.Succeeded && !await userManager.IsInRoleAsync(user, roleName))
            {
                await userManager.AddToRoleAsync(user, roleName);
            }
        }

    }
}
