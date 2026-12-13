using CarBook.Application.Features.Mediator.Results.CarFeatureResults;
using MediatR;
using System.Collections.Generic;

namespace CarBook.Application.Features.Mediator.Queries.CarFeatureQueries
{
    public class GetCarFeaturesByCarIdQuery : IRequest<List<GetCarFeaturesByCarIdQueryResult>>
    {
        public int CarId { get; set; }

        public GetCarFeaturesByCarIdQuery(int carId)
        {
            CarId = carId;
        }
    }
}
