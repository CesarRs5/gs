namespace Gamestore.Models;

public class BannedUser
{
    public required string User { get; set; }

    public required DateTime BanExpiration { get; set; }
}
