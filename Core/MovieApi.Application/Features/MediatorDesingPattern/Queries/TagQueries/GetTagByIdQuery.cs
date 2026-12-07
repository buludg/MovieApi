using MediatR;
using MovieApi.Application.Features.MediatorDesingPattern.Results.TagsResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApi.Application.Features.MediatorDesingPattern.Queries.TagQueries
{
    public class GetTagByIdQuery : IRequest<GetTagByIdQueryResult>
    {
        public GetTagByIdQuery(int tagId)
        {
            TagId = tagId;
        }

        public int TagId { get; set; }
    }
}
