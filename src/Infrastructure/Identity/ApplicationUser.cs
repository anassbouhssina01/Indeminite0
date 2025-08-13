using Microsoft.AspNetCore.Identity;

namespace IndemnitySystem.Infrastructure.Identity;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    // We can add custom properties here in the future
    // For example:
    // public string FirstName { get; set; }
    // public string LastName { get; set; }
}
