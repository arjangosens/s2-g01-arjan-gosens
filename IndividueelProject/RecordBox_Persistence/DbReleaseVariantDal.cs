using Microsoft.Data.SqlClient;
using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Application.Interfaces;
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
    public class DbReleaseVariantDal : DbDalBase, IReleaseVariantDal
    {
        public Result Create(ReleaseVariantDto releaseVariant)
        {
            Result result;
            try
            {
                OpenConnection();
                SqlCommand command = new SqlCommand("ReleaseVariant_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@ReleaseVariantId", releaseVariant.ReleaseVariantId));
                command.Parameters.Add(new SqlParameter("@ReleaseId", releaseVariant.ReleaseId));
                command.Parameters.Add(new SqlParameter("@Format", releaseVariant.Format));
                command.Parameters.Add(new SqlParameter("@ReleaseDate", releaseVariant.ReleaseDate));
                command.Parameters.Add(new SqlParameter("@Location", releaseVariant.Location));
                command.Parameters.Add(new SqlParameter("@Barcode", releaseVariant.Barcode));
                command.Parameters.Add(new SqlParameter("@Notes", releaseVariant.Notes));
                command.Parameters.Add(new SqlParameter("@Color", releaseVariant.Color));
                command.Parameters.Add(new SqlParameter("@Rpm", releaseVariant.Rpm));
                command.Parameters.Add(new SqlParameter("@Is180Gram", releaseVariant.Is180Gram));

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

        public Result Delete(Guid id)
        {
            Result result;
            try
            {
                OpenConnection();
                SqlCommand command = new SqlCommand("ReleaseVariant_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@ReleaseVariantId", id));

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

        public DataResult<ReleaseVariantDto?> GetById(Guid id)
        {
            DataResult<ReleaseVariantDto?> result;
            try
            {
                OpenConnection();
                SqlCommand command = new SqlCommand("ReleaseVariant_GetById", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@ReleaseVariantId", id));

                SqlDataReader reader = command.ExecuteReader();
                ReleaseVariantDto? releaseVariant = null;

                if (reader.HasRows)
                {
                    reader.Read();

                    ReleaseFormat format = (ReleaseFormat)reader.GetInt32("Format");
                    DateOnly releaseDate = DateOnly.FromDateTime(reader.GetDateTime("ReleaseDate"));
                    string? barcode = reader.IsDBNull("Barcode") ? null : reader.GetString("Barcode");
                    string? notes = reader.IsDBNull("Notes") ? null : reader.GetString("Notes");
                    string? color = reader.IsDBNull("Color") ? null : reader.GetString("Color");
                    int? rpm = reader.IsDBNull("Rpm") ? null : reader.GetInt32("Rpm");
                    bool? is180Gram = reader.IsDBNull("Is180Gram") ? null : reader.GetBoolean("Is180Gram");

                    releaseVariant = new ReleaseVariantDto
                    {
                        ReleaseVariantId = reader.GetGuid("ReleaseVariantId"),
                        ReleaseId = reader.GetGuid("ReleaseId"),
                        Format = format,
                        ReleaseDate = releaseDate,
                        Location = reader.GetString("Location"),
                        Barcode = barcode,
                        Notes = notes,
                        Color = color,
                        Rpm = rpm,
                        Is180Gram = is180Gram
                    };
                }

                CloseConnection();
                result = DataResult<ReleaseVariantDto?>.SuccessResult(releaseVariant);
            }
            catch (Exception ex)
            {
                result = DataResult<ReleaseVariantDto?>.FailureResult(ex.Message);
            }

            return result;
        }

        public DataResult<List<ReleaseVariantCollectionItemDto>> GetByRelease(Guid releaseId)
        {
            DataResult<List<ReleaseVariantCollectionItemDto>> result;
            try
            {
                OpenConnection();
                SqlCommand command = new SqlCommand("ReleaseVariant_GetByRelease", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@ReleaseId", releaseId));

                SqlDataReader reader = command.ExecuteReader();
                List<ReleaseVariantCollectionItemDto> releaseVariants = [];

                while (reader.Read())
                {
                    releaseVariants.Add(ExtractCollectionItemDto(reader));
                }

                CloseConnection();
                result = GetListDataResult(releaseVariants);
            }
            catch (Exception ex)
            {
                result = DataResult<List<ReleaseVariantCollectionItemDto>>.FailureResult(ex.Message);
            }

            return result;
        }

        public DataResult<List<ReleaseVariantCollectionItemDto>> GetByUser(Guid userId)
        {
            DataResult<List<ReleaseVariantCollectionItemDto>> result;
            try
            {
                OpenConnection();
                SqlCommand command = new SqlCommand("ReleaseVariant_GetByUserId", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@UserId", userId));

                SqlDataReader reader = command.ExecuteReader();
                List<ReleaseVariantCollectionItemDto> releaseVariants = [];

                while (reader.Read())
                {
                    releaseVariants.Add(ExtractCollectionItemDto(reader));
                }

                CloseConnection();
                result = GetListDataResult(releaseVariants);
            }
            catch (Exception ex)
            {
                result = DataResult<List<ReleaseVariantCollectionItemDto>>.FailureResult(ex.Message);
            }

            return result;
        }

        public Result Update(ReleaseVariantDto releaseVariant)
        {
            Result result;
            try
            {
                OpenConnection();

                SqlCommand command = new SqlCommand("ReleaseVariant_Update", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@ReleaseVariantId", releaseVariant.ReleaseVariantId));
                command.Parameters.Add(new SqlParameter("@Format", releaseVariant.Format));
                command.Parameters.Add(new SqlParameter("@ReleaseDate", releaseVariant.ReleaseDate));
                command.Parameters.Add(new SqlParameter("@Location", releaseVariant.Location));
                command.Parameters.Add(new SqlParameter("@Barcode", releaseVariant.Barcode));
                command.Parameters.Add(new SqlParameter("@Notes", releaseVariant.Notes));
                command.Parameters.Add(new SqlParameter("@Color", releaseVariant.Color));
                command.Parameters.Add(new SqlParameter("@Rpm", releaseVariant.Rpm));
                command.Parameters.Add(new SqlParameter("@Is180Gram", releaseVariant.Is180Gram));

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

        public Result AddToCollection(Guid userId, Guid releaseVariantId)
        {
            Result result;
            try
            {
                OpenConnection();
                SqlCommand command = new SqlCommand("MusicCollection_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(new SqlParameter("@UserId", userId));
                command.Parameters.Add(new SqlParameter("@ReleaseVariantId", releaseVariantId));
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

        public Result RemoveFromCollection(Guid userId, Guid releaseVariantId)
        {
            Result result;
            try
            {
                OpenConnection();
                SqlCommand command = new SqlCommand("MusicCollection_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(new SqlParameter("@UserId", userId));
                command.Parameters.Add(new SqlParameter("@ReleaseVariantId", releaseVariantId));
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

        public DataResult<bool> CheckIfInCollection(Guid userId, Guid releaseVariantId)
        {
            DataResult<bool> result;
            try
            {
                OpenConnection();
                SqlCommand command = new SqlCommand("MusicCollection_Count", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(new SqlParameter("@UserId", userId));
                command.Parameters.Add(new SqlParameter("@ReleaseVariantId", releaseVariantId));
                command.ExecuteNonQuery();

                SqlDataReader reader = command.ExecuteReader();
                reader.Read();
                int count = reader.GetInt32("Amount");

                CloseConnection();

                result = DataResult<bool>.SuccessResult(count > 0);
            }
            catch (Exception ex)
            {
                result = DataResult<bool>.FailureResult(ex.Message);
            }

            return result;
        }

        private static ReleaseVariantCollectionItemDto ExtractCollectionItemDto(SqlDataReader reader)
        {
            ReleaseFormat format = (ReleaseFormat)reader.GetInt32("Format");
            DateOnly releaseDate = DateOnly.FromDateTime(reader.GetDateTime("ReleaseDate"));

            return new ReleaseVariantCollectionItemDto
            {
                ReleaseVariantId = reader.GetGuid("ReleaseVariantId"),
                ReleaseId = reader.GetGuid("ReleaseId"),
                Format = format,
                ReleaseDate = releaseDate,
                Location = reader.GetString("Location")
            };
        }
    }
}
