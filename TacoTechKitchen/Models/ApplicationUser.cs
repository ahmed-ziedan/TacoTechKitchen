using Microsoft.AspNetCore.Identity;

namespace TacoTechKitchen.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Order>? Orders { get; set; }
    }
}
