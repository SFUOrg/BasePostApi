using BasePostApi.DTOs;
using BasePostApi.Models;

namespace BasePostApi.Services.Interfaces
{
    public interface ICommentService
    {
        Task<IEnumerable<CommentDto>> GetAllCommentsAsync();
        Task<CommentDto> GetCommentByIdAsync(int id);
        Task<IEnumerable<CommentDto>> GetCommentsByPostIdAsync(int postId);
        Task<IEnumerable<CommentDto>> GetCommentsByParentCommentIdAsync(int parentCommentId);
        Task<Comment> CreateCommentAsync(Comment comment);
        Task UpdateCommentAsync(Comment comment);
        Task DeleteCommentAsync(int id);
    }
}