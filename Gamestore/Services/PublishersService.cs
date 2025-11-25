using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Interfaces;
using Gamestore.Models;

namespace Gamestore.Services;

public class PublishersService(IPublishersRepository publisherRepo, IUnitOfWork unitOfWork) : IPublishersService
{
    public async Task<Publisher> AddNewPublisherAsync(PublisherRequestDto request)
    {
        if (await publisherRepo.DoesPublisherExist(request.Publisher.CompanyName))
        {
            throw new ConflictException("The Publisher you are trying to add already exists. Please verify the information and try again");
        }

        var publisher = RequestToPublisher(request);
        await publisherRepo.AddPublisherAsync(publisher);
        await unitOfWork.SaveChangesAsync();
        return publisher;
    }

    public async Task<AllFieldsPublisherDto> GetPublisherByCompanyName(string companyName)
    {
        var publisher = string.IsNullOrEmpty(companyName) ?
            throw new BadRequestException("Oops! The request seems incomplete. Please make sure the company name isn’t empty or null and try again!😊")
            : await publisherRepo.GetPublisherByCompanyName(companyName);
        return publisher ?? throw new NotFoundException("Sorry, we couldn’t find a publisher with that company name. Please double-check and try again!");
    }

    public Task<List<AllFieldsPublisherDto>> GetAllPublishersAsync()
    {
        return publisherRepo.GetAllPublishersAsync();
    }

    public async Task UpdatePublisher(PublisherUpdateDto request)
    {
        await publisherRepo.UpdatePublisherAsync(request);
    }

    public async Task DeletePublisher(Guid id)
    {
        await publisherRepo.DeletePublisher(id);
    }

    public async Task<List<GameResponseDto>> GetGamesByPublisherCompanyName(string companyName)
    {
        var publisher = await GetPublisherByCompanyName(companyName);
        var games = await unitOfWork.GamesRepo.GetGamesByPublisherId(publisher.Id);
        return games;
    }

    private static Publisher RequestToPublisher(PublisherRequestDto request)
    {
        var publisher = new Publisher
        {
            Id = Guid.NewGuid(),
            CompanyName = request.Publisher.CompanyName,
            HomePage = request.Publisher.HomePage,
            Description = request.Publisher.Description,
        };

        return publisher;
    }
}
