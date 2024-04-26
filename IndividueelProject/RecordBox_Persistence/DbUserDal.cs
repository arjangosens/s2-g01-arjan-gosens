using Microsoft.Data.SqlClient;
using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.User;
using RecordBox_Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Persistence
{
    public class DbUserDal : DbDalBase, IUserDal
    {
        public void Create(UserCreationDto user)
        {
            OpenConnection();

            SqlCommand command = new("User_Create", connection)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@FirstName", user.FirstName));
            command.Parameters.Add(new SqlParameter("@LastName", user.LastName));
            command.Parameters.Add(new SqlParameter("@Email", user.Email));
            command.Parameters.Add(new SqlParameter("@Password", user.Password));

            command.ExecuteNonQuery();

            CloseConnection();
        }

        public UserDto? GetByEmail(string email, bool includePassword = false)
        {
            OpenConnection();

            SqlCommand command = new("User_GetByEmail", connection)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@Email", email));
            command.Parameters.Add(new SqlParameter("@IncludePassword", includePassword));

            using SqlDataReader reader = command.ExecuteReader();
            UserDto? userDto = null;

            if (reader.HasRows)
            {
                reader.Read();
                string? password = null;

                if (includePassword)
                {
                    password = reader.GetString("Password");
                }

                userDto = new UserDto()
                {
                    UserId = reader.GetGuid("UserId"),
                    FirstName = reader.GetString("FirstName"),
                    LastName = reader.GetString("LastName"),
                    Email = reader.GetString("Email"),
                    Password = password
                };
            }

            CloseConnection();
            return userDto;
        }

        public UserDto? GetById(Guid id, bool includePassword = false)
        {
            OpenConnection();

            SqlCommand command = new("User_GetById", connection)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@UserId", id));
            command.Parameters.Add(new SqlParameter("@IncludePassword", includePassword));

            using SqlDataReader reader = command.ExecuteReader();
            UserDto? userDto = null;

            if (reader.HasRows)
            {
                reader.Read();
                string? password = null;

                if (includePassword)
                {
                    password = reader.GetString("Password");
                }

                userDto = new UserDto()
                {
                    UserId = reader.GetGuid("UserId"),
                    FirstName = reader.GetString("FirstName"),
                    LastName = reader.GetString("LastName"),
                    Email = reader.GetString("Email"),
                    Password = password
                };
            }

            CloseConnection();
            return userDto;
        }
    }
}
