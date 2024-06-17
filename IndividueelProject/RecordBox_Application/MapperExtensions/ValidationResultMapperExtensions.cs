using FluentValidation.Results;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.MapperExtensions
{
    public static class ValidationResultMapperExtensions
    {
        public static Result ToResult(this ValidationResult validationResult)
        {
            Result result = Result.SuccessResult();

            if (!validationResult.IsValid)
            {
                result = Result.FailureResult(validationResult.ToString());
            }

            return result;
        }

        public static DataResult<T?> ToDataResult<T>(this ValidationResult validationResult, T? data)
        {
            DataResult<T?> result = DataResult<T?>.SuccessResult(data);

            if (!validationResult.IsValid)
            {
                result = DataResult<T?>.FailureResult(validationResult.ToString());
            }

            return result;
        }
    }
}
