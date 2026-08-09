using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class CreateMember
    {

        [Required(ErrorMessage = "Name is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Title should contain only alphabets")]
        public string Name { get; set; } = "";
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; } = "";
    }
}
