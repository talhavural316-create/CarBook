using CarBook.Application.Features.Mediator.Commands.CarFeatureCommands;
using CarBook.Application.Interfaces.CarFeatureInterfaces;
using CarBook.Domain.Entities;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.CarFeatureHandlers
{
    public class RemoveCarFeatureCommandHandler : IRequestHandler<RemoveCarFeatureCommand>
    {
        private readonly ICarFeatureRepository _repository;

        public RemoveCarFeatureCommandHandler(ICarFeatureRepository repository)
        {
            _repository = repository;
        }

        public Task Handle(RemoveCarFeatureCommand request, CancellationToken cancellationToken)
        {
            var value = _repository.GetCarFeatureById(request.Id);
            if (value != null)
            {
                _repository.RemoveCarFeature(value);
            }

            return Task.CompletedTask;
        }
    }
}
