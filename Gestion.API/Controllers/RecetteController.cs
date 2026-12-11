using Gestion.Application.Features.Recette.Commands.CreateRecette;
using Gestion.Application.Features.Recette.Commands.DeleteRecette;
using Gestion.Application.Features.Recette.Commands.UpdateRecette;
using Gestion.Application.Features.Recette.Queries.GetRecettes;
using Gestion.Application.Features.Recette.Queries.GetRecettesById;
using Gestion.API.Requests.Recette;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;
using Gestion.Application.Features.Ingredient.Queries.GetIngredientsById;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Gestion.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecetteController(IMediator _mediator) : ControllerBase
    {
        // GET: api/<RecetteController>
        [HttpGet]
        public async Task<IActionResult> GetAllRecette([FromQuery] GetRecettesQuery query)
        {
            var recette = await _mediator.Send(query);
            return Ok(recette);
        }
        
            
        

        // GET api/<RecetteController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRecetteById([FromRoute] Guid id, [FromQuery] GetIngredientByIdQuery query)
        {
            var recette = await _mediator.Send(query);
            if (recette is null)
                return NotFound();
            return Ok(recette);
        }

        // POST api/<RecetteController>
        [HttpPost]
        public async Task<IActionResult> CreateRecette([FromBody] CreateRecetteRequest request)
        {
            CreateRecettesCommands command = new()
            {
                Instructions = request.Instructions
            };

            Guid Id = await _mediator.Send(command);

            return Created($"/API/Recettes/{Id} ", Id);
        }

        // PUT api/<RecetteController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRecette([FromRoute] Guid id, [FromBody] UpdateRecetteRequest request)
        {
            UpdateRecetteCommand command = new()
            {
                Id = id,
                Instructions = request.Instructions
            };

            await _mediator.Send(command);

            return NoContent();

        }

        // DELETE api/<RecetteController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleterecette([FromRoute] Guid id)
        {
            bool found = await _mediator.Send(new DeleteRecetteCommande(id));

            if(!found)
                return NotFound();
            return NoContent();
        }
    }
}
