using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.Interfaces;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Tests.Mocks
{
    public class MockArtistDal : IArtistDal
    {
        private readonly Dictionary<string, object> _results;
        private readonly Dictionary<string, object> _parameters;
        private readonly Dictionary<string, bool> _isCalled;

        public MockArtistDal()
        {
            _results = new Dictionary<string, object>();
            _parameters = new Dictionary<string, object>();
            _isCalled = new Dictionary<string, bool>();
        }

        public object GetParameters(string methodName)
        {
            return _parameters[methodName];
        }

        public void SetResult(string methodName, object result)
        {
            _results[methodName] = result;
        }

        public bool IsCalled(string methodName)
        {
            return _isCalled.ContainsKey(methodName) && _isCalled[methodName];
        }

        public Result Create(ArtistDto artist)
        {
            _isCalled[nameof(Create)] = true;
            _parameters[nameof(Create)] = artist;
            return (Result)_results[nameof(Create)];
        }

        public Result Delete(Guid id)
        {
            _isCalled[nameof(Delete)] = true;
            _parameters[nameof(Delete)] = id;
            return (Result)_results[nameof(Delete)];
        }

        public DataResult<ArtistDto?> GetById(Guid id)
        {
            _isCalled[nameof(GetById)] = true;
            _parameters[nameof(GetById)] = id;
            return (DataResult<ArtistDto?>)_results[nameof(GetById)];
        }

        public DataResult<List<ArtistDto>> GetByRelease(Guid releaseId, bool? isMainArtist)
        {
            _isCalled[nameof(GetByRelease)] = true;
            _parameters[nameof(GetByRelease)] = new { releaseId, isMainArtist };
            return (DataResult<List<ArtistDto>>)_results[nameof(GetByRelease)];
        }

        public Result Update(ArtistDto artist)
        {
            _isCalled[nameof(Update)] = true;
            _parameters[nameof(Update)] = artist;
            return (Result)_results[nameof(Update)];
        }

        public DataResult<List<ArtistDto>> GetAll(ArtistFilterDto filterDto)
        {
            _isCalled[nameof(GetAll)] = true;
            _parameters[nameof(GetAll)] = filterDto;
            return (DataResult<List<ArtistDto>>)_results[nameof(GetAll)];
        }
    }
}