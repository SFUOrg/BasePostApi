using BasePostApi.DTOs;
using BasePostApi.Models;
using BasePostApi.Repositories.Interfaces;
using BasePostApi.Services.Interfaces;

namespace BasePostApi.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IPostRepository _postRepository;
        private readonly IAuthorRepository _authorRepository;

        public CommentService(
            ICommentRepository commentRepository,
            IPostRepository postRepository,
            IAuthorRepository authorRepository)
        {
            _commentRepository = commentRepository;
            _postRepository = postRepository;
            _authorRepository = authorRepository;
        }

        public async Task<IEnumerable<CommentDto>> GetAllCommentsAsync()
        {
            var comments = await _commentRepository.GetAllCommentsAsync();
            var commentDtos = new List<CommentDto>();

            foreach (var comment in comments)
            {
                var commentDto = await ConvertCommentToDto(comment);
                commentDtos.Add(commentDto);
            }

            return commentDtos;
        }

        public async Task<CommentDto> GetCommentByIdAsync(int id)
        {
            var comment = await _commentRepository.GetCommentByIdAsync(id);
            if (comment == null) return null;

            return await ConvertCommentToDto(comment);
        }

        public async Task<IEnumerable<CommentDto>> GetCommentsByPostIdAsync(int postId)
        {
            var comments = await _commentRepository.GetCommentsByPostIdAsync(postId);
            var commentDtos = new List<CommentDto>();

            foreach (var comment in comments.Where(c => c.ParentCommentId == null)) // Top-level comments only
            {
                var commentDto = await ConvertCommentToDto(comment);
                commentDtos.Add(commentDto);
            }

            return commentDtos;
        }

        public async Task<IEnumerable<CommentDto>> GetCommentsByParentCommentIdAsync(int parentCommentId)
        {
            var comments = await _commentRepository.GetCommentsByParentCommentIdAsync(parentCommentId);
            var commentDtos = new List<CommentDto>();

            foreach (var comment in comments)
            {
                var commentDto = await ConvertCommentToDto(comment);
                commentDtos.Add(commentDto);
            }

            return commentDtos;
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

        public async Task<Comment> CreateCommentAsync(Comment comment)
        {
            var author = await _authorRepository.GetAuthorByIdAsync(comment.AuthorId);
            if (author == null)
            {
                throw new ArgumentException("Author not found");
            }

            if (comment.PostId.HasValue)
            {
                var post = await _postRepository.GetPostByIdAsync(comment.PostId.Value);
                if (post == null)
                {
                    throw new ArgumentException("Post not found");
                }
            }
            else if (comment.ParentCommentId.HasValue)
            {
                var parentComment = await _commentRepository.GetCommentByIdAsync(comment.ParentCommentId.Value);
                if (parentComment == null)
                {
                    throw new ArgumentException("Parent comment not found");
                }
            }
            else
            {
                throw new ArgumentException("Comment must be on a post or another comment");
            }

            return await _commentRepository.CreateCommentAsync(comment);
        }

        public async Task UpdateCommentAsync(Comment comment)
        {
            await _commentRepository.UpdateCommentAsync(comment);
        }

        public async Task DeleteCommentAsync(int id)
        {
            await _commentRepository.DeleteCommentAsync(id);
        }
    }
}