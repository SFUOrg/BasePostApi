using Microsoft.AspNetCore.Mvc;
using BasePostApi.DTOs;
using BasePostApi.Models;
using BasePostApi.Services.Interfaces;

namespace BasePostApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlogController : ControllerBase
    {
        private readonly IPostService _postService;
        private readonly IAuthorService _authorService;
        private readonly ICommentService _commentService;

        public BlogController(IPostService postService, IAuthorService authorService, ICommentService commentService)
        {
            _postService = postService;
            _authorService = authorService;
            _commentService = commentService;
        }

        [HttpGet("posts")]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetPosts()
        {
            var posts = await _postService.GetAllPostsAsync();
            return Ok(posts);
        }

        [HttpGet("posts/{id}")]
        public async Task<ActionResult<PostDetailDto>> GetPost(int id)
        {
            var post = await _postService.GetPostByIdAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            return Ok(post);
        }

        [HttpPost("posts")]
        public async Task<ActionResult<Post>> CreatePost(Post post)
        {
            if (post.AuthorId <= 0)
            {
                return BadRequest("AuthorId is required");
            }

            post.CreatedAt = DateTime.UtcNow;
            var createdPost = await _postService.CreatePostAsync(post);

            return CreatedAtAction(nameof(GetPost), new { id = createdPost.Id }, createdPost);
        }

        [HttpPut("posts/{id}")]
        public async Task<IActionResult> UpdatePost(int id, Post post)
        {
            if (id != post.Id)
            {
                return BadRequest();
            }

            if (post.AuthorId <= 0)
            {
                return BadRequest("AuthorId is required");
            }

            await _postService.UpdatePostAsync(post);
            return NoContent();
        }

        [HttpDelete("posts/{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            var post = await _postService.GetPostByIdAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            await _postService.DeletePostAsync(id);
            return NoContent();
        }

        [HttpGet("authors")]
        public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAuthors()
        {
            var authors = await _authorService.GetAllAuthorsAsync();
            return Ok(authors);
        }

        [HttpGet("authors/{id}")]
        public async Task<ActionResult<AuthorDto>> GetAuthor(int id)
        {
            var author = await _authorService.GetAuthorByIdAsync(id);
            if (author == null)
            {
                return NotFound();
            }

            return Ok(author);
        }

        [HttpPost("authors")]
        public async Task<ActionResult<Author>> CreateAuthor(Author author)
        {
            author.CreatedAt = DateTime.UtcNow;
            var createdAuthor = await _authorService.CreateAuthorAsync(author);

            return CreatedAtAction(nameof(GetAuthor), new { id = createdAuthor.Id }, createdAuthor);
        }

        [HttpPut("authors/{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, Author author)
        {
            if (id != author.Id)
            {
                return BadRequest();
            }

            await _authorService.UpdateAuthorAsync(author);
            return NoContent();
        }

        [HttpDelete("authors/{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _authorService.GetAuthorByIdAsync(id);
            if (author == null)
            {
                return NotFound();
            }

            await _authorService.DeleteAuthorAsync(id);
            return NoContent();
        }

        [HttpPost("comments")]
        public async Task<ActionResult<Comment>> CreateComment(Comment comment)
        {
            if (comment.AuthorId <= 0)
            {
                return BadRequest("AuthorId is required");
            }

            comment.CreatedAt = DateTime.UtcNow;
            var createdComment = await _commentService.CreateCommentAsync(comment);

            return CreatedAtAction(nameof(GetComment), new { id = createdComment.Id }, createdComment);
        }

        [HttpGet("comments/{id}")]
        public async Task<ActionResult<CommentDto>> GetComment(int id)
        {
            var comment = await _commentService.GetCommentByIdAsync(id);
            if (comment == null)
            {
                return NotFound();
            }

            return Ok(comment);
        }

        [HttpGet("comments/post/{postId}")]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetCommentsByPost(int postId)
        {
            var comments = await _commentService.GetCommentsByPostIdAsync(postId);
            return Ok(comments);
        }

        [HttpGet("comments/replies/{parentCommentId}")]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetReplies(int parentCommentId)
        {
            var replies = await _commentService.GetCommentsByParentCommentIdAsync(parentCommentId);
            return Ok(replies);
        }
    }
}