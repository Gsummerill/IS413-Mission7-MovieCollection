using System.ComponentModel.DataAnnotations;

namespace Mission06_Summerill.Models;

public class Movie
{
    [Key]
    public int MovieId { get; set; }

    public int? CategoryId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(1888, 3000, ErrorMessage = "Year must be 1888 or later.")]
    public int Year { get; set; }

    public string? Director { get; set; }

    public string? Rating { get; set; }

    [Required]
    public bool Edited { get; set; }

    // IMPORTANT: must match DB column name exactly
    public string? LentTo { get; set; }

    [Required]
    public bool CopiedToPlex { get; set; }

    public string? Notes { get; set; }
}