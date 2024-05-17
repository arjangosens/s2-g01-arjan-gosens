using Microsoft.Data.SqlClient;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseArtist;
using RecordBox_Application.Interfaces;
using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Persistence
{
    public class DbReleaseDal : DbDalBase, IReleaseDal
    {
        public void AddArtist(ReleaseArtistCreationDto releaseArtist)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("ReleaseArtist_Create", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ReleaseId", releaseArtist.ReleaseId));
            command.Parameters.Add(new SqlParameter("@ArtistId", releaseArtist.ArtistId));
            command.Parameters.Add(new SqlParameter("@IsMainArtist", releaseArtist.IsMainArtist));

            command.ExecuteNonQuery();

            CloseConnection();
        }

        public void Create(ReleaseCreationDto release)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Release_Create", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            string? songs = null;
            if (!String.IsNullOrEmpty(release.Songs))
            {
                songs = release.Songs;
            }

            command.Parameters.Add(new SqlParameter("@ReleaseId", release.ReleaseId));
            command.Parameters.Add(new SqlParameter("@ArtistId", release.ArtistId));
            command.Parameters.Add(new SqlParameter("@Name", release.Name));
            command.Parameters.Add(new SqlParameter("@ReleaseType", release.ReleaseType));
            command.Parameters.Add(new SqlParameter("@ImageUrl", release.ImageUrl));
            command.Parameters.Add(new SqlParameter("@Genre", release.Genre));
            command.Parameters.Add(new SqlParameter("@ReleaseDate", release.ReleaseDate));
            command.Parameters.Add(new SqlParameter("@Songs", songs));

            command.ExecuteNonQuery();

            CloseConnection();
        }

        public void Delete(Guid id)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Release_Delete", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ReleaseId", id));

            command.ExecuteNonQuery();

            CloseConnection();
        }

        public List<ReleaseCollectionItemDto> GetAll()
        {
            throw new NotImplementedException();
        }

        public List<ReleaseCollectionItemDto> GetByArtist(Guid artistId, bool? isMainArtist)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Release_GetByArtistId", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ArtistId", artistId));
            command.Parameters.Add(new SqlParameter("@IsMainArtist", isMainArtist));

            using SqlDataReader reader = command.ExecuteReader();
            List<ReleaseCollectionItemDto> releases = [];

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    ReleaseType releaseType = (ReleaseType)reader.GetInt32("ReleaseType");
                    string? imageUrl = reader.IsDBNull("ImageUrl") ? null : reader.GetString("ImageUrl");
                    DateOnly? releaseDate = reader.IsDBNull("ReleaseDate") ? null : DateOnly.FromDateTime(reader.GetDateTime("ReleaseDate"));

                    //ReleaseCollectiontemDto release = new ReleaseCollectiontemDto(reader.GetGuid("ReleaseId"), reader.GetString("Name"), releaseType)
                    ReleaseCollectionItemDto release = new()
                    {
                        ReleaseId = reader.GetGuid("ReleaseId"),
                        Name = reader.GetString("Name"),
                        ReleaseType = releaseType,
                        ImageUrl = imageUrl,
                        ReleaseDate = releaseDate
                    };

                    releases.Add(release);
                }
            }

            CloseConnection();

            return releases;
        }

        public ReleaseDto? GetById(Guid id)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Release_GetById", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ReleaseId", id));

            using SqlDataReader reader = command.ExecuteReader();
            ReleaseDto? release = null;

            if (reader.HasRows)
            {
                reader.Read();

                ReleaseType releaseType = (ReleaseType)reader.GetInt32("ReleaseType");
                string? imageUrl = reader.IsDBNull("ImageUrl") ? null : reader.GetString("ImageUrl");
                string? genre = reader.IsDBNull("Genre") ? null : reader.GetString("Genre");
                DateOnly? releaseDate = reader.IsDBNull("ReleaseDate") ? null : DateOnly.FromDateTime(reader.GetDateTime("ReleaseDate"));
                List<string> songs = new List<string>();

                if (!reader.IsDBNull("Songs"))
                {
                    songs = reader.GetString("Songs").Split('\n').ToList();
                }

                release = new()
                {
                    ReleaseId = reader.GetGuid("ReleaseId"),
                    Name = reader.GetString("Name"),
                    ReleaseType = releaseType,
                    ImageUrl = imageUrl,
                    Genre = genre,
                    ReleaseDate = releaseDate,
                    Songs = songs
                };
            }

            CloseConnection();

            return release;
        }

        public void RemoveArtist(Guid releaseId, Guid artistId)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("ReleaseArtist_Delete", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ReleaseId", releaseId));
            command.Parameters.Add(new SqlParameter("@ArtistId", artistId));

            command.ExecuteNonQuery();

            CloseConnection();
        }

        public void Update(ReleaseDto release)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Release_Update", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            string? songs = null;
            if (release.Songs.Count > 0)
            {
                songs = string.Join("\n", release.Songs);
            }

            command.Parameters.Add(new SqlParameter("@ReleaseId", release.ReleaseId));
            command.Parameters.Add(new SqlParameter("@Name", release.Name));
            command.Parameters.Add(new SqlParameter("@ReleaseType", release.ReleaseType));
            command.Parameters.Add(new SqlParameter("@ImageUrl", release.ImageUrl));
            command.Parameters.Add(new SqlParameter("@Genre", release.Genre));
            command.Parameters.Add(new SqlParameter("@ReleaseDate", release.ReleaseDate));
            command.Parameters.Add(new SqlParameter("@Songs", songs));

            command.ExecuteNonQuery();

            CloseConnection();
        }
    }
}
