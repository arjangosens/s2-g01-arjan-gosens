using Microsoft.Data.SqlClient;
using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Application.Interfaces;
using RecordBox_Domain.Entities;
using System.Data;
using System.Text;

namespace RecordBox_Persistence
{
    public class DbReleaseVariantImageDal : DbDalBase, IReleaseVariantImageDal
    {
        public Result Create(ReleaseVariantImageCreationDto releaseVariantImage)
        {
            Result result;
            try
            {
                OpenConnection();
                SqlCommand command = new("RVImage_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@RVImageId", releaseVariantImage.RvImageId));
                command.Parameters.Add(new SqlParameter("@ReleaseVariantId", releaseVariantImage.ReleaseVariantId));
                command.Parameters.Add(new SqlParameter("@Name", releaseVariantImage.Name));
                command.Parameters.Add(new SqlParameter("@IsThumbnail", releaseVariantImage.IsThumbnail));
                command.Parameters.Add(new SqlParameter("@Data", releaseVariantImage.Data));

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
                SqlCommand command = new("RVImage_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@RVImageId", id));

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

        public DataResult<List<ReleaseVariantImageInfoDto>> GetByReleaseVariantId(Guid releaseVariantId, bool thumbnailOnly = false)
        {
            DataResult<List<ReleaseVariantImageInfoDto>> result;
            try
            {
                OpenConnection();
                SqlCommand command = new("RVImage_GetByReleaseVariantId", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@ReleaseVariantId", releaseVariantId));
                command.Parameters.Add(new SqlParameter("@ThumbnailOnly", thumbnailOnly));
                command.ExecuteNonQuery();

                using SqlDataReader reader = command.ExecuteReader();
                List<ReleaseVariantImageInfoDto> rvImages = [];

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ReleaseVariantImageInfoDto rvImage = new()
                        {
                            RvImageId = reader.GetGuid("RVImageId"),
                            ReleaseVariantId = reader.GetGuid("ReleaseVariantId"),
                            Name = reader.GetString("Name"),
                            IsThumbnail = reader.GetBoolean("IsThumbnail"),
                        };

                        rvImages.Add(rvImage);
                    }
                }

                CloseConnection();
                result = DataResult<List<ReleaseVariantImageInfoDto>>.SuccessResult(rvImages);
            }
            catch (Exception ex)
            {
                result = DataResult<List<ReleaseVariantImageInfoDto>>.FailureResult(ex.Message);
            }

            return result;
        }

        public DataResult<byte[]?> GetImageData(Guid id)
        {
            DataResult<byte[]?> result;
            try
            {
                OpenConnection();
                SqlCommand command = new("RVImage_GetDataById", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@RVImageId", id));
                command.ExecuteNonQuery();

                using SqlDataReader reader = command.ExecuteReader();
                byte[]? data = null;

                if (reader.HasRows)
                {
                    reader.Read();
                    data = reader.IsDBNull("Data") ? [] : reader.GetFieldValue<byte[]>("Data");
                }

                CloseConnection();
                result = DataResult<byte[]?>.SuccessResult(data);
            }
            catch (Exception ex)
            {
                result = DataResult<byte[]?>.FailureResult(ex.Message);
            }
            return result;
        }

        public DataResult<ReleaseVariantImageInfoDto?> GetInfoById(Guid id)
        {
            DataResult<ReleaseVariantImageInfoDto?> result;
            try
            {
                OpenConnection();
                SqlCommand command = new("RVImage_GetById", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@RVImageId", id));
                command.ExecuteNonQuery();

                using SqlDataReader reader = command.ExecuteReader();
                ReleaseVariantImageInfoDto? rvImage = null;

                if (reader.HasRows)
                {
                    reader.Read();
                    rvImage = new()
                    {
                        RvImageId = reader.GetGuid("RVImageId"),
                        ReleaseVariantId = reader.GetGuid("ReleaseVariantId"),
                        Name = reader.GetString("Name"),
                        IsThumbnail = reader.GetBoolean("IsThumbnail"),
                    };
                }

                CloseConnection();
                result = DataResult<ReleaseVariantImageInfoDto?>.SuccessResult(rvImage);
            }
            catch (Exception ex)
            {
                result = DataResult<ReleaseVariantImageInfoDto?>.FailureResult(ex.Message);
            }
            return result;
        }

        public Result Update(ReleaseVariantImageUpdateDto releaseVariantImage)
        {
            Result result;
            try
            {
                OpenConnection();
                SqlCommand command = new("RVImage_Update", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@RVImageId", releaseVariantImage.RvImageId));
                command.Parameters.Add(new SqlParameter("@Name", releaseVariantImage.Name));
                command.Parameters.Add(new SqlParameter("@IsThumbnail", releaseVariantImage.IsThumbnail));
                command.Parameters.Add(new SqlParameter("@Data", releaseVariantImage.Data));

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
    }
}