using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain.Enums
{
    public static class ErrorMessage
    {
        public const string GenericError = "Something went wrong";
        public const string NotFound = "Not found";
        public const string NoLoggedInUser = "Could not find logged in user information";
    }
}