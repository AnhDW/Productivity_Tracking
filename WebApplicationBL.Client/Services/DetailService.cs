using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;
using WebApplicationBL.Client.Utility;

namespace WebApplicationBL.Client.Services
{
    public class DetailService : IDetailService
    {
        private readonly IBaseService _baseService;

        public DetailService(IBaseService baseService)
        {
            _baseService = baseService;
        }

        public async Task<ResponseDto?> Add(DetailDto detailDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = Utility.SD.ApiType.POST,
                Url = $"{SD.UrlAPIBase}/api/Details",
                Data = detailDto
            }, false);
        }

        public async Task<ResponseDto?> Delete(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = Utility.SD.ApiType.DELETE,
                Url = $"{SD.UrlAPIBase}/api/Details/{id}",
            }, false);
        }

        public async Task<ResponseDto?> Get(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = Utility.SD.ApiType.GET,
                Url = $"{SD.UrlAPIBase}/api/Details/{id}",
            }, false);
        }

        public async Task<ResponseDto?> GetAll(int pageNumber)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = Utility.SD.ApiType.GET,
                Url = $"{SD.UrlAPIBase}/api/Details?PageNumber={pageNumber}",
            }, false);
        }

        public async Task<ResponseDto?> Update(DetailDto detailDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = Utility.SD.ApiType.PUT,
                Url = $"{SD.UrlAPIBase}/api/Details",
                Data = detailDto
            }, false);
        }
    }
}
