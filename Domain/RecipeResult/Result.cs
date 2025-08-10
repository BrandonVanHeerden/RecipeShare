using Domain.RecipeResult.Errors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.RecipeResult
{
    public class Result<T>
    {
        private Result(T value)
        {
            Value = value;
            IsSuccess = true;
            Error = null;
        }
        private Result(IBaseError error)
        {
            IsSuccess = false;
            Error = error;
            Value = default;
        }

        public bool IsSuccess { get; set; }
        public T? Value { get; set; }

        public IBaseError? Error { get; set; }

        public static Result<T> Success(T value)
        {
            return new Result<T>(value);
        }

        public static Result<T> Failure(IBaseError error)
        {
            return new Result<T>(error);
        }

        public static Result<T> InternalFailure(string message, int code)
        {
            var error = new BaseErrors(message, code);
            return new Result<T>(error);
        }

        public static Result<BaseErrors> ValidationError(string validationError)
        {
            return new Result<BaseErrors>(new BaseErrors(validationError, 400));
        }
    }
   
}
