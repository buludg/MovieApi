using MovieApi.Application.Features.CQRSDesingPattern.Queries.SeriesQueries;
using MovieApi.Application.Features.CQRSDesingPattern.Results.SeriesResults;
using MovieApi.Persistence.Context;


namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.SeriesHandlers
{
    public class GetSeriesByIdQueryHandler
    {
        private readonly MovieContext _context;
        public GetSeriesByIdQueryHandler(MovieContext context)
        {
            _context = context;
        }

        public async Task<GetSeriesByIdQueryResult> Handle(GetSeriesByIdQuery query)
        {
            var value = await _context.Serieses.FindAsync(query.SeriesId);
            return new GetSeriesByIdQueryResult
            {
                CoverImageUrl = value.CoverImageUrl,
                CreatedYear = value.CreatedYear,
                Description = value.Description,
                Rating = value.Rating,
                Status = value.Status,
                Title = value.Title,
                AverageEpisodeDuration= value.AverageEpisodeDuration,
                SeriesId = value.SeriesId,
                SeasonCount = value.SeasonCount,
                FirstAirDate= value.FirstAirDate,
                EpisodeCount= value.EpisodeCount,
                CategoryId= value.CategoryId
            };
        }
    }
}
