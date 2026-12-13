using CarBook.Application.Features.Mediator.Commands.CarFeatureCommands;
using CarBook.Application.Interfaces.CarFeatureInterfaces;
using CarBook.Domain.Entities;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.CarFeatureHandlers
{
    public class CreateCarFeatureCommandHandler : IRequestHandler<CreateCarFeatureCommand, bool>
    {
        private readonly ICarFeatureRepository _repository;

        public CreateCarFeatureCommandHandler(ICarFeatureRepository repository)
        {
            _repository = repository;
        }

        public Task<bool> Handle(CreateCarFeatureCommand request, CancellationToken cancellationToken)
        {
            if (_repository.CarFeatureExists(request.CarId, request.FeatureId))
            {
                return Task.FromResult(false);
            }

            _repository.CreateCarFeature(new CarFeature
            {
                CarId = request.CarId,
                FeatureId = request.FeatureId,
                Available = request.Available
            });

            return Task.FromResult(true);
        }
    }
}
