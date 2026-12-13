using CarBook.Application.Features.Mediator.Results.CarFeatureResults;
using MediatR;
using System.Collections.Generic;

namespace CarBook.Application.Features.Mediator.Queries.CarFeatureQueries
{
    public class GetAvailableCarFeaturesByCarIdQuery : IRequest<List<GetAvailableCarFeaturesByCarIdQueryResult>>
    {
        public int CarId { get; set; }

        public GetAvailableCarFeaturesByCarIdQuery(int carId)
        {
            CarId = carId;
        }
    }
}
