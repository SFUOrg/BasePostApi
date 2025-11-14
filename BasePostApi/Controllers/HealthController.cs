using Microsoft.AspNetCore.Mvc;
using BasePostApi.Services.Interfaces;

namespace BasePostApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly IPostService _postService;
        private readonly IAuthorService _authorService;
        private readonly ICommentService _commentService;

        public HealthController(IPostService postService, IAuthorService authorService, ICommentService commentService)
        {
            _postService = postService;
            _authorService = authorService;
            _commentService = commentService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { 
                Status = "Healthy", 
                Message = "Blog API is running",
                Timestamp = DateTime.UtcNow 
            });
        }
    }
}