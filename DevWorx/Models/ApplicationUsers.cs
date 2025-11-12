using Microsoft.AspNetCore.Identity;

namespace DevWorx.Models
{
    public class ApplicationUsers : IdentityUser<Guid>
    {
        public string fullName { get; set; }
        public string TimeZoneOffset { get; set; } = "+03:00";     // fallback
        public string TimeZoneName { get; set; } = "UTC";          // fallback
    }
}
