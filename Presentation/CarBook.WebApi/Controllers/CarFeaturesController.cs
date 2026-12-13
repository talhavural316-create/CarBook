using CarBook.Application.Features.Mediator.Commands.CarFeatureCommands;
using CarBook.Application.Features.Mediator.Queries.CarFeatureQueries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CarBook.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarFeaturesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CarFeaturesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("car/{carId}")]
        public async Task<IActionResult> GetCarFeaturesByCarId(int carId)
        {
            var values = await _mediator.Send(new GetCarFeaturesByCarIdQuery(carId));
            return Ok(values);
        }

        [HttpGet("car/{carId}/available")]
        public async Task<IActionResult> GetAvailableCarFeaturesByCarId(int carId)
        {
            var values = await _mediator.Send(new GetAvailableCarFeaturesByCarIdQuery(carId));
            return Ok(values);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCarFeatureById(int id)
        {
            var value = await _mediator.Send(new GetCarFeatureByIdQuery(id));
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCarFeature(CreateCarFeatureCommand command)
        {
            var created = await _mediator.Send(command);
            if (!created)
            {
                return Conflict("Bu araç için seçilen özellik zaten kayıtlı.");
            }

            return Ok("Araç özelliği başarıyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCarFeature(UpdateCarFeatureCommand command)
        {
            await _mediator.Send(command);
            return Ok("Araç özelliği başarıyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveCarFeature(int id)
        {
            await _mediator.Send(new RemoveCarFeatureCommand(id));
            return Ok("Araç özelliği başarıyla silindi");
        }
    }
}
