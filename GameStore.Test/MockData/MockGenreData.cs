using Gamestore.Models;

namespace GameStore.Test.MockData;

public static class MockGenreData
{
    public static List<Genre> GetMockGenres()
    {
        return
        [
            new Genre
            {
                Id = Guid.Parse("123e4567-e89b-12d3-a456-426614174001"), // Genera un GUID único
                Name = "Action",
                ParentGenreId = null // Este género no tiene un padre
            },
            new Genre
            {
                Id = Guid.Parse("123e4567-e89b-12d3-a456-426614174002"),
                Name = "Adventure",
                ParentGenreId = null // Este género tampoco tiene un padre
            },
            new Genre
            {
                Id = Guid.Parse("123e4567-e89b-12d3-a456-426614174003"),
                Name = "Shooter",
                ParentGenreId = Guid.Parse("123e4567-e89b-12d3-a456-426614174002") // Simula que este género tiene un padre
            },
            new Genre
            {
                Id = Guid.NewGuid(),
                Name = "Role-playing",
                ParentGenreId = Guid.Parse("123e4567-e89b-12d3-a456-426614174002")
            },
            new Genre
            {
                Id = Guid.NewGuid(),
                Name = "Simulation",
                ParentGenreId = Guid.Parse("123e4567-e89b-12d3-a456-426614174001") 
            },
            new Genre
            {
                Id = Guid.NewGuid(),
                Name = "Strategy",
                ParentGenreId = null ,
            }
        ];
    }
}