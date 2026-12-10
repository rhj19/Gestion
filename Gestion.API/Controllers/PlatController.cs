using Gestion.Application.Features.Plat.Commands.CreatePlat;
using Gestion.Application.Features.Plat.Commands.DeletePlat;
using Gestion.Application.Features.Plat.Commands.UpdatePlat;
using Gestion.Application.Features.Plat.Queries.GetPlats;
using Gestion.Application.Features.Plat.Queries.GetPlatsById;
using Gestion.Application.Features.Plat.Requests;
using Gestion.Application.Features.Plat.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Gestion.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlatController(ISender sender) : ControllerBase
    {
        // GET: api/<PlatController>
        [HttpGet]
        public async Task<IActionResult> GetAllPlats()
        {
            List<PlatsListReponse> plats = await sender.Send(new GetPlatsQuery());
            return Ok(plats);
        }

        // GET api/<PlatController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByPlatId(Guid Id)
        {
            PlatsReponse plats = await sender.Send(new GetPlatsByIdQuery(Id));

            if (plats is null)
                return NotFound();
            return Ok(plats);
        }

        // POST api/<PlatController>
        [HttpPost]
        public async Task<IActionResult> CreatePlat(CreatePlatsRequest request)
        {
            CreatePlatsCommands commands = new()
            {
                Name = request.Name,
                Price = request.Price,
                recettes = request.recettes,
                RecettesId = request.RecettesId
            };

            Guid Id = await sender.Send(commands);

            return Created($"/API/Plats/{Id} ", Id);
        }

        // PUT api/<PlatController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlat(Guid id, UpdatePlatsRequest request)
        {
            UpdatePlatCommand command = new()
            {
                Id = id,
                Name = request.Name,
                Price = request.Price
            };

            await sender.Send(command);

            return NoContent();
        }

        // DELETE api/<PlatController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlat(Guid id)
        {
            bool found = await sender.Send(new DeletePlatCommand(id));

            if(!found)
                return NotFound();
            return NoContent();
        }
    }
}
