using System.ComponentModel.DataAnnotations;

namespace MovieApiAssignment4.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        [Required]
        public string Genre { get; set; } = string.Empty;

        public string ImgUrl { get; set; } = string.Empty;
    }
}