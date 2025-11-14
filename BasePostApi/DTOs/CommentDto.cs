using System.ComponentModel.DataAnnotations;

namespace BasePostApi.DTOs
{
    public class CommentDto
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; }

        public int AuthorId { get; set; }

        // Include essential author information, not the full Author object
        public string AuthorName { get; set; }

        public int? PostId { get; set; }

        public int? ParentCommentId { get; set; }

        // Include replies if needed
        public List<CommentDto> Replies { get; set; } = new List<CommentDto>();
    }
}