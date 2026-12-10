using Gestion.Application.Features.Recette.Commands.CreateRecette;
using Gestion.Application.Features.Recette.Commands.DeleteRecette;
using Gestion.Application.Features.Recette.Commands.UpdateRecette;
using Gestion.Application.Features.Recette.Queries.GetRecettes;
using Gestion.Application.Features.Recette.Queries.GetRecettesById;
using Gestion.Application.Features.Recette.Requests;
using Gestion.Application.Features.Recette.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Gestion.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecetteController(ISender sender) : ControllerBase
    {
        // GET: api/<RecetteController>
        [HttpGet]
        public async Task<IActionResult> GetAllRecette()
        {
            List<RecettesListResponse> recette = await sender.Send(new GetRecettesQuery());
            return Ok(recette);
        }
        
            
        

        // GET api/<RecetteController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRecetteById(Guid id)
        {
            RecettesReponse recette = await sender.Send(new GetRecettesByIdQuery(id));
            if (recette is null)
                return NotFound();
            return Ok(recette);
        }

        // POST api/<RecetteController>
        [HttpPost]
        public async Task<IActionResult> CreateRecette(CreateRecettesRequest request)
        {
            CreateRecettesCommands command = new()
            {
                Instructions = request.Instructions
            };

            Guid Id = await sender.Send(command);

            return Created($"/API/Recettes/{Id} ", Id);
        }

        // PUT api/<RecetteController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRecette(Guid id, UpdateRecettesrequest request)
        {
            UpdateRecetteCommand command = new()
            {
                Id = id,
                Instructions = request.Instructions
            };

            await sender.Send(command);

            return NoContent();

        }

        // DELETE api/<RecetteController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleterecette(Guid id)
        {
            bool found = await sender.Send(new DeleteRecetteCommande(id));

            if(!found)
                return NotFound();
            return NoContent();
        }
    }
}
