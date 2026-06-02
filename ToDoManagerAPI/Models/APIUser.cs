using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToDoManagerAPI.Models
{
    public class APIUser : IdentityUser<Guid>
    {
    }
}
