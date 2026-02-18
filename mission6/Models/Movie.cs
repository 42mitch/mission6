using System.ComponentModel.DataAnnotations;

namespace mission6.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        // Required fields
        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(1888, 3000, ErrorMessage = "Please enter a valid year.")]
        public int Year { get; set; }

        [Required]
        public string Director { get; set; } = string.Empty;

        // Required rating, but dropdown values restricted in the view
        [Required]
        public string Rating { get; set; } = string.Empty;

        // Optional fields per assignment
        public bool? Edited { get; set; }

        public string? LentTo { get; set; }

        [StringLength(25, ErrorMessage = "Notes must be 25 characters or less.")]
        public string? Notes { get; set; }
    }
}