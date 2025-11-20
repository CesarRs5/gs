using AutoMapper;
using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Helpers;

public class AutoMapperProfiles : Profile
{
    public AutoMapperProfiles()
    {
        CreateMap<Game, GameResponseDto>();
        CreateMap<GenreDto, Genre>();
        CreateMap<Genre, AllGenresResponseDto>();
        CreateMap<Genre, NewGenreDto>();
        CreateMap<Genre, GenreByParentDto>();
        CreateMap<NewPlatformDto, Platform>();
        CreateMap<Platform, PlatformDto>();
    }
}
