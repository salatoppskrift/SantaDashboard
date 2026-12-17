using System.ComponentModel.DataAnnotations;

namespace backend.DTO
{
    public class HappeningDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime? Date { get; set; }

        [Required]
        [Range(-10, 10)]
        public int? Good { get; set; }

        [Required]
        public string ChildId { get; set; } = string.Empty;
    }
}
