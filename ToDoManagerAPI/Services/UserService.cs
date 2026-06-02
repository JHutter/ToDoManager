using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics.Eventing.Reader;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ToDoManagerAPI.Models;
using ToDoManagerAPI.ViewModels;

namespace ToDoManagerAPI.Services
{
    public class UserService(
        APIUserManager userManager)
    {
        public async Task<Guid> CreateUser(UserViewModel newUserInfo)
        {
            var newUser = new APIUser { UserName = newUserInfo?.UserName, Email = newUserInfo?.UserName };

            var result = await userManager.CreateAsync(newUser, newUserInfo!.Password);

            if (result.Succeeded)
            {
                return newUser.Id;
            }
            else
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Unable to create new user: {errors}");
            }
        }

        public IEnumerable<APIUser> GetUsers()
        {
            return userManager.Users.ToList();
        }
    }
}
