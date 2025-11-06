using AutoMapper;
using Gamestore.Data;
using Gamestore.Dtos;
using Gamestore.Models;
using Gamestore.Repositories;
using GameStore.Test.MockData;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Test;

public class PlatformsRepositoryTest
{
    [Fact]
    public async Task ShouldAddAPlatformAndReturnAPlatformObject()
    {
        var context = SetupDataContext();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<NewPlatformDto, Platform>(); // otros mapeos si son necesarios
        });

        var request = new PlatformRequestDto
        {
            Platform = new NewPlatformDto
            {
                Type = "Pc",

            }
        };

        var mapper = config.CreateMapper();
        var platformRepo = new PlatformsRepository(context, mapper);
        var result = await platformRepo.AddNewPlatform(request);

        Assert.NotNull(result);
        Assert.IsType<Platform>(result);
        Assert.Equal(request.Platform.Type, result.Type);
    }

    [Fact]
    public async Task ShouldReturnAllPlatformsRegistered()
    {
        var context = SetupDataContext();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Platform, PlatformDto>(); // otros mapeos si son necesarios
        });

        var mapper = config.CreateMapper();
        var platformsRepo = new PlatformsRepository(context, mapper);
        var result = await platformsRepo.GetAllPlatforms();

        Assert.NotNull(result);
        Assert.Empty(result);
        Assert.IsType<List<PlatformDto>>(result);
    }

    [Fact]
    public async Task ShouldReturnAPlatformById()
    {
        var context = SetupDataContext();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Platform, PlatformDto>(); // otros mapeos si son necesarios
        });
        var platformId = Guid.NewGuid();
        var mapper = config.CreateMapper();
        var platformsRepo = new PlatformsRepository(context, mapper);
        var platform = new Platform
        {
            Id = platformId,
            Type = "Xbox"
        };
        await context.Platforms.AddAsync(platform);
        await context.SaveChangesAsync();
        var result = await platformsRepo.GetPlatformById(platform.Id);

        Assert.NotNull(result);
        Assert.IsType<PlatformDto>(result);
        Assert.Equal(platformId, result.Id);
    }

    [Fact]
    public async Task ShouldReturnPlatformsByTheirIds()
    {
        var context = SetupDataContext();
        var platforms = MockPlatformData.GetMockPlatforms()
            .Select(platform => new Platform
            {
                Id = platform.Id,
                Type = platform.Type,
            }).ToList();
        var platformsIds = platforms.Select(platform => platform.Id).ToList();
        await context.Platforms.AddRangeAsync(platforms);
        await context.SaveChangesAsync();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Platform, PlatformDto>();
        });
        var mapper = config.CreateMapper();
        var platformsRepo = new PlatformsRepository(context, mapper);

        var result = await platformsRepo.GetPlatformsByIds(platformsIds);
        Assert.NotNull(result);
        Assert.IsType<List<PlatformDto>>(result);

    }

    [Fact]
    public async Task ShouldReturnAnUpdatedGenreObject()
    {
        var context = SetupDataContext();
        var platforms = MockPlatformData.GetMockPlatforms()
            .Select(platform => new Platform
            {
                Id = platform.Id,
                Type = platform.Type,
            }).ToList();
        var platformId = Guid.Parse("123e4567-e89b-12d3-a456-426614174025");
        var request = new PlatformDto
        {
            Id = platformId,
            Type = "Android"
        };
        await context.Platforms.AddRangeAsync(platforms);
        await context.SaveChangesAsync();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Genre, GenreByParentDto>(); // otros mapeos si son necesarios
        });
        var mapper = config.CreateMapper();
        var platformRepo = new PlatformsRepository(context, mapper);

        var result = await platformRepo.UpdatePlatform(request);

        Assert.NotNull(result);
        Assert.IsType<Platform>(result);
    }


    private static DataContext SetupDataContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<DataContext>()
           .UseInMemoryDatabase(Guid.NewGuid().ToString());
        return new DataContext(optionsBuilder.Options);
    }

}
