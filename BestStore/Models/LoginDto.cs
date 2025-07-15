using System.ComponentModel.DataAnnotations;

namespace BestStore.Models
{
    public class LoginDto
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string password { get; set; }
        public bool RememberMe { get; set; }
    }
}
