using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.RecipeResult.Errors
{
    public class BaseErrors : IBaseError
    {
        public BaseErrors(string message, int code)
        {
            Message = message;
            Code = code;
        }
        public string Message { get; init; }
        public int Code { get; init; }
    }
}
