using Gestion.Application.Features.Ingredient.Commands.CreateIngredient;
using Gestion.Application.Features.Ingredient.Commands.DeleteIngredient;
using Gestion.Application.Features.Ingredient.Commands.UpdateIngredient;
using Gestion.Application.Features.Ingredient.Queries.GetIngredients;
using Gestion.Application.Features.Ingredient.Queries.GetIngredientsById;
using Gestion.Application.Features.Ingredient.Requests;
using Gestion.Application.Features.Ingredient.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Gestion.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientController(ISender sender) : ControllerBase
    {
        // GET: api/<IngredientController>
        [HttpGet]
        public async Task<IActionResult> GetAllIngredient()
        {
            List<IngredientListResponse> ingredient = await sender.Send(new GetIngredientQuery());
            return Ok(ingredient);
        }

        // GET api/<IngredientController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetIngredientById(Guid id)
        {
            IngredientsResponse ingredient = await sender.Send(new GetIngredientByIdQuery(id));

            if(ingredient is null)
                return NotFound();
            return Ok(ingredient);
        }

        // POST api/<IngredientController>
        [HttpPost]
        public async Task<IActionResult> CreateIngredient(CreateIngredientRequest request)
        {
            CreateIngredientsCommands command = new()
            {
                Name = request.Name,
                Price = request.Price,
                Types = request.Types
            };

            Guid Id = await sender.Send(command);

            return Created($"/API/Plats/{Id} ", Id);
        }

        // PUT api/<IngredientController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateIngredient(Guid id, UpdateIngredientRequest request)
        {
            UpdateIngredientCommand command = new()
            {
                Id = id,
                Name= request.Name,
                Price = request.Price,
                Types= request.Types
            };

            await sender.Send(command);

            return NoContent();
            
           
        }

        // DELETE api/<IngredientController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecette(Guid id)
        {
            bool Found = await sender.Send(new DeleteIngredientCommand(id));

            if(!Found)
                return NotFound();
            return NoContent();
        }
    }
}
