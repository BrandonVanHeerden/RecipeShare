using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.RecipeResult.Errors
{
    public interface IBaseError
    {
        public string Message { get; init; }
        public int Code { get; init; }
    }
}
