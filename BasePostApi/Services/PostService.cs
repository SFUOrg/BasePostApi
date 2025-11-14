using BasePostApi.DTOs;
using BasePostApi.Models;
using BasePostApi.Repositories.Interfaces;
using BasePostApi.Services.Interfaces;

namespace BasePostApi.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly ICommentRepository _commentRepository;

        public PostService(IPostRepository postRepository, IAuthorRepository authorRepository, ICommentRepository commentRepository)
        {
            _postRepository = postRepository;
            _authorRepository = authorRepository;
            _commentRepository = commentRepository;
        }

        public async Task<IEnumerable<PostDto>> GetAllPostsAsync()
        {
            var posts = await _postRepository.GetAllPostsAsync();
            var postDtos = new List<PostDto>();

            foreach (var post in posts)
            {
                var author = await _authorRepository.GetAuthorByIdAsync(post.AuthorId);
                postDtos.Add(new PostDto
                {
                    Id = post.Id,
                    Title = post.Title,
                    Content = post.Content,
                    CreatedAt = post.CreatedAt,
                    AuthorId = post.AuthorId,
                    AuthorName = author?.Name,
                    AuthorEmail = author?.Email
                });
            }

            return postDtos;
        }

        public async Task<PostDetailDto> GetPostByIdAsync(int id)
        {
            var post = await _postRepository.GetPostByIdAsync(id);
            if (post == null) return null;

            var author = await _authorRepository.GetAuthorByIdAsync(post.AuthorId);
            var comments = await _commentRepository.GetCommentsByPostIdAsync(id);

            var commentDtos = new List<CommentDto>();
            foreach (var comment in comments.Where(c => c.ParentCommentId == null)) // Top-level comments
            {
                var commentDto = await ConvertCommentToDto(comment);
                commentDtos.Add(commentDto);
            }

            return new PostDetailDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                CreatedAt = post.CreatedAt,
                AuthorId = post.AuthorId,
                AuthorName = author?.Name,
                AuthorEmail = author?.Email,
                Comments = commentDtos
            };
        }

        private async Task<CommentDto> ConvertCommentToDto(Comment comment)
        {
            var author = await _authorRepository.GetAuthorByIdAsync(comment.AuthorId);
            var dto = new CommentDto
            {
                Id = comment.Id,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                AuthorId = comment.AuthorId,
                AuthorName = author?.Name,
                PostId = comment.PostId,
                ParentCommentId = comment.ParentCommentId
            };

            // Get replies for this comment
            var replies = await _commentRepository.GetCommentsByParentCommentIdAsync(comment.Id);
            var replyDtos = new List<CommentDto>();
            foreach (var reply in replies)
            {
                replyDtos.Add(await ConvertCommentToDto(reply));
            }
            dto.Replies = replyDtos;

            return dto;
        }

        public async Task<Post> CreatePostAsync(Post post)
        {
            return await _postRepository.CreatePostAsync(post);
        }

        public async Task UpdatePostAsync(Post post)
        {
            await _postRepository.UpdatePostAsync(post);
        }

        public async Task DeletePostAsync(int id)
        {
            await _postRepository.DeletePostAsync(id);
        }
    }
}