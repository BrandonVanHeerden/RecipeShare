using Domain.RecipeResult;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries
{

    public sealed class GetRecipeByIdQuery : IRequest<Result<bool>>
    {
        public int Id { get; set; }
        public GetRecipeByIdQuery(int id)
        {
            Id = id;
        }
    }

    public sealed class GetRecipeByIdQueryHandler : IRequestHandler<GetRecipeByIdQuery, Result<bool>>
    {
        public Task<Result<bool>> Handle(GetRecipeByIdQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
   
}
