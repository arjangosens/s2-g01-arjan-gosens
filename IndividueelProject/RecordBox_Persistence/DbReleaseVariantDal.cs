using Microsoft.Data.SqlClient;
using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Application.Interfaces;
using RecordBox_Domain;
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
        public void Create(ReleaseVariantDto releaseVariant)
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
        }

        public void Delete(Guid id)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("ReleaseVariant_Delete", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@ReleaseVariantId", id));

            command.ExecuteNonQuery();

            CloseConnection();
        }

        public ReleaseVariantDto? GetById(Guid id)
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

            return releaseVariant;
        }

        public List<ReleaseVariantCollectionItemDto> GetByRelease(Guid releaseId)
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
                ReleaseFormat format = (ReleaseFormat)reader.GetInt32("Format");
                DateOnly releaseDate = DateOnly.FromDateTime(reader.GetDateTime("ReleaseDate"));

                ReleaseVariantCollectionItemDto releaseVariant = new()
                {
                    ReleaseVariantId = reader.GetGuid("ReleaseVariantId"),
                    ReleaseId = reader.GetGuid("ReleaseId"),
                    Format = format,
                    ReleaseDate = releaseDate,
                    Location = reader.GetString("Location")
                };

                releaseVariants.Add(releaseVariant);
            }

            CloseConnection();

            return releaseVariants;
        }

        public List<ReleaseVariantCollectionItemDto> GetByUser(Guid userId)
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
                ReleaseFormat format = (ReleaseFormat)reader.GetInt32("Format");
                DateOnly releaseDate = DateOnly.FromDateTime(reader.GetDateTime("ReleaseDate"));

                ReleaseVariantCollectionItemDto releaseVariant = new()
                {
                    ReleaseVariantId = reader.GetGuid("ReleaseVariantId"),
                    ReleaseId = reader.GetGuid("ReleaseId"),
                    Format = format,
                    ReleaseDate = releaseDate,
                    Location = reader.GetString("Location")
                };

                releaseVariants.Add(releaseVariant);
            }

            CloseConnection();

            return releaseVariants;
        }

        public void Update(ReleaseVariantDto releaseVariant)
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
        }
    }
}
