using Microsoft.AspNetCore.Identity;

namespace HospitalSystem.Infrastructure.Models
{
    public class HospitalUser : IdentityUser
    {
     
        public string FullName { get; set; }
    }
}