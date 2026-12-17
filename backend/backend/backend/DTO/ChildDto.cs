using System.ComponentModel.DataAnnotations;

namespace backend.DTO
{
    public class ChildDto
    {

        [Required]
        public string Name { get; set; } = string.Empty;
        
        public int Age { get; set; }

        [Required]
        public string Country { get; set; } = string.Empty;
    }
}   
