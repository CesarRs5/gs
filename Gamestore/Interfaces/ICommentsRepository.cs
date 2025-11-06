using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface ICommentsRepository
{
    Task AddCommentsAsync(Comment comments);

    Task<List<Comment>> GetCommentsByGameIdAsync(Guid gameId);

    Guid DeleteCommentAsync(Comment comment);

    Task<Comment> GetCommentByIdAsync(Guid parentId);
}
