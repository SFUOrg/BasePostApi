using System.ComponentModel.DataAnnotations;

namespace BasePostApi.Models
{
    public class Comment
    {
        public int Id { get; set; }
        
        [Required]
        public string Content { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        
        public int? PostId { get; set; }
        public Post Post { get; set; }
        
        public int? ParentCommentId { get; set; }
        public Comment ParentComment { get; set; }
        
        public List<Comment> Replies { get; set; } = new List<Comment>();
    }
}