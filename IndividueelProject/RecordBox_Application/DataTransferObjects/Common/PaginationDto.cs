using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.Common
{
    public record PaginationDto
    {
        public int ItemsPerPage { get; init; } = 20;
        public int PageNumber { get; init; } = 1;
    }
}
