using RecordBox_Application.DataTransferObjects.User;
using RecordBox_Domain.Entities;

namespace RecordBox_Application.Interfaces
{
    public interface IUserDal
    {
        DataResult<List<UserCollectionItemDto>> GetAll(UserFilterDto? userFilter = null);
        DataResult<UserDto?> GetById(Guid id, bool includePassword = false);
        DataResult<UserDto?> GetByEmail(string email, bool includePassword = false);
        Result Create(UserCreationDto user);
        Result Update(UpdateUserDto user);
    }
}
