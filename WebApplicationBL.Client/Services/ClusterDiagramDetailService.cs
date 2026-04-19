using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;
using WebApplicationBL.Client.Utility;

namespace WebApplicationBL.Client.Services
{
    public class ClusterDiagramDetailService : IClusterDiagramDetailService
    {
        private readonly IBaseService _baseService;

        public ClusterDiagramDetailService(IBaseService baseService)
        {
            _baseService = baseService;
        }

        public async Task<ResponseDto?> Add(ClusterDiagramDetailDto clusterDiagramDetailDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.POST,
                Url = SD.UrlAPIBase + "/api/ClusterDiagramDetails",
                Data = clusterDiagramDetailDto
            }, false);
        }

        public async Task<ResponseDto?> Delete(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.DELETE,
                Url = $"{SD.UrlAPIBase}/api/ClusterDiagramDetails/{id}",
            }, false);
        }

        public async Task<ResponseDto?> Get(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.UrlAPIBase}/api/ClusterDiagramDetails/{id}",
            }, false);
        }

        public async Task<ResponseDto?> GetAll(int pageNumber, int clusterDiagramId)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.UrlAPIBase}/api/ClusterDiagramDetails?ClusterDiagramId={clusterDiagramId}&PageNumber={pageNumber}",
            }, false);
        }

        public async Task<ResponseDto?> Update(ClusterDiagramDetailDto clusterDiagramDetailDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.PUT,
                Url = SD.UrlAPIBase + "/api/ClusterDiagramDetails",
                Data = clusterDiagramDetailDto
            }, false);
        }
    }
}
