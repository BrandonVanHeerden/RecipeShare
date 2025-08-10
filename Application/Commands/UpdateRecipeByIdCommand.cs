using Domain.RecipeResult;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands
{
   
    public sealed class UpdateRecipeByIdCommand : IRequest<Result<bool>>
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Steps { get; set; } = string.Empty;
        public int CookingTimeMinutes { get; set; }
        public string DietaryTags { get; set; } = string.Empty;
        public UpdateRecipeByIdCommand(int id, string title, string ingredients, string steps, int cookingTimeMinutes, string dietaryTags)
        {
            Id = id;
            Title = title;
            Ingredients = ingredients;
            Steps = steps;
            CookingTimeMinutes = cookingTimeMinutes;
            DietaryTags = dietaryTags;

        }
    }

    public sealed class UpdateRecipeByIdCommandHandler : IRequestHandler<UpdateRecipeByIdCommand, Result<bool>>
    {
        public Task<Result<bool>> Handle(UpdateRecipeByIdCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
