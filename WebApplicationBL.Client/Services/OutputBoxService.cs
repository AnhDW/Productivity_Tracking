using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;
using WebApplicationBL.Client.Utility;

namespace WebApplicationBL.Client.Services
{
    public class OutputBoxService : IOutputBoxService
    {
        private readonly IBaseService _baseService;

        public OutputBoxService(IBaseService baseService)
        {
            _baseService = baseService;
        }

        public async Task<ResponseDto?> Add(OutputBoxDto outputBoxDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = Utility.SD.ApiType.POST,
                Url = $"{SD.UrlAPIBase}/api/OutputBoxes",
                Data = outputBoxDto
            }, false);
        }

        public async Task<ResponseDto?> Delete(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = Utility.SD.ApiType.DELETE,
                Url = $"{SD.UrlAPIBase}/api/OutputBoxes/{id}",
            }, false);
        }

        public async Task<ResponseDto?> Get(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = Utility.SD.ApiType.GET,
                Url = $"{SD.UrlAPIBase}/api/OutputBoxes/{id}",
            }, false);
        }

        public async Task<ResponseDto?> GetAll(int pageNumber)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = Utility.SD.ApiType.GET,
                Url = $"{SD.UrlAPIBase}/api/OutputBoxes?PageNumber={pageNumber}",
            }, false);
        }

        public async Task<ResponseDto?> Update(OutputBoxDto outputBoxDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = Utility.SD.ApiType.PUT,
                Url = $"{SD.UrlAPIBase}/api/OutputBoxes",
                Data = outputBoxDto
            }, false);
        }
    }
}
