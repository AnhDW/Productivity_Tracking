using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;
using WebApplicationBL.Client.Utility;

namespace WebApplicationBL.Client.Services
{
    public class ClusterService : IClusterService
    {
        private readonly IBaseService _baseService;

        public ClusterService(IBaseService baseService)
        {
            _baseService = baseService;
        }

        public async Task<ResponseDto?> Add(ClusterDto clusterDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.POST,
                Url = $"{SD.UrlAPIBase}/api/clusters",
                Data = clusterDto
            }, false);
        }

        public async Task<ResponseDto?> Delete(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.DELETE,
                Url = $"{SD.UrlAPIBase}/api/clusters/{id}",
            }, false);
        }

        public async Task<ResponseDto?> Get(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                Url = $"{SD.UrlAPIBase}/api/clusters/{id}",
            }, false);
        }

        public async Task<ResponseDto?> GetAll(int pageNumber, int lineId)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                Url = $"{SD.UrlAPIBase}/api/Clusters?LineId={lineId}&PageNumber={pageNumber}&PageSize=10",
            }, false);
        }

        public Task<ResponseDto?> GetByLightBox(string deviceIp)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseDto?> GetClusters()
        {
            throw new NotImplementedException();
        }

        public Task<ResponseDto?> GetClusters(int lineId)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseDto?> GetLastCluster(int lineId)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseDto?> Update(ClusterDto clusterDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.PUT,
                Url = $"{SD.UrlAPIBase}/api/clusters",
                Data = clusterDto
            }, false);
        }
    }
}
