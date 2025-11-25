using Gamestore.Interfaces;

namespace Gamestore.Services;

public interface IUnitOfWork
{
    IGamesRepository GamesRepo { get; }

    IGameGenresRepository GameGenresRepo { get; }

    IGamePlatformsRepository GamePlatformsRepo { get; }

    IPublishersRepository PublishersRepo { get; }

    ICommentsRepository CommentsRepo { get; }

    Task SaveChangesAsync();
}
