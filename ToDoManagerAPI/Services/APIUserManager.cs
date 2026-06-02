using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using ToDoManagerAPI.Models;

namespace ToDoManagerAPI.Services
{
    public class APIUserManager : UserManager<APIUser>
    {
        public APIUserManager(
            IUserStore<APIUser> store,
            IOptions<IdentityOptions> optionsAccessor,
            IPasswordHasher<APIUser> passwordHasher,
            IEnumerable<IUserValidator<APIUser>> userValidators,
            IEnumerable<IPasswordValidator<APIUser>> passwordValidators,
            ILookupNormalizer keyNormalizer,
            IdentityErrorDescriber errors,
            IServiceProvider services,
            ILogger<UserManager<APIUser>> logger) : base(store,
                                                        optionsAccessor,
                                                        passwordHasher,
                                                        userValidators,
                                                        passwordValidators,
                                                        keyNormalizer,
                                                        errors,
                                                        services,
                                                        logger)
        { }
    }
}
