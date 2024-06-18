using Microsoft.Data.SqlClient;
using RecordBox_Application.DataTransferObjects.Common;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseArtist;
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
    public class DbReleaseDal : DbDalBase, IReleaseDal
    {
        public Result AddArtist(ReleaseArtistCreationDto releaseArtist)
        {
            Result result;
            try
            {
                OpenConnection();

                SqlCommand command = new("ReleaseArtist_Create", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@ReleaseId", releaseArtist.ReleaseId));
                command.Parameters.Add(new SqlParameter("@ArtistId", releaseArtist.ArtistId));
                command.Parameters.Add(new SqlParameter("@IsMainArtist", releaseArtist.IsMainArtist));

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

        public Result Create(ReleaseCreationDto release)
        {
            Result result;
            try
            {
                OpenConnection();

                SqlCommand command = new("Release_Create", connection)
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

                SqlCommand command = new("Release_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@ReleaseId", id));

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

        public DataResult<int> GetAllCount(ReleaseFilterDto filterDto)
        {
            DataResult<int> result;
            try
            {
                OpenConnection();

                SqlCommand command = new("Release_GetAllCount", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AddFilterParams(command, filterDto);

                int count = (int)command.ExecuteScalar();
                CloseConnection();

                result = DataResult<int>.SuccessResult(count);
            }
            catch (Exception ex)
            {
                result = DataResult<int>.FailureResult(ex.Message);
            }

            return result;
        }

        public DataResult<List<ReleaseCollectionItemDto>> GetAll(ReleaseFilterDto filterDto, PaginationDto paginationDto)
        {
            DataResult<List<ReleaseCollectionItemDto>> result;
            try
            {
                OpenConnection();

                SqlCommand command = new("Release_GetAll", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                AddFilterParams(command, filterDto, includeSort: true);

                command.Parameters.Add(new SqlParameter("@PageNumber", paginationDto.PageNumber));
                command.Parameters.Add(new SqlParameter("@RowsPerPage", paginationDto.ItemsPerPage));

                using SqlDataReader reader = command.ExecuteReader();
                List<ReleaseCollectionItemDto> releases = [];

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ReleaseType releaseType = (ReleaseType)reader.GetInt32("ReleaseType");
                        string? imageUrl = reader.IsDBNull("ImageUrl") ? null : reader.GetString("ImageUrl");
                        DateOnly? releaseDate = reader.IsDBNull("ReleaseDate") ? null : DateOnly.FromDateTime(reader.GetDateTime("ReleaseDate"));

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

                result = GetListDataResult(releases);
            }
            catch (Exception ex)
            {
                result = DataResult<List<ReleaseCollectionItemDto>>.FailureResult(ex.Message);
            }

            return result;
        }

        public DataResult<List<ReleaseCollectionItemDto>> GetByArtist(Guid artistId, bool? isMainArtist)
        {
            DataResult<List<ReleaseCollectionItemDto>> result;
            try
            {
                OpenConnection();

                SqlCommand command = new("Release_GetByArtistId", connection)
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

                result = GetListDataResult(releases);
            }
            catch (Exception ex)
            {
                result = DataResult<List<ReleaseCollectionItemDto>>.FailureResult(ex.Message);
            }

            return result;
        }

        public DataResult<ReleaseDto?> GetById(Guid id)
        {
            DataResult<ReleaseDto?> result;
            try
            {
                OpenConnection();

                SqlCommand command = new("Release_GetById", connection)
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
                    List<string> songs = [];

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
                result = GetDataResult(release);
            }
            catch (Exception ex)
            {
                result = DataResult<ReleaseDto?>.FailureResult(ex.Message);
            }

            return result;
        }

        public Result RemoveArtist(Guid releaseId, Guid artistId)
        {
            Result result;
            try
            {
                OpenConnection();

                SqlCommand command = new("ReleaseArtist_Delete", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add(new SqlParameter("@ReleaseId", releaseId));
                command.Parameters.Add(new SqlParameter("@ArtistId", artistId));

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

        public Result Update(ReleaseDto release)
        {
            Result result;
            try
            {
                OpenConnection();

                SqlCommand command = new("Release_Update", connection)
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

                result = Result.SuccessResult();
            }
            catch (Exception ex)
            {
                result = Result.FailureResult(ex.Message);
            }

            return result;
        }

        private static void AddFilterParams(SqlCommand command, ReleaseFilterDto filterDto, bool includeSort = false)
        {
            AddSqlParameterIfExists(command, "@Name", filterDto.Name);
            AddSqlParameterIfExists(command, "@ReleaseType", filterDto.ReleaseType);
            AddSqlParameterIfExists(command, "@Genre", filterDto.Genre);
            AddSqlParameterIfExists(command, "@ArtistId", filterDto.ArtistId);

            if (includeSort)
            {
                string sortField = filterDto.SortField.ToString() ?? ReleaseSortField.Name.ToString();
                string sortOrder = filterDto.SortOrderAsc ? "ASC" : "DESC";

                command.Parameters.Add(new SqlParameter("@SortField", sortField));
                command.Parameters.Add(new SqlParameter("@SortOrder", sortOrder));
            }
        }
    }
}
