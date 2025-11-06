using Gamestore.Models;


namespace GameStore.Test.MockData;

public static class MockGamePlatformData
{
    public static List<GamePlatform> GetMockGamePlatforms()
    {
        return
        [
            new GamePlatform
            {
                GameId = Guid.NewGuid(),
                PlatformId = Guid.Parse("a8ab2ccb-394b-4a1d-962b-d478a6e9f741")
            },
            new GamePlatform
            {
                GameId = Guid.NewGuid(),
                PlatformId = Guid.Parse("d467a4cc-d663-4f1e-b879-59754f2cd17f")
            },
            new GamePlatform
            {
                GameId = Guid.NewGuid(),
                PlatformId = Guid.Parse("a8ab2ccb-394b-4a1d-962b-d478a6e9f741")
            },
            new GamePlatform
            {
                GameId = Guid.NewGuid(),
                PlatformId = Guid.Parse("a8ab2ccb-394b-4a1d-962b-d478a6e9f741")
            },
            new GamePlatform
            {
                GameId = Guid.NewGuid(),
                PlatformId = Guid.Parse("d467a4cc-d663-4f1e-b879-59754f2cd17f")
            }
        ];
    }
}