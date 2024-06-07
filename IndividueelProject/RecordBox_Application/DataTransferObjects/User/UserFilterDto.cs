using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.User
{
    public record UserFilterDto
    {
        public string? Name { get; init; }
        public string? Email { get; init; }
        public Role? Role { get; init; }
    }
}
