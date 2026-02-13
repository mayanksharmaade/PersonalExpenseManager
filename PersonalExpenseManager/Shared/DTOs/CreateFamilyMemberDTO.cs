using System.ComponentModel.DataAnnotations;

namespace PersonalExpenseManager.Shared.DTOs
{
    public class CreateFamilyMemberDTO
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Relationship { get; set; }

        [Required]
        public string EmploymentType { get; set; }
    }
}
