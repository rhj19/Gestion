using Gestion.Application.Features.Plat.Commands.CreatePlat;
using Gestion.Application.Features.Plat.Commands.DeletePlat;
using Gestion.Application.Features.Plat.Commands.UpdatePlat;
using Gestion.Application.Features.Plat.Queries.GetPlats;
using Gestion.Application.Features.Plat.Queries.GetPlatsById;
using Gestion.API.Requests.Plat;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Gestion.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlatController(IMediator _mediator) : ControllerBase
    {
        // GET: api/<PlatController>
        [HttpGet]
        public async Task<IActionResult> GetAllPlats([FromQuery] GetPlatsQuery query)
        {
            var plats = await _mediator.Send(query);
            return Ok(plats);
        }

        // GET api/<PlatController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByPlatId([FromRoute] Guid Id, [FromQuery] GetPlatsByIdQuery query)
        {
            var plats = await _mediator.Send(query);

            if (plats is null)
                return NotFound();
            return Ok(plats);
        }

        // POST api/<PlatController>
        [HttpPost]
        public async Task<IActionResult> CreatePlat([FromBody] CreatePlatRequest request)
        {
            CreatePlatsCommands commands = new()
            {
                Name = request.Name,
                Price = request.Price,
                recettes = request.recettes,
                RecettesId = request.RecettesId
            };

            Guid Id = await _mediator.Send(commands);

            return Created($"/API/Plats/{Id} ", Id);
        }

        // PUT api/<PlatController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlat([FromRoute] Guid id, [FromBody] UpdatePlatRequest request)
        {
            UpdatePlatCommand command = new()
            {
                Id = id,
                Name = request.Name,
                Price = request.Price
            };

            await _mediator.Send(command);

            return NoContent();
        }

        // DELETE api/<PlatController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlat([FromRoute] Guid id)
        {
            bool found = await _mediator.Send(new DeletePlatCommand(id));

            if(!found)
                return NotFound();
            return NoContent();
        }
    }
}
