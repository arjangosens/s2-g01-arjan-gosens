using Microsoft.Data.SqlClient;
using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.User;
using RecordBox_Application.Interfaces;
using RecordBox_Domain;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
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
        public Result Create(UserCreationDto user)
        {
            Result result;
            try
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

                result = Result.SuccessResult();
            }
            catch (Exception ex)
            {
                result = Result.FailureResult(ex.Message);
                return result;
            }

            return result;
        }

        public DataResult<List<UserCollectionItemDto>> GetAll(UserFilterDto? userFilter = null)
        {
            DataResult<List<UserCollectionItemDto>> result;
            try
            {
                OpenConnection();

                SqlCommand command = new("User_GetAll", connection)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };

                AddSqlParameterIfExists(command, "@Name", userFilter?.Name);
                AddSqlParameterIfExists(command, "@Email", userFilter?.Email);
                AddSqlParameterIfExists(command, "@Role", userFilter?.Role);

                using SqlDataReader reader = command.ExecuteReader();
                List<UserCollectionItemDto> userDtos = [];
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        userDtos.Add(ExtractUserCollectionItemDto(reader));
                    }
                }

                CloseConnection();

                result = GetListDataResult(userDtos);
            }
            catch (Exception ex)
            {
                result = DataResult<List<UserCollectionItemDto>>.FailureResult(ex.Message);
                return result;
            }

            return result;
        }

        public DataResult<UserDto?> GetByEmail(string email, bool includePassword = false)
        {
            DataResult<UserDto?> result;
            try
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
                    userDto = ExtractUserDto(reader, includePassword);
                }

                CloseConnection();

                if (userDto != null)
                {
                    result = DataResult<UserDto?>.SuccessResult(userDto);
                }
                else
                {
                    result = DataResult<UserDto?>.FailureResult("User not found");
                }
            }
            catch (Exception ex)
            {
                result = DataResult<UserDto?>.FailureResult(ex.Message);
                return result;
            }
            return result;
        }

        public DataResult<UserDto?> GetById(Guid id, bool includePassword = false)
        {
            DataResult<UserDto?> result;
            try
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
                    userDto = ExtractUserDto(reader, includePassword);
                }

                CloseConnection();

                if (userDto != null)
                {
                    result = DataResult<UserDto?>.SuccessResult(userDto);
                }
                else
                {
                    result = DataResult<UserDto?>.FailureResult("User not found");
                }
            }
            catch (Exception ex)
            {
                result = DataResult<UserDto?>.FailureResult(ex.Message);
            }
            return result;
        }

        public Result Update(UpdateUserDto user)
        {
            Result result;
            try
            {
                OpenConnection();
                SqlCommand command = new("User_Update", connection)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@UserId", user.UserId));
                command.Parameters.Add(new SqlParameter("@FirstName", user.FirstName));
                command.Parameters.Add(new SqlParameter("@LastName", user.LastName));
                command.Parameters.Add(new SqlParameter("@Email", user.Email));
                command.Parameters.Add(new SqlParameter("@Role", user.Role));
                command.Parameters.Add(new SqlParameter("@Password", user.Password));

                command.ExecuteNonQuery();

                CloseConnection();

                result = Result.SuccessResult();
            }
            catch (Exception ex)
            {
                result = Result.FailureResult(ex.Message);
            }

            return result;
        }

        private static UserDto ExtractUserDto(SqlDataReader reader, bool includePassword)
        {
            string? password = null;

            if (includePassword)
            {
                password = reader.GetString("Password");
            }

            return new UserDto()
            {
                UserId = reader.GetGuid("UserId"),
                FirstName = reader.GetString("FirstName"),
                LastName = reader.GetString("LastName"),
                Email = reader.GetString("Email"),
                Password = password,
                Role = (Role)reader.GetInt32("Role")
            };
        }

        private static UserCollectionItemDto ExtractUserCollectionItemDto(SqlDataReader reader)
        {
            return new UserCollectionItemDto()
            {
                UserId = reader.GetGuid("UserId"),
                FirstName = reader.GetString("FirstName"),
                LastName = reader.GetString("LastName"),
                Email = reader.GetString("Email"),
                Role = (Role)reader.GetInt32("Role")
            };
        }

        private static void AddSqlParameterIfExists(SqlCommand command, string parameterName, object? value)
        {
            if (value != null && value.ToString() != "")
            {
                command.Parameters.Add(new SqlParameter(parameterName, value));
            }
        }
    }
}
