using Microsoft.AspNetCore.Identity;

namespace InvoicePro.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public Guid? LinkedCustomerId { get; set; }
}
