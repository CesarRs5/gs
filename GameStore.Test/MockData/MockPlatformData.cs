using Gamestore.Dtos;


namespace GameStore.Test.MockData;

public static class MockPlatformData
{
    public static List<PlatformDto> GetMockPlatforms()
    {
        return
        [
            new PlatformDto
            {
                Id = Guid.Parse("123e4567-e89b-12d3-a456-426614174025"),
                Type = "PC"
            },
            new PlatformDto
            {
                Id = Guid.NewGuid(),
                Type = "PlayStation 5"
            },
            new PlatformDto
            {
                Id = Guid.NewGuid(),
                Type = "Xbox Series X"
            },
            new PlatformDto
            {
                Id = Guid.NewGuid(),
                Type = "Nintendo Switch" //
            },
            new PlatformDto
            {
                Id = Guid.NewGuid(),
                Type = "Mobile"
            }
        ];
    }
}