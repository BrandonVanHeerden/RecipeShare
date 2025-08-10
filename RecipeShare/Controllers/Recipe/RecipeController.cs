using Application.Commands;
using Application.Contracts.Recipe;
using Application.Queries;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace Api.Controllers.Recipe
{
    [ApiVersion(1, Deprecated = false)]

    public class RecipeController(IMediator mediator) : ApiBaseController(mediator)
    {
        [MapToApiVersion(1)]
        [HttpGet("recipe")]
        public async Task<IActionResult> GetRecipes(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetRecipeQuery(), cancellationToken);
            return Ok(result);
        }
        [MapToApiVersion(1)]
        [HttpGet("recipe/{id}")]
        public async Task<IActionResult> GetRecipeById([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetRecipeByIdQuery(id), cancellationToken);
            return Ok(result);
        }
        [MapToApiVersion(1)]
        [HttpPost("recipe")]
        public async Task<IActionResult> CreateRecipe(AddRecipeCommand addRecipe, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(addRecipe,cancellationToken);
            return Ok(result);
        }
        [MapToApiVersion(1)]
        [HttpPut("recipe/{id}")]
        public async Task<IActionResult> UpdateRecipe([FromRoute] int id, [FromBody] UpdateRecipeContract recipeContract, CancellationToken cancellationToken )
        {
            var result = await _mediator.Send(new UpdateRecipeByIdCommand(id, recipeContract.Title, recipeContract.Ingredients, recipeContract.Steps, recipeContract.CookingTimeMinutes, recipeContract.DietaryTags), cancellationToken);
            return Ok(result);
        }
        [MapToApiVersion(1)]
        [AllowAnonymous]
        [HttpDelete("recipe/{id}")]
        public async Task<IActionResult> DeleteRecipe([FromRoute]int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteRecipeCommand(id),cancellationToken);
            return Ok(result);

        }
    }
}
