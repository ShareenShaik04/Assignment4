using System.ComponentModel.DataAnnotations;

namespace MovieApiAssignment4.Dtos
{
    public class MovieCreateDto
    {
        [Required(ErrorMessage = "Title is required")]
        [RegularExpression(@"^[A-Z].*", ErrorMessage = "Title must start with a capital letter")]
        public string Title { get; set; } = string.Empty;

        [Range(1900, 2025, ErrorMessage = "ReleaseYear must be between 1900 and 2025")]
        public int ReleaseYear { get; set; }

        [Required(ErrorMessage = "Genre is required")]
        [RegularExpression(@"^(Action|Comedy|Drama|Horror|SciFi)$",
            ErrorMessage = "Genre must be one of: Action, Comedy, Drama, Horror, SciFi")]
        public string Genre { get; set; } = string.Empty;

        [Display(Name = "Image URL")]
        public string ImgUrl { get; set; } = string.Empty;
    }
}