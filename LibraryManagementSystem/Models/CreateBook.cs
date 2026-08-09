using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class CreateBook
    {
        [Required(ErrorMessage = "Title is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Title should contain only alphabets")]
        public string Title { get; set; } = "";
        [Required(ErrorMessage = "Author is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Author should contain only alphabets")]
        public string Author { get; set; } = "";
        [Required(ErrorMessage = "Year is required")]
        [Range(1000, 2100, ErrorMessage = "Year must be between 1000 and 2100")]
        public int Year { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
