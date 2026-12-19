using Microsoft.AspNetCore.Identity;

namespace TP1.Models;

public class AppUser : IdentityUser
{
    public string? City { get; set; }
    public string? Country { get; set; }
    
}