using System.ComponentModel.DataAnnotations;

namespace BasePostApi.DTOs
{
    public class PostDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; }

        public int AuthorId { get; set; }

        // Include only essential author information, not the full Author object
        public string AuthorName { get; set; }
        public string AuthorEmail { get; set; }

        // Do not include Comments collection to avoid circular reference in this DTO
    }
    
    public class PostDetailDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; }

        public int AuthorId { get; set; }

        // Include essential author information
        public string AuthorName { get; set; }
        public string AuthorEmail { get; set; }

        // Include comments for detailed view
        public List<CommentDto> Comments { get; set; } = new List<CommentDto>();
    }
}