using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;
using WebApplicationBL.Client.Utility;

namespace WebApplicationBL.Client.Services
{
    public class LineService : ILineService
    {
        private readonly IBaseService _baseService;

        public LineService(IBaseService baseService)
        {
            _baseService = baseService;
        }

        public async Task<ResponseDto?> Add(LineDto lineDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.POST,
                Url = SD.UrlAPIBase + "/api/lines",
                Data = lineDto
            }, false);
        }

        public Task<ResponseDto?> CheckLineCode(int serialNumber)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseDto?> CheckLineName(string lineName)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseDto?> Delete(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.DELETE,
                Url = $"{SD.UrlAPIBase}/api/lines/{id}",
            }, false);
        }

        public async Task<ResponseDto?> Get(int id)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.UrlAPIBase}/api/lines/{id}",
            }, false);
        }

        public async Task<ResponseDto?> GetAll(int pageNumber)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                Url = $"{SD.UrlAPIBase}/api/lines?PageNumber={pageNumber}&PageSize=10"
            }, false);
        }

        public async Task<ResponseDto?> GetLines()
        {
            return await _baseService.SendAsync(new RequestDto
            {
                Url = SD.UrlAPIBase + "/api/lines"
            }, false);
        }

        public async Task<ResponseDto?> Update(LineDto lineDto)
        {
            return await _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.PUT,
                Url = SD.UrlAPIBase + "/api/lines",
                Data = lineDto
            }, false);
        }
    }
}
