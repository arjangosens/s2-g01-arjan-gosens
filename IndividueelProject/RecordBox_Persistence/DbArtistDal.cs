using Microsoft.Data.SqlClient;
using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.Interfaces;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace RecordBox_Persistence
{
    public class DbArtistDal : DbDalBase, IArtistDal
    {
        public void Create(ArtistDTO artist)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Artist_Create", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ArtistId", artist.ArtistId));
            command.Parameters.Add(new SqlParameter("@Name", artist.Name));
            command.Parameters.Add(new SqlParameter("@Description", artist.Description));
            command.Parameters.Add(new SqlParameter("@ImageUrl", artist.ImageUrl));

            command.ExecuteNonQuery();

            CloseConnection();
        }

        public void Delete(Guid id)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Artist_Delete", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ArtistId", id));

            command.ExecuteNonQuery();

            CloseConnection();
        }

        public List<ArtistDTO> GetAll()
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Artist_GetAll", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            using SqlDataReader reader = command.ExecuteReader();
            List<ArtistDTO> artists = new List<ArtistDTO>();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    Guid artistId = reader.GetGuid("ArtistId");
                    string name = reader.GetString("Name");
                    string? description = reader.IsDBNull("Description") ? null : reader.GetString("Description");
                    string? imageUrl = reader.IsDBNull("ImageUrl") ? null : reader.GetString("ImageUrl");
                    ArtistDTO artist = new ArtistDTO(reader.GetGuid("ArtistId"), reader.GetString("Name"), description, imageUrl);
                    artists.Add(artist);
                }
            }

            CloseConnection();

            return artists;
        }

        public ArtistDTO? GetById(Guid id)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Artist_GetById", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ArtistId", id));

            using SqlDataReader reader = command.ExecuteReader();
            ArtistDTO artistDTO = null;

            if (reader.HasRows)
            {
                reader.Read();
                string? description = reader.IsDBNull("Description") ? null : reader.GetString("Description");
                string? imageUrl = reader.IsDBNull("ImageUrl") ? null : reader.GetString("ImageUrl");
                artistDTO = new ArtistDTO(reader.GetGuid("ArtistId"), reader.GetString("Name"), description, imageUrl);
            }

            CloseConnection();

            return artistDTO;
        }

        public List<ArtistDTO> GetByRelease(Guid releaseId, bool? isMainArtist)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Artist_GetByReleaseId", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ReleaseId", releaseId));
            command.Parameters.Add(new SqlParameter("@IsMainArtist", isMainArtist));

            using SqlDataReader reader = command.ExecuteReader();
            List<ArtistDTO> artists = new List<ArtistDTO>();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    Guid artistId = reader.GetGuid("ArtistId");
                    string name = reader.GetString("Name");
                    string? description = reader.IsDBNull("Description") ? null : reader.GetString("Description");
                    string? imageUrl = reader.IsDBNull("ImageUrl") ? null : reader.GetString("ImageUrl");
                    ArtistDTO artist = new ArtistDTO(reader.GetGuid("ArtistId"), reader.GetString("Name"), description, imageUrl);
                    artists.Add(artist);
                }
            }

            CloseConnection();

            return artists;
        }

        public void Update(ArtistDTO artist)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Artist_Update", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ArtistId", artist.ArtistId));
            command.Parameters.Add(new SqlParameter("@Name", artist.Name));
            command.Parameters.Add(new SqlParameter("@Description", artist.Description));
            command.Parameters.Add(new SqlParameter("@ImageUrl", artist.ImageUrl));

            command.ExecuteNonQuery();

            CloseConnection();
        }
    }
}
