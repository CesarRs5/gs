using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Services;

public interface IGameCommentsService
{
    Task<Guid> AddCommentAsync(string key, AddCommentRequestDto commentRequest);

    Task<List<Comment>> GetCommentsByGameKeyAsync(string key);

    Task<Guid> DeleteCommentAsync(string key, Guid id);

    BannedUser BanUser(BanRequestDto banRequest);
}
