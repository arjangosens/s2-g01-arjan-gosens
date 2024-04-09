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
        public void Create(ArtistDto artist)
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

        public List<ArtistDto> GetAll()
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Artist_GetAll", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            using SqlDataReader reader = command.ExecuteReader();
            List<ArtistDto> artists = new List<ArtistDto>();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    Guid artistId = reader.GetGuid("ArtistId");
                    string name = reader.GetString("Name");
                    string? description = reader.IsDBNull("Description") ? null : reader.GetString("Description");
                    string? imageUrl = reader.IsDBNull("ImageUrl") ? null : reader.GetString("ImageUrl");
                    ArtistDto artist = new()
                    {
                        ArtistId = artistId,
                        Name = name,
                        Description = description,
                        ImageUrl = imageUrl
                    };

                    artists.Add(artist);
                }
            }

            CloseConnection();

            return artists;
        }

        public ArtistDto? GetById(Guid id)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Artist_GetById", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ArtistId", id));

            using SqlDataReader reader = command.ExecuteReader();
            ArtistDto? artistDTO = null;

            if (reader.HasRows)
            {
                reader.Read();
                string? description = reader.IsDBNull("Description") ? null : reader.GetString("Description");
                string? imageUrl = reader.IsDBNull("ImageUrl") ? null : reader.GetString("ImageUrl");
                artistDTO = new ArtistDto()
                {
                    ArtistId = reader.GetGuid("ArtistId"),
                    Name = reader.GetString("Name"),
                    Description = description,
                    ImageUrl = imageUrl
                };
            }

            CloseConnection();

            return artistDTO;
        }

        public List<ArtistDto> GetByRelease(Guid releaseId, bool? isMainArtist)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Artist_GetByReleaseId", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ReleaseId", releaseId));
            command.Parameters.Add(new SqlParameter("@IsMainArtist", isMainArtist));

            using SqlDataReader reader = command.ExecuteReader();
            List<ArtistDto> artists = new List<ArtistDto>();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    Guid artistId = reader.GetGuid("ArtistId");
                    string name = reader.GetString("Name");
                    string? description = reader.IsDBNull("Description") ? null : reader.GetString("Description");
                    string? imageUrl = reader.IsDBNull("ImageUrl") ? null : reader.GetString("ImageUrl");
                    ArtistDto artist = new()
                    {
                        ArtistId = artistId,
                        Name = name,
                        Description = description,
                        ImageUrl = imageUrl
                    };
                    artists.Add(artist);
                }
            }

            CloseConnection();

            return artists;
        }

        public void Update(ArtistDto artist)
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
