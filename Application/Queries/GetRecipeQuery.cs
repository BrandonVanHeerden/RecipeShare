using Domain.RecipeResult;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries
{
    public sealed class GetRecipeQuery:IRequest<Result<bool>>
    {
    }

    public sealed class GetRecipeQueryHandler : IRequestHandler<GetRecipeQuery, Result<bool>>
    {
        public Task<Result<bool>> Handle(GetRecipeQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
