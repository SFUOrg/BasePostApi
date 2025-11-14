using System.ComponentModel.DataAnnotations;

namespace BasePostApi.Models
{
    public class Author
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public List<Post> Posts { get; set; } = new List<Post>();
        
        public List<Comment> Comments { get; set; } = new List<Comment>();
    }
}