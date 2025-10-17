using Microsoft.AspNetCore.Identity;

namespace FishingApiUniProject.Model
{
    public class AppUser : IdentityUser
    {
        public string Fullname { get; set; }
    }
}
