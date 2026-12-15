using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class ToyDto
{
    [Required]
    [MaxLength(30)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 3)]
    public int Priority { get; set; }

    public int Amount { get; set; } = 1;

    [MaxLength(100)]
    public string? Description { get; set; }

    [Required]
    public string ChildId { get; set; } = string.Empty;
}