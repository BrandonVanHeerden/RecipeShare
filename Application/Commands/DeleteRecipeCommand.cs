using Domain.RecipeResult;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands
{
    public sealed class DeleteRecipeCommand : IRequest<Result<bool>>
    {
        public int Id { get; set; }
        public DeleteRecipeCommand(int id) 
        {
            Id = id;
        }
    }

    public sealed class DeleteRecipeCommandHandler : IRequestHandler<DeleteRecipeCommand, Result<bool>>
    {
        public async Task<Result<bool>> Handle(DeleteRecipeCommand request, CancellationToken cancellationToken)
        {
            return Result<bool>.Success(true);
        }
    }
   
}
