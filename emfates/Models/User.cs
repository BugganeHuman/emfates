using Microsoft.AspNetCore.Identity;

namespace emfates.Models;

public class User : IdentityUser
{
    public string CreatedAt = DateTime.UtcNow.ToString("dd.MM.yyyy H:m:ss");
}
