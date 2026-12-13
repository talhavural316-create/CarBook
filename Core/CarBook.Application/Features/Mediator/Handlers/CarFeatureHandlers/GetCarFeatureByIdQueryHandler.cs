using CarBook.Application.Features.Mediator.Queries.CarFeatureQueries;
using CarBook.Application.Features.Mediator.Results.CarFeatureResults;
using CarBook.Application.Interfaces.CarFeatureInterfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.CarFeatureHandlers
{
    public class GetCarFeatureByIdQueryHandler : IRequestHandler<GetCarFeatureByIdQuery, GetCarFeatureByIdQueryResult?>
    {
        private readonly ICarFeatureRepository _repository;

        public GetCarFeatureByIdQueryHandler(ICarFeatureRepository repository)
        {
            _repository = repository;
        }

        public Task<GetCarFeatureByIdQueryResult?> Handle(GetCarFeatureByIdQuery request, CancellationToken cancellationToken)
        {
            var value = _repository.GetCarFeatureById(request.Id);
            if (value == null)
            {
                return Task.FromResult<GetCarFeatureByIdQueryResult?>(null);
            }

            return Task.FromResult<GetCarFeatureByIdQueryResult?>(new GetCarFeatureByIdQueryResult
            {
                CarFeatureId = value.CarFeatureId,
                CarId = value.CarId,
                FeatureId = value.FeatureId,
                FeatureName = value.Feature.Name,
                Available = value.Available
            });
        }
    }
}
