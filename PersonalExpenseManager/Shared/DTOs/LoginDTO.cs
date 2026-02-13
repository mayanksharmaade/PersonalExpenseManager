using System.ComponentModel.DataAnnotations;

namespace PersonalExpenseManager.Shared.DTOs
{
    public class LoginDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public bool IsSuccess { get; set; }
    }
}
