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
        List<UserCollectionItemDto> GetAll(UserFilterDto? userFilter = null);
        UserDto? GetById(Guid id, bool includePassword = false);
        UserDto? GetByEmail(string email, bool includePassword = false);
        void Create(UserCreationDto user);

        void Update(UpdateUserDto user);
    }
}
