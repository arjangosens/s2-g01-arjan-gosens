using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain.Entities
{
    public class DataResult<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string? ErrorMessage { get; set; }

        public bool IsSuccessWithData()
        {
            return Success && !ReferenceEquals(Data, default(T));
        }

        public static DataResult<T> SuccessResult(T data)
        {
            return new DataResult<T> { Success = true, Data = data };
        }

        public static DataResult<T> FailureResult(string errorMessage)
        {
            return new DataResult<T> { Success = false, ErrorMessage = errorMessage };
        }
    }
}
