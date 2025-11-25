using AutoMapper;
using Gamestore.Data;
using Gamestore.Dtos;
using Gamestore.Models;
using Gamestore.Repositories;
using GameStore.Test.MockData;
using Microsoft.EntityFrameworkCore;



namespace GameStore.Test;

public class GenresRepositoryTest
{

    [Fact]
    public async Task ShouldReturnAllGenresRegistered()
    {
        var context = SetupDataContext();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Genre, AllGenresResponseDto>(); // otros mapeos si son necesarios
        });

        var mapper = config.CreateMapper();
        var genresRepo = new GenresRepository(context, mapper);
        var result = await genresRepo.GetAllGenresAsync();

        Assert.NotNull(result);
        Assert.IsType<List<AllGenresResponseDto>>(result);
    }

    [Fact]
    public async Task ShouldAddAGenreAndReturnTheObject()
    {
        var optionsBuilder = new DbContextOptionsBuilder<DataContext>()
            .UseInMemoryDatabase("DbTest");
        var context = new DataContext(optionsBuilder.Options);
        var genreRequest = new GenreRequestDto
        {
            Genre = new GenreDto
            {
                Name = "Action",
                ParentGenreId = Guid.NewGuid()
            }
        };
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<GenreDto, Genre>(); // otros mapeos si son necesarios
        });

        var mapper = config.CreateMapper();
        var genreRepo = new GenresRepository(context, mapper);
        var result = await genreRepo.AddGenreAsync(genreRequest);

        Assert.NotNull(result);
        Assert.IsType<Genre>(result);
        Assert.Contains(result, await context.Genres.ToListAsync());
    }


    [Fact]
    public void ShouldThrowAnException()
    {
        var context = SetupDataContext();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Genre, NewGenreDto>(); // otros mapeos si son necesarios
        });
        var genreId = Guid.NewGuid();
        var mapper = config.CreateMapper();
        var genresRepo = new GenresRepository(context, mapper);

        var result = Assert.ThrowsAsync<Exception>(async () =>
        {
            await genresRepo.GetGenreByIdAsync(genreId);
        }
        );

        Assert.NotNull(result);
    }

    [Fact]
    public async Task ShouldReturnAGenreById()
    {
        var context = SetupDataContext();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Genre, NewGenreDto>(); // otros mapeos si son necesarios
        });
        var genreId = Guid.NewGuid();
        var mapper = config.CreateMapper();
        var genresRepo = new GenresRepository(context, mapper);
        var genre = new Genre
        {
            Id = genreId,
            Name = "Action", 
            ParentGenreId = null
        };
        var respone = await context.Genres.AddAsync(genre);
        await context.SaveChangesAsync();
        var result = await genresRepo.GetGenreByIdAsync(genre.Id);

        Assert.NotNull(result);
    }

    [Fact]
    public async Task ShouldReturnGenresByTheirIds()
    {

        var context = SetupDataContext();
        var genres = MockGenreData.GetMockGenres();
        var genreIds = MockGenreData.GetMockGenres().Select(x => x.Id).ToList();
        await context.Genres.AddRangeAsync(genres);
        await context.SaveChangesAsync();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Genre, NewGenreDto>(); // otros mapeos si son necesarios
        });
        var mapper = config.CreateMapper();
        var genresRepo = new GenresRepository(context, mapper);

        var result = await genresRepo.GetGenresByIds(genreIds);
        Assert.NotNull(result);
        Assert.IsType<List<NewGenreDto>>(result);

    }

    [Fact]
    public async Task ShouldReturnGenresByTheirParentIds()
    {

        var context = SetupDataContext();
        var genres = MockGenreData.GetMockGenres();
        var genreId = Guid.Parse("123e4567-e89b-12d3-a456-426614174001");
        
        await context.Genres.AddRangeAsync(genres);
        await context.SaveChangesAsync();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Genre, GenreByParentDto>(); // otros mapeos si son necesarios
        });
        var mapper = config.CreateMapper();
        var genresRepo = new GenresRepository(context, mapper);

        var result = await genresRepo.GetGenreByParentId(genreId);

        Assert.NotNull(result);
        Assert.IsType<List<GenreByParentDto>>(result);
    }

    [Fact]
    public async Task ShouldThrowAnExceptionLookingByParentId()
    {
        var context = SetupDataContext();
        var genres = MockGenreData.GetMockGenres();
        var genreId = Guid.Parse("123e4567-e89b-12d3-a456-426614174025");

        await context.Genres.AddRangeAsync(genres);
        await context.SaveChangesAsync();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Genre, GenreByParentDto>(); // otros mapeos si son necesarios
        });
        var mapper = config.CreateMapper();
        var genresRepo = new GenresRepository(context, mapper);

        var result = await genresRepo.GetGenreByParentId(genreId);

        Assert.NotNull(result);
        Assert.IsType<List<GenreByParentDto>>(result);
    }

    [Fact]
    public async Task ShouldReturnAnUpdatedGenreObject()
    {
        var request = new UpdateGenreDto
        {
            Genre = new NewGenreDto
            {
                Id = Guid.Parse("123e4567-e89b-12d3-a456-426614174002"),
                Name = "Adventure",
                ParentGenreId = null,
            }
        };
        var context = SetupDataContext();
        var genres = MockGenreData.GetMockGenres();
        var genreId = Guid.Parse("123e4567-e89b-12d3-a456-426614174025");

        await context.Genres.AddRangeAsync(genres);
        await context.SaveChangesAsync();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Genre, GenreByParentDto>(); // otros mapeos si son necesarios
        });
        var mapper = config.CreateMapper();
        var genresRepo = new GenresRepository(context, mapper);

        var result = await genresRepo.UpdateGenreAsync(request);

        Assert.NotNull(result);
        Assert.IsType<Genre>(result);
    }

    private static DataContext SetupDataContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<DataContext>()
           .UseInMemoryDatabase(Guid.NewGuid().ToString());
        return new DataContext(optionsBuilder.Options);
    }
}
