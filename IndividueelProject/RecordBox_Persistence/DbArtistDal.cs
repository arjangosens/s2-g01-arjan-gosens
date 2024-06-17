using Microsoft.Data.SqlClient;
using RecordBox_Application.DataTransferObjects.Artist;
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
using System.Xml;

namespace RecordBox_Persistence
{
    public class DbArtistDal : DbDalBase, IArtistDal
    {
        public Result Create(ArtistDto artist)
        {
            Result result;
            try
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

                SqlCommand command = new SqlCommand("Artist_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@ArtistId", id));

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

        public DataResult<List<ArtistDto>> GetAll(ArtistFilterDto filterDto)
        {
            DataResult<List<ArtistDto>> result;
            try
            {
                OpenConnection();

                SqlCommand command = new SqlCommand("Artist_GetAll", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                string sortField = filterDto.SortField.ToString() ?? ArtistSortField.Name.ToString();
                string sortOrder = filterDto.SortOrderAsc ? "ASC" : "DESC";

                AddSqlParameterIfExists(command, "@Name", filterDto.Name);
                AddSqlParameterIfExists(command, "@SortField", sortField);
                AddSqlParameterIfExists(command, "@SortOrder", sortOrder);

                using SqlDataReader reader = command.ExecuteReader();
                List<ArtistDto> artists = [];

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        artists.Add(ExtractArtistDto(reader));
                    }
                }

                CloseConnection();

                result = GetListDataResult(artists);
            }

            catch (Exception ex)
            {
                result = DataResult<List<ArtistDto>>.FailureResult(ex.Message);
            }

            return result;
        }

        public DataResult<ArtistDto?> GetById(Guid id)
        {
            DataResult<ArtistDto?> result;
            try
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
                    artistDTO = ExtractArtistDto(reader);
                }

                CloseConnection();

                result = GetDataResult(artistDTO);
            }

            catch (Exception ex)
            {
                result = DataResult<ArtistDto?>.FailureResult(ex.Message);
            }

            return result;
        }

        public DataResult<List<ArtistDto>> GetByRelease(Guid releaseId, bool? isMainArtist)
        {
            DataResult<List<ArtistDto>> result;
            try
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
                        artists.Add(ExtractArtistDto(reader));
                    }
                }

                CloseConnection();

                result = GetListDataResult(artists);

            } catch (Exception ex)
            {
                result = DataResult<List<ArtistDto>>.FailureResult(ex.Message);
            }

            return result;
        }

        public Result Update(ArtistDto artist)
        {
            Result result;

            try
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

                result = Result.SuccessResult();

            } catch (Exception ex)
            {
                   result = Result.FailureResult(ex.Message);
            }

            return result;
        }

        private static ArtistDto ExtractArtistDto(SqlDataReader reader)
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

            return artist;
        }
    }
}
