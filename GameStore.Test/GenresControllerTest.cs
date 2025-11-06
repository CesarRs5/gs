using Gamestore.Controllers;
using Gamestore.Dtos;
using Gamestore.Interfaces;
using Gamestore.Models;
using Gamestore.Services;
using GameStore.Test.MockData;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace GameStore.Test;

public class GenresControllerTest
{
    [Fact]
    public async Task ShouldReturnAListOfGameResponseDtoByTheirGenre()
    {
        var mockGameGenresRepo = new Mock<IGameGenresRepository>();
        var mockGenresRepo = new Mock<IGenresRepository>();
        var mockGenresService = new Mock<IGenreService>();
        var genreId = Guid.NewGuid();
        mockGameGenresRepo.Setup(g => g.GetGamesByGenreId(genreId))
            .ReturnsAsync(MockGameData.GetMockGames());
        var genresController = new GenresController(
            mockGenresService.Object,
            mockGameGenresRepo.Object,
            mockGenresRepo.Object);

        var result = await genresController.GetGamesByGenres(genreId);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Equal(4, result.Count);
    }

    [Fact]
    public async Task ShouldReturnAGenreObjectAndAddItToDb()
    {
        var request = new GenreRequestDto
        {
            Genre = new GenreDto
            {
                Name = "newGenre",
                ParentGenreId = Guid.Parse("123e4567-e89b-12d3-a456-426614174001"),
            }
        };

        var mockGenresService = new Mock<IGenreService>();
        var mockGameGenresRepo = new Mock<IGameGenresRepository>();
        var mockGenresRepo = new Mock<IGenresRepository>();
        mockGenresRepo.Setup(g => g.AddGenreAsync(request))
            .ReturnsAsync(MockGenreData.GetMockGenres()[0]);
        var genresController = new GenresController(mockGenresService.Object,
            mockGameGenresRepo.Object,
            mockGenresRepo.Object);

        var result = await genresController.AddGenreAsync(request);

        Assert.NotNull(result);
        Assert.IsType<NoContentResult>(result.Result);
    }

    [Fact]
    public async Task ShhuldReturnAllGenresRegistered()
    {
        var genres = MockGenreData.GetMockGenres()
            .Select(genre => new AllGenresResponseDto
            {
                Name = "genreName",
                Id = Guid.NewGuid(),
            }).ToList();
        var mockGenresService = new Mock<IGenreService>();
        var mockGameGenresRepo = new Mock<IGameGenresRepository>();
        var mockGenresRepo = new Mock<IGenresRepository>();

        mockGenresRepo.Setup(g => g.GetAllGenresAsync())
            .ReturnsAsync(genres);
        var genresController = new GenresController(mockGenresService.Object,
            mockGameGenresRepo.Object,
            mockGenresRepo.Object);

        var result = await genresController.GetAllGenresAsync();

        Assert.NotNull(result);
        Assert.IsType<List<AllGenresResponseDto>>(result.Value);
    }

    [Fact]
    public async Task ShouldReturnAGenreObjectByItsId()
    {
        var mockGenresService = new Mock<IGenreService>();
        var mockGameGenresRepo = new Mock<IGameGenresRepository>();
        var mockGenresRepo = new Mock<IGenresRepository>();

        var genreResponse = new NewGenreDto
        {
            Id = Guid.Parse("123e4567-e89b-12d3-a456-426614174001"),
            Name = "genreName",
            ParentGenreId = Guid.Empty,
        };
        var genreId = Guid.Parse("123e4567-e89b-12d3-a456-426614174001");
        mockGenresRepo.Setup(g => g.GetGenreByIdAsync(genreId))
            .ReturnsAsync(genreResponse);
        var genreController = new GenresController(
            mockGenresService.Object,
            mockGameGenresRepo.Object,
            mockGenresRepo.Object);

        var result = await genreController.GetGenreByIdAsync(genreResponse.Id);

        Assert.NotNull(result);
        Assert.Equal(genreResponse.Id, result.Value.Id);
    }

    [Fact]
    public async Task ShouldReturnAGenreObjectByItsKey()
    {
        var mockGenresService = new Mock<IGenreService>();
        var mockGameGenresRepo = new Mock<IGameGenresRepository>();
        var mockGenresRepo = new Mock<IGenresRepository>();
        var genresResponse = MockGenreData.GetMockGenres()
            .Select(genres => new GenreByParentDto
            {
                Id = genres.Id,
                Name = genres.Name,
            }).ToList();

        var genreId = Guid.Parse("123e4567-e89b-12d3-a456-426614174002");
        mockGenresRepo.Setup(g => g.GetGenreByParentId(genreId))
            .ReturnsAsync(genresResponse);
        var genreController = new GenresController(
            mockGenresService.Object,
            mockGameGenresRepo.Object,
            mockGenresRepo.Object);

        var result = await genreController.GetGenreByParentIdAsync(genreId);

        Assert.NotNull(result);
        Assert.Equal(6, result.Value.Count);
    }

    [Fact]
    public async Task ShouldReturnAnUpdatedGenreObject()
    {
        var mockGenresService = new Mock<IGenreService>();
        var mockGameGenresRepo = new Mock<IGameGenresRepository>();
        var mockGenresRepo = new Mock<IGenresRepository>();
        var genreRequest = new UpdateGenreDto
        {
            Genre = new NewGenreDto
            {
                Id = Guid.Parse("123e4567-e89b-12d3-a456-426614174003"),
                Name = "newGenreName",
                ParentGenreId = Guid.NewGuid(),
            }
        };

        var genreResponse = new Genre
        {
            Id = Guid.Parse("123e4567-e89b-12d3-a456-426614174003"),
            Name = "UpdatedGenreName",
            ParentGenreId = null,
        };
        mockGenresRepo.Setup(g => g.UpdateGenreAsync(genreRequest))
            .ReturnsAsync(genreResponse);
        mockGenresService.Setup(g => g.IsACycleReference(genreRequest.Genre)).ReturnsAsync(false);
        var genreController = new GenresController(
            mockGenresService.Object,
            mockGameGenresRepo.Object,
            mockGenresRepo.Object);

        var result = await genreController.UpdateGenreAsync(genreRequest);

        Assert.NotNull(result);
        Assert.IsType<Genre>(result.Value);
    }
}
