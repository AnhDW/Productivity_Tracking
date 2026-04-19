using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;
using WebApplicationBL.Client.Utility;

namespace WebApplicationBL.Client.Services
{
    public class ClusterDiagramService : IClusterDiagramService
    {
        private readonly IBaseService _baseService;

        public ClusterDiagramService(IBaseService baseService)
        {
            _baseService = baseService;
        }

        public async Task<ResponseDto?> Add(ClusterDiagramDto clusterDiagramDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.POST,
                Url = SD.UrlAPIBase + "/api/ClusterDiagrams",
                Data = clusterDiagramDto
            }, false);
        }

        public async Task<ResponseDto?> Delete(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.DELETE,
                Url =  $"{SD.UrlAPIBase}/api/ClusterDiagrams/{id}",
            }, false);
        }

        public async Task<ResponseDto?> Get(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.UrlAPIBase}/api/ClusterDiagrams/{id}",
            }, false);
        }

        public async Task<ResponseDto?> GetAll(int pageNumber, int clusterId)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.UrlAPIBase}/api/ClusterDiagrams?ClusterId={clusterId}&PageNumber={pageNumber}",
            }, false);
        }

        public async Task<ResponseDto?> Update(ClusterDiagramDto clusterDiagramDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.PUT,
                Url = SD.UrlAPIBase + "/api/ClusterDiagrams",
                Data = clusterDiagramDto
            }, false);
        }
    }
}
