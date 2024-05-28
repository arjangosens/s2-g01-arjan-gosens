using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain.Entities
{
    public class Result
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }

        public static Result SuccessResult()
        {
            return new Result { Success = true};
        }

        public static Result FailureResult(string errorMessage)
        {
            return new Result { Success = false, ErrorMessage = errorMessage };
        }
    }
}
