using Gamestore.Data;
using Gamestore.Interfaces;

namespace Gamestore.Services;

public class UnitOfWork(
    DataContext context,
    IGamesRepository gamesRepository,
    IGameGenresRepository genresRepo,
    IGamePlatformsRepository gamePlatformsRepo,
    IPublishersRepository publishersRepo,
    ICommentsRepository commentRepo) : IUnitOfWork
{
    public IGamesRepository GamesRepo { get; } = gamesRepository;

    public IGameGenresRepository GameGenresRepo { get; } = genresRepo;

    public IGamePlatformsRepository GamePlatformsRepo { get; } = gamePlatformsRepo;

    public IPublishersRepository PublishersRepo { get; } = publishersRepo;

    public ICommentsRepository CommentsRepo { get; } = commentRepo;

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}
