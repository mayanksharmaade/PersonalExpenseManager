using System.ComponentModel.DataAnnotations;

namespace PersonalExpenseManager.Shared.DTOs
{
    public class CreateCategoryDTO
    {
        [Required]
        public string CategoryName { get; set; }

        public string Description { get; set; }
    }
}
