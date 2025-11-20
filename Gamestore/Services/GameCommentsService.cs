using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Helpers;
using Gamestore.Models;
using Newtonsoft.Json;

namespace Gamestore.Services;

public class GameCommentsService(
    IMongoUnitOfWork mongoUnitOfWork,
    IUnitOfWork unitOfWork) : IGameCommentsService
{
    public async Task<Guid> AddCommentAsync(string key, AddCommentRequestDto commentRequest)
    {
        var format = string.Empty;
        if (IsBanned(commentRequest.Comment.Name))
        {
            throw new BadRequestException("We are sorry! you cannot post any comment");
        }

        if (commentRequest.ParentId.HasValue)
        {
            format = await GetContentFormatAsync(commentRequest);
        }

        var game = await unitOfWork.GamesRepo.GetGameByKeyAsync(key);
        var product = await mongoUnitOfWork.MongoProductsRepo
            .GetGameByKeyAsync(key);
        if (game == null)
        {
            if (product == null)
            {
                throw new BadRequestException("Sorry, we couldn’t find a game with the provided game key. " +
                    "Please check the key and try again, or contact support if you need help.");
            }

            var supplier = await mongoUnitOfWork.MongoSuppliersRepo
                .GetSupplierById(product.SupplierID);

            var publisher = await unitOfWork.PublishersRepo.GetPublisherByCompanyName(supplier)
                ?? throw new BadRequestException("Publisher not found");
            game = EntitiesMapper.ProductToGame(product);
            game.PublisherId = publisher.Id;
            await unitOfWork.GamesRepo.AddGameAsync(game);
        }

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            Name = commentRequest.Comment.Name,
            Body = format + commentRequest.Comment.Body,
            GameId = game.Id,
            ParentCommentId = commentRequest.ParentId,
        };
        await unitOfWork.CommentsRepo.AddCommentsAsync(comment);
        await unitOfWork.SaveChangesAsync();
        return comment.Id;
    }

    public async Task<List<Comment>> GetCommentsByGameKeyAsync(string key)
    {
        List<Comment> comments = [];
        var game = await unitOfWork.GamesRepo.GetGameByKeyAsync(key);
        if (game != null)
        {
            var allComments = await unitOfWork.CommentsRepo.GetCommentsByGameIdAsync(game.Id);
            comments.AddRange(allComments);
        }

        return comments;
    }

    public async Task<Guid> DeleteCommentAsync(string key, Guid id)
    {
        var deletionMessage = "A comment/quote was deleted";
        var comments = await GetCommentsByGameKeyAsync(key);
        var comment = comments.SingleOrDefault(c => c.Id == id)
            ?? throw new BadRequestException("Comment was not found in this context");
        var textToChange = comment.Body;
        var quotedComments = comments.Where(x => x.Body.Contains(textToChange)).ToList();
        for (int i = 0; i < quotedComments.Count; i++)
        {
            quotedComments[i].Body = quotedComments[i].Body.Replace(textToChange, deletionMessage);
        }

        await unitOfWork.SaveChangesAsync();
        return comment.Id;
    }

    public BannedUser BanUser(BanRequestDto banRequest)
    {
        List<BannedUser> users = [];
        BannedUser banUser = banRequest.Duration switch
        {
            "1 hour" => new BannedUser
            {
                BanExpiration = DateTime.Now.AddHours(1),
                User = banRequest.User,
            },
            "1 day" => new BannedUser
            {
                BanExpiration = DateTime.Now.AddDays(1),
                User = banRequest.User,
            },
            "1 week" => new BannedUser
            {
                BanExpiration = DateTime.Now.AddDays(7),
                User = banRequest.User,
            },
            "1 month" => new BannedUser
            {
                BanExpiration = DateTime.Now.AddMonths(1),
                User = banRequest.User,
            },
            "permanent" => new BannedUser
            {
                BanExpiration = DateTime.Now.AddYears(100),
                User = banRequest.User,
            },
            _ => throw new BadRequestException("option not available"),
        };
        if (File.Exists("BannedUser/users.json"))
        {
            users = DeserializeBannedUser();
            var exists = users.FirstOrDefault(x => x.User == banRequest.User);
            if (exists == null)
            {
                users.Add(banUser);
            }
            else
            {
                exists.BanExpiration = banUser.BanExpiration;
            }
        }
        else
        {
            users.Add(banUser);
        }

        SerializeBannedUser(users);

        return banUser;
    }

    private async Task<string> GetContentFormatAsync(AddCommentRequestDto request)
    {
        if (request.ParentId == null)
        {
            throw new BadRequestException("There should be a parent id");
        }

        var parentComment = await unitOfWork.CommentsRepo
            .GetCommentByIdAsync(request.ParentId.Value);
        var format = request.Action.ToLowerInvariant() switch
        {
            "quote" => $"[{parentComment.Name}], ",
            "reply" => $"[{parentComment.Body}], ",
            _ => throw new BadRequestException("Invalid Action"),
        };
        return format;
    }

    private static void SerializeBannedUser(List<BannedUser> banUser)
    {
        var users = JsonConvert.SerializeObject(banUser, Formatting.Indented);

        File.WriteAllText("BannedUser/users.json", users);
    }

    private static List<BannedUser> DeserializeBannedUser()
    {
        string jsonString = File.ReadAllText("BannedUser/users.json");
        var users = JsonConvert.DeserializeObject<List<BannedUser>>(jsonString);
        return users;
    }

    private static bool IsBanned(string name)
    {
        var users = DeserializeBannedUser();
        var exists = users.Any(u => u.User == name);
        return exists;
    }
}
