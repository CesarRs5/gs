using Gamestore.Dtos;
using Gamestore.Models;
using Gamestore.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Gamestore.Controllers;

[ApiController]
[Route("[controller]")]
public class PublishersController(IPublishersService publishersService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Publisher>> AddNewPublisherAsync(PublisherRequestDto request)
    {
        if (request.Publisher.CompanyName.IsNullOrEmpty()
            || request.Publisher.HomePage.IsNullOrEmpty()
            || request.Publisher.Description.IsNullOrEmpty())
        {
            return BadRequest("Oops, It looks like some information has not been entered properly, please verify the information and try again");
        }

        var publisher = await publishersService.AddNewPublisherAsync(request);

        return publisher;
    }

    [HttpGet("{companyName}")]
    public async Task<ActionResult<AllFieldsPublisherDto>> GetPublisherByCompanyName(string companyName)
    {
        return await publishersService.GetPublisherByCompanyName(companyName);
    }

    [HttpGet]
    public async Task<ActionResult<List<AllFieldsPublisherDto>>> GetAllPublishersAsync()
    {
        return await publishersService.GetAllPublishersAsync();
    }

    [HttpPut]
    public async Task<ActionResult> UpdatePublisherAsync(PublisherUpdateDto publisher)
    {
        if (publisher.Publisher.CompanyName.IsNullOrEmpty()
            || publisher.Publisher.HomePage.IsNullOrEmpty()
            || publisher.Publisher.Description.IsNullOrEmpty())
        {
            return BadRequest("Oops, It looks like some information has not been entered properly, please verify the information and try again");
        }

        await publishersService.UpdatePublisher(publisher);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeletePublisherAsync(Guid id)
    {
        await publishersService.DeletePublisher(id);
        return NoContent();
    }

    [HttpGet("{companyName}/games")]
    public async Task<ActionResult<List<GameResponseDto>>> GetGamesByPublisherCompanyNameAsync(string companyName)
    {
        var games = await publishersService.GetGamesByPublisherCompanyName(companyName);
        return games;
    }
}