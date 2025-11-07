using Gamestore.Dtos;

namespace GameStore.Test.MockData;
public static class MockPagedGamesResponse
{
    public static PagedGameResponseDto GetPagedGames()
    {
        return new PagedGameResponseDto
        {
            Games =
        [
            new GameResponseDto
            {
                Id = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-1234567890ab"),
                Description = "An epic Norse adventure with stunning visuals and immersive gameplay.",
                Key = "thor-ragnarok",
                Name = "Thor: Ragnarok",
                Price = 59.99,
                Discount = 10,
                UnitInStock = 25
            },
            new GameResponseDto
            {
                Id = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-2345678901bc"),
                Description = "A fast-paced racing game with realistic physics and a variety of cars.",
                Key = "speed-racer",
                Name = "Speed Racer",
                Price = 39.99,
                Discount = 0,
                UnitInStock = 100
            }
        ],
            TotalPages = 5,
            CurrentPage = 1
        };
    }
}
