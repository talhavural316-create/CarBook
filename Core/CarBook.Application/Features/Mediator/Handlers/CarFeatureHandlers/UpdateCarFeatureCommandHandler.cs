using CarBook.Application.Features.Mediator.Commands.CarFeatureCommands;
using CarBook.Application.Interfaces.CarFeatureInterfaces;
using CarBook.Domain.Entities;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.CarFeatureHandlers
{
    public class UpdateCarFeatureCommandHandler : IRequestHandler<UpdateCarFeatureCommand>
    {
        private readonly ICarFeatureRepository _repository;

        public UpdateCarFeatureCommandHandler(ICarFeatureRepository repository)
        {
            _repository = repository;
        }

        public Task Handle(UpdateCarFeatureCommand request, CancellationToken cancellationToken)
        {
            var value = _repository.GetCarFeatureById(request.CarFeatureId);
            if (value == null)
            {
                return Task.CompletedTask;
            }

            value.CarId = request.CarId;
            value.FeatureId = request.FeatureId;
            value.Available = request.Available;
            _repository.UpdateCarFeature(value);

            return Task.CompletedTask;
        }
    }
}
