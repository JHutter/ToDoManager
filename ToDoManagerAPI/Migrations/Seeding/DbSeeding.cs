using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ToDoManagerAPI.Models;
using ToDoManagerAPI.Services;

namespace ToDoManagerAPI.Migrations.Seeding
{
    public static class DbSeeding
    {
        public async static Task SeedUsers(APIUserManager userManager)
        {
            var seededUsers = new List<APIUser>
            {
                new APIUser
                {
                    UserName = "tester1@somedomain.com",
                    Email = "tester1@somedomain.com"
                },
                new APIUser
                {
                    UserName = "tester2@somedomain.com",
                    Email = "tester2@somedomain.com"
                }
            };

            foreach (var user in seededUsers)
            {
                var result = await userManager.CreateAsync(user, "Password123!");
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Seeding failed: {errors}");
                }
            }
        }
    }
}
