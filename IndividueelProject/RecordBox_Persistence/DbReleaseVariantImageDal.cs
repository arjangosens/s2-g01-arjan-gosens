using Microsoft.Data.SqlClient;
using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Application.Interfaces;
using System.Data;
using System.Text;

namespace RecordBox_Persistence
{
    public class DbReleaseVariantImageDal : DbDalBase, IReleaseVariantImageDal
    {
        public void Create(ReleaseVariantImageCreationDto releaseVariantImage)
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
        }

        public void Delete(Guid id)
        {
            OpenConnection();
            SqlCommand command = new("RVImage_Delete", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RVImageId", id));

            command.ExecuteNonQuery();
            CloseConnection();
        }

        public List<ReleaseVariantImageInfoDto> GetByReleaseVariantId(Guid releaseVariantId, bool thumbnailOnly = false)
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
            return rvImages;
        }

        public byte[]? GetImageData(Guid id)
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
            return data;
        }

        public ReleaseVariantImageInfoDto? GetInfoById(Guid id)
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
            return rvImage;
        }

        public void Update(ReleaseVariantImageUpdateDto releaseVariantImage)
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
        }
    }
}
