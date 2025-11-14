using System.ComponentModel.DataAnnotations;

namespace BasePostApi.Models
{
    public class Post
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; }
        
        [Required]
        public string Content { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public int AuthorId { get; set; }
        
        public Author Author { get; set; }
        
        public List<Comment> Comments { get; set; } = new List<Comment>();
    }
}