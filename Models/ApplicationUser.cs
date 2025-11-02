using Microsoft.AspNetCore.Identity;

namespace MusicSchool.Models
{
    public class ApplicationUser : IdentityUser 
    {
        public string Fullname { get; set; } = string.Empty;
        public string NumberPhone { get; set; } = string.Empty;
    }
}
