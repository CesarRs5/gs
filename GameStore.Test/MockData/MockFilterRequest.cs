

using Gamestore.Dtos;

namespace GameStore.Test.MockData;
public static class MockFilterRequest
{
    public static FilteringParamsDto GetFilterParams()
    {
        return new FilteringParamsDto
        {
            Genres = null,
            Platforms = null,
            Publishers = null,
            MaxPrice = null,
            MinPrice = null,
            Name = null,
            DatePublishing = null,
            Sort = null,
            Page = 1,
            PageCount = 10
        };

    }
}
