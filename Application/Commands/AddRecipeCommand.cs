using Domain.RecipeResult;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands
{
  

    public sealed class AddRecipeCommand : IRequest<Result<bool>>
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Steps { get; set; } = string.Empty;
        public int CookingTimeMinutes { get; set; }
        public string DietaryTags { get; set; } = string.Empty;
    }

    public sealed class AddRecipeCommandHandler : IRequestHandler<AddRecipeCommand, Result<bool>>
    {
        public Task<Result<bool>> Handle(AddRecipeCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
