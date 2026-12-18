using MovieApi.Application.Features.CQRSDesingPattern.Commands.SeriesCommands;
using MovieApi.Domain.Entities;
using MovieApi.Persistence.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.SeriesHandlers
{
    public class CreateSeriesCommandHandler
    {
        private readonly MovieContext _context;
        public CreateSeriesCommandHandler(MovieContext context)
        {
            _context = context;
        }
        public async Task Handle(CreateSeriesCommand command)
        {
            _context.Serieses.Add(new Series
            {
                CoverImageUrl = command.CoverImageUrl,
                CreatedYear = command.CreatedYear,
                Description = command.Description,        
                Rating = command.Rating,
                Status = command.Status,
                Title = command.Title,
                AverageEpisodeDuration = command.AverageEpisodeDuration,
                CategoryId= command.CategoryId,
                EpisodeCount = command.EpisodeCount,
                FirstAirDate = command.FirstAirDate,
                SeasonCount = command.SeasonCount,   
            });
            await _context.SaveChangesAsync();
        }
    }
}
