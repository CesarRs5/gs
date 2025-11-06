using Gamestore.Models;


namespace GameStore.Test.MockData;

public static class MockGameGenreData
{
    public static List<GameGenre> GetMockGameGenres()
    {
        return
        [
            new GameGenre
            {
                GameId = Guid.NewGuid(),
                GenreId = Guid.Parse("50e736e4-d0dd-41be-a57d-ff17e09e8c02")
            },
            new GameGenre
            {
                GameId = Guid.NewGuid(),
                GenreId = Guid.Parse("50e736e4-d0dd-41be-a57d-ff17e09e8c02")
            },
            new GameGenre
            {
                GameId = Guid.NewGuid(),
                GenreId = Guid.Parse("e4d2f7ad-bf2b-4f0f-a91d-07677b34201b")
            },
            new GameGenre
            {
                GameId = Guid.NewGuid(),
                GenreId = Guid.Parse("50e736e4-d0dd-41be-a57d-ff17e09e8c02")
            },
            new GameGenre
            {
                GameId = Guid.NewGuid(),
                GenreId = Guid.Parse("e4d2f7ad-bf2b-4f0f-a91d-07677b34201b")
            }
        ];
    }
}

