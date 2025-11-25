using Gamestore.Data;
using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Interfaces;
using Gamestore.Models;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Repositories;

public class PublishersRepository(DataContext context) : IPublishersRepository
{
    public async Task AddPublisherAsync(Publisher publisher)
    {
        await context.Publishers.AddAsync(publisher);
    }

    public async Task<AllFieldsPublisherDto> GetPublisherByCompanyName(string companyName)
    {
        return await context.Publishers.Where(cn => cn.CompanyName == companyName)
            .Select(p => new AllFieldsPublisherDto
            {
                Id = p.Id,
                CompanyName = p.CompanyName,
                HomePage = p.HomePage,
                Description = p.Description,
            }).SingleOrDefaultAsync();
    }

    public Task<List<AllFieldsPublisherDto>> GetAllPublishersAsync()
    {
        return context.Publishers.
            Select(p => new AllFieldsPublisherDto
            {
                Id = p.Id,
                CompanyName = p.CompanyName,
                HomePage = p.HomePage,
                Description = p.Description,
            }).ToListAsync();
    }

    public async Task<AllFieldsPublisherDto> GetPublisherByIdAsync(Guid publisherId)
    {
        return await context.Publishers.Where(p => p.Id == publisherId)
            .Select(p => new AllFieldsPublisherDto
            {
                Id = p.Id,
                CompanyName = p.CompanyName,
                HomePage = p.HomePage,
                Description = p.Description,
            }).SingleOrDefaultAsync();
    }

    public async Task<bool> DoesPublisherExist(string companyName)
    {
        return await context.Publishers.AnyAsync(p => p.CompanyName == companyName);
    }

    public async Task UpdatePublisherAsync(PublisherUpdateDto request)
    {
        var publisher = await context.Publishers.SingleOrDefaultAsync(p => p.Id == request.Publisher.Id) ?? throw new NotFoundException("The publisher you are trying to update is not registered. Please verify the information and try again!");
        publisher.Id = request.Publisher.Id;
        publisher.CompanyName = request.Publisher.CompanyName;
        publisher.HomePage = request.Publisher.HomePage;
        publisher.Description = request.Publisher.Description;

        await context.SaveChangesAsync();
    }

    public async Task DeletePublisher(Guid id)
    {
        var publisher = await context.Publishers.SingleOrDefaultAsync(p => p.Id == id) ?? throw new NotFoundException("The publisher you are trying to remove is not registered. Please verify the information and try again!");
        context.Publishers.Remove(publisher);
        await context.SaveChangesAsync();
    }
}