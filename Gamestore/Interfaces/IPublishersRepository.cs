using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface IPublishersRepository
{
    Task AddPublisherAsync(Publisher publisher);

    Task<bool> DoesPublisherExist(string companyName);

    Task<AllFieldsPublisherDto> GetPublisherByCompanyName(string companyName);

    Task<List<AllFieldsPublisherDto>> GetAllPublishersAsync();

    Task<AllFieldsPublisherDto> GetPublisherByIdAsync(Guid publisherId);

    Task UpdatePublisherAsync(PublisherUpdateDto request);

    Task DeletePublisher(Guid id);
}
