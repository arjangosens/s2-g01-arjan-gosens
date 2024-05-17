using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Utilities
{
    public static class RoleUtils
    {
        public static string GetName(Role role)
        {
            return nameof(role);
        }

        public static string GetName(IEnumerable<Role> roles)
        {
            return string.Join(", ", roles.Select(r => GetName(r)));
        }
    }
}
