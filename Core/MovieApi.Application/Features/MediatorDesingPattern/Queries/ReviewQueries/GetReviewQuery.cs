using MediatR;
using MovieApi.Application.Features.MediatorDesingPattern.Results.ReviewResults;

namespace MovieApi.Application.Features.MediatorDesingPattern.Queries.ReviewQueries
{
    public class GetReviewQuery:IRequest<List<GetReviewQueryResult>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
