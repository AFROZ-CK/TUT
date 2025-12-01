using Microsoft.AspNetCore.Identity;

namespace MyTutApp.Data
{
    public class ApplicationUser : IdentityUser
    {
        // Custom properties for the user
        public string? FullName { get; set; }
        public string? ClassName { get; set; } // e.g., "10th", "12th"
        public string? Board { get; set; }      // "CBSE" or "SSC"
    }
}