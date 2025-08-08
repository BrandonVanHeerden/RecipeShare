using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Recipe
{
    [ApiVersion(1, Deprecated = false)]

    public class RecipeController(IMediator mediator) : ApiBaseController(mediator)
    {
        [MapToApiVersion(1)]
        [HttpGet("recipe")]
        public async Task<IActionResult> GetRecipes()
        {
            return Ok();
        }
        [MapToApiVersion(1)]
        [HttpGet("recipe/{id}")]
        public async Task<IActionResult> GetRecipeById()
        {
            return Ok();
        }
        [MapToApiVersion(1)]
        [HttpPost("recipe")]
        public async Task<IActionResult> CreateRecipe()
        {
            return Ok();
        }
        [MapToApiVersion(1)]
        [HttpPut("recipe/{id}")]
        public async Task<IActionResult> UpdateRecipe()
        {
            return Ok();
        }
        [MapToApiVersion(1)]
        [HttpDelete("recipe/{id}")]
        public async Task<IActionResult> DeleteRecipe()
        {
            return Ok();

        }
    }
}
