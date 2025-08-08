using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Recipe
{
    [ApiVersion(1, Deprecated = false)]

    public class RecipeController(IMediator mediator) : ApiBaseController(mediator)
    {
        [HttpGet("recipe")]
        public async Task<IActionResult> GetRecipes()
        {
            return Ok();
        }
        [HttpGet("recipe/{id}")]
        public async Task<IActionResult> GetRecipeById()
        {
            return Ok();
        }
        [HttpPost]
        public async Task<IActionResult> CreateRecipe()
        {
            return Ok();
        }

        [HttpPut("recipe/{id}")]
        public async Task<IActionResult> UpdateRecipe()
        {
            return Ok();
        }

        [HttpDelete("recipe/{id}")]
        public async Task<IActionResult> DeleteRecipe()
        {
            return Ok();

        }
    }
}
