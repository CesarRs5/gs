using Gamestore.Data;
using Gamestore.Exceptions;
using Gamestore.Interfaces;
using Gamestore.Models;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Repositories;

public class CommentsRepository(DataContext context) : ICommentsRepository
{
    public async Task AddCommentsAsync(Comment comments)
    {
        await context.Comments.AddAsync(comments);
    }

    public async Task<List<Comment>> GetCommentsByGameIdAsync(Guid gameId)
    {
        var comments = await context.Comments.Where(c => c.GameId == gameId)
            .ToListAsync();
        return comments;
    }

    public Guid DeleteCommentAsync(Comment comment)
    {
        context.Comments.Remove(comment);
        return comment.Id;
    }

    public async Task<Comment> GetCommentByIdAsync(Guid parentId)
    {
        var comment = await context.Comments.
            SingleOrDefaultAsync(c => c.Id == parentId)
            ?? throw new BadRequestException("Parent comment not found");
        return comment;
    }
}
