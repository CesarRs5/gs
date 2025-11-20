using Gamestore.Dtos;


namespace GameStore.Test.MockData;

public static class MockGameData
{
    public static List<GameResponseDto> GetMockGames()
    {
        return
        [
            new GameResponseDto
            {
                Id = Guid.Parse("d0b38ade-8b2b-4b4e-b948-3d5d4c5e0131"),
                Name = "Game 1",
                Key = "G1-KEY",
                Description = "First game description",
                Price = 10,
                UnitInStock = 1,
                Discount = 1,
            },
            new GameResponseDto
            {
                Id = Guid.NewGuid(),
                Name = "Game 2",
                Key = "G2-KEY",
                Description = "Second game description",
                Price = 10,
                UnitInStock = 1,
                Discount = 1,
            },
            new GameResponseDto
            {
                Id = Guid.NewGuid(),
                Name = "Game 3",
                Key = "G3-KEY",
                Description = "Third game description",
                Price = 10,
                UnitInStock = 1,
                Discount = 1,
            },
            new GameResponseDto
            {
                Id = Guid.NewGuid(),
                Name = "Game 4",
                Key = "G4-KEY",
                Description = null, // Simula un registro sin descripción                
                Price = 10,
                UnitInStock = 1,
                Discount = 1,
            }
        ];
    }
}