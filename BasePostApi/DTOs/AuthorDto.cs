using System.ComponentModel.DataAnnotations;

namespace BasePostApi.DTOs
{
    public class AuthorDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public DateTime CreatedAt { get; set; }

        // Do not include Posts collection to avoid circular reference
        // Do not include Comments collection to avoid circular reference
    }
}