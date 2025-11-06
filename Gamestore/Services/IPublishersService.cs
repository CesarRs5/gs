using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Services;

public interface IPublishersService
{
    Task<Publisher> AddNewPublisherAsync(PublisherRequestDto request);

    Task<AllFieldsPublisherDto> GetPublisherByCompanyName(string companyName);

    Task<List<AllFieldsPublisherDto>> GetAllPublishersAsync();

    Task UpdatePublisher(PublisherUpdateDto request);

    Task DeletePublisher(Guid id);

    Task<List<GameResponseDto>> GetGamesByPublisherCompanyName(string companyName);
}
