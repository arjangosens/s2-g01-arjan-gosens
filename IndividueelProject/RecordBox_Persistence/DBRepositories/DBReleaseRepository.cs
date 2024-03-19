using Microsoft.Data.SqlClient;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseArtist;
using RecordBox_Application.Interfaces;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Persistence.DBRepositories
{
    public class DBReleaseRepository : DBRepositoryBase, IReleaseRepository
    {
        public void AddArtist(ReleaseArtistCreationDTO releaseArtist)
        {
            throw new NotImplementedException();
        }

        public void Create(ReleaseCreationDTO release)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Release_Create", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ReleaseId", release.ReleaseId));
            command.Parameters.Add(new SqlParameter("@ArtistId", release.ArtistId));
            command.Parameters.Add(new SqlParameter("@Name", release.Name));
            command.Parameters.Add(new SqlParameter("@ReleaseType", release.ReleaseType));
            command.Parameters.Add(new SqlParameter("@ImageUrl", release.ImageUrl));
            command.Parameters.Add(new SqlParameter("@Genre", release.Genre));
            command.Parameters.Add(new SqlParameter("@ReleaseDate", release.ReleaseDate));

            command.ExecuteNonQuery();

            CloseConnection();
        }

        public void Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public List<ReleaseCollectiontemDTO> GetAll()
        {
            throw new NotImplementedException();
        }

        public List<ReleaseCollectiontemDTO> GetByArtist(Guid artistId, bool? isMainArtist)
        {
            OpenConnection();

            SqlCommand command = new SqlCommand("Release_GetByArtistId", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ArtistId", artistId));
            command.Parameters.Add(new SqlParameter("@IsMainArtist", isMainArtist));

            using SqlDataReader reader = command.ExecuteReader();
            List<ReleaseCollectiontemDTO> releases = new List<ReleaseCollectiontemDTO>();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    ReleaseType releaseType = (ReleaseType)reader.GetInt32("ReleaseType");
                    string? imageUrl = (reader.IsDBNull("ImageUrl") ? null : reader.GetString("ImageUrl"));
                    DateOnly? releaseDate = (reader.IsDBNull("ReleaseDate") ? null : DateOnly.FromDateTime(reader.GetDateTime("ReleaseDate")));

                    ReleaseCollectiontemDTO release = new ReleaseCollectiontemDTO(reader.GetGuid("ReleaseId"), reader.GetString("Name"), releaseType)
                    {
                        ImageUrl = imageUrl,
                        ReleaseDate = releaseDate
                    };

                    releases.Add(release);
                }
            }

            CloseConnection();

            return releases;
        }

        public ReleaseDTO? GetById(Guid id)
        {
            throw new NotImplementedException();
        }

        public void RemoveArtist(Guid releaseId, Guid artistId)
        {
            throw new NotImplementedException();
        }

        public void Update(ReleaseDTO release)
        {
            throw new NotImplementedException();
        }
    }
}
