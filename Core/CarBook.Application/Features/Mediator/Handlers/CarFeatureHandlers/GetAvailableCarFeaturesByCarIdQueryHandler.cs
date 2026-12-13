using CarBook.Application.Features.Mediator.Queries.CarFeatureQueries;
using CarBook.Application.Features.Mediator.Results.CarFeatureResults;
using CarBook.Application.Interfaces.CarFeatureInterfaces;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.CarFeatureHandlers
{
    public class GetAvailableCarFeaturesByCarIdQueryHandler : IRequestHandler<GetAvailableCarFeaturesByCarIdQuery, List<GetAvailableCarFeaturesByCarIdQueryResult>>
    {
        private readonly ICarFeatureRepository _repository;

        public GetAvailableCarFeaturesByCarIdQueryHandler(ICarFeatureRepository repository)
        {
            _repository = repository;
        }

        public Task<List<GetAvailableCarFeaturesByCarIdQueryResult>> Handle(GetAvailableCarFeaturesByCarIdQuery request, CancellationToken cancellationToken)
        {
            var values = _repository.GetAvailableCarFeaturesByCarId(request.CarId);
            var results = values.Select(x => new GetAvailableCarFeaturesByCarIdQueryResult
            {
                CarFeatureId = x.CarFeatureId,
                CarId = x.CarId,
                FeatureId = x.FeatureId,
                FeatureName = x.Feature.Name,
                Available = x.Available
            }).ToList();

            return Task.FromResult(results);
        }
    }
}
