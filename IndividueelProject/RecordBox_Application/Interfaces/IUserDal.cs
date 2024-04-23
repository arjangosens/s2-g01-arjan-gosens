using RecordBox_Application.DataTransferObjects.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Interfaces
{
    public interface IUserDal
    {
        UserDto? GetById(Guid id);
        void Create(UserCreationDto user);
        UserDto? GetByLogin(LoginDto loginDto);
    }
}
