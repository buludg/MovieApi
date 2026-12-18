using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Application.Features.CQRSDesignPattern.Handlers.MovieHandlers;
using MovieApi.Application.Features.CQRSDesignPattern.Handlers.SeriesHandlers;
using MovieApi.Application.Features.CQRSDesingPattern.Commands.SeriesCommands;
using MovieApi.Application.Features.CQRSDesingPattern.Queries.SeriesQueries;

namespace SeriesApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeriesesController : ControllerBase
    {
        private readonly CreateSeriesCommandHandler _createSeriesCommandHandler;
        private readonly RemoveSeriesCommandHandler _removeSeriesCommandHandler;
        private readonly UpdateSeriesCommandHandler _updateSeriesCommandHandler;
        private readonly GetSeriesByIdQueryHandler _getSeriesByIdQueryHandler;
        private readonly GetSeriesQueryHandler _getSeriesQueryHandler;
        private readonly GetSeriesWithCategoryQueryHandler _getSeriesWithCategoryQueryHandler;



        public SeriesesController(CreateSeriesCommandHandler createSeriesCommandHandler,
            RemoveSeriesCommandHandler removeSeriesCommandHandler,
            UpdateSeriesCommandHandler updateSeriesCommandHandler,
            GetSeriesByIdQueryHandler getSeriesByIdQueryHandler,
            GetSeriesQueryHandler getSeriesQueryHandler,
            GetSeriesWithCategoryQueryHandler getSeriesWithCategoryQueryHandler)
        {
            _createSeriesCommandHandler = createSeriesCommandHandler;
            _removeSeriesCommandHandler = removeSeriesCommandHandler;
            _updateSeriesCommandHandler = updateSeriesCommandHandler;
            _getSeriesByIdQueryHandler = getSeriesByIdQueryHandler;
            _getSeriesQueryHandler = getSeriesQueryHandler;
            _getSeriesWithCategoryQueryHandler = getSeriesWithCategoryQueryHandler;
        }
        [HttpGet]
        public async Task<IActionResult> SeriesList()
        {
            var value = await _getSeriesQueryHandler.Handle();
            return Ok(value);
        }
        [HttpPost]
        public async Task<IActionResult> CreateSeries(CreateSeriesCommand command)
        {
            await _createSeriesCommandHandler.Handle(command);
            return Ok("Dizi ekleme başarılı");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteSeries(int id)
        {
            await _removeSeriesCommandHandler.Handle(new RemoveSeriesCommand(id));
            return Ok("Silme işlemei başarılı");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateSeries(UpdateSeriesCommand command)
        {
            await _updateSeriesCommandHandler.Handle(command);
            return Ok("Güncelleme başarılı");
        }
        [HttpGet("GetSeries")]
        public async Task<IActionResult> GetSeries(int id)
        {
            var value = await _getSeriesByIdQueryHandler.Handle(new GetSeriesByIdQuery(id));
            return Ok(value);
        }

        [HttpGet("GetSeriesWithCategory")]
        public async Task<IActionResult> GetSeriesWithCategory()
        {
            var value = await _getSeriesWithCategoryQueryHandler.Handle();
            return Ok(value);
        }
    }
}
