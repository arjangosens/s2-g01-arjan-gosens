using RecordBox_Application.DataTransferObjects.User;
using RecordBox_Application.Interfaces;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Services
{
    public class UserService
    {
        private readonly IUserDal _userDal;

        public UserService(IUserDal userDal)
        {
            _userDal = userDal;
        }

        public void Register(User user)
        {
            _userDal.Create(user);
        }
    }
}
