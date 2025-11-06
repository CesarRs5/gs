using Gamestore.Dtos;


namespace GameStore.Test.MockData;

public static class MockNewGenreDto
{
    public static List<NewGenreDto> GetMockGenres()
    {
        return
        [
            new ()
            {
                Id = Guid.NewGuid(), // Genera un GUID único
                Name = "Action",
                ParentGenreId = null // Este género no tiene un padre
            },
            new NewGenreDto
            {
                Id = Guid.NewGuid(),
                Name = "Adventure",
                ParentGenreId = null // Este género tampoco tiene un padre
            },
            new NewGenreDto
            {
                Id = Guid.NewGuid(),
                Name = "Shooter",
                ParentGenreId = Guid.NewGuid() // Simula que este género tiene un padre
            },
            new NewGenreDto
            {
                Id = Guid.NewGuid(),
                Name = "Role-playing",
                ParentGenreId = Guid.NewGuid() // Simula que este género tiene un padre
            },
            new NewGenreDto
            {
                Id = Guid.NewGuid(),
                Name = "Simulation",
                ParentGenreId = Guid.NewGuid() // Simula que este género tiene un padre
            },
            new NewGenreDto
            {
                Id = Guid.NewGuid(),
                Name = "Strategy",
                ParentGenreId = null // Este género no tiene un padre
            }
        ];
    }
}