using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;
using WebServerBL.Dtos;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class CachesController : ControllerBase
    {
        private readonly ICacheService _cacheService;
        protected ResponseDto _responseDto;

        public CachesController(ICacheService cacheService)
        {
            _cacheService = cacheService;
            _responseDto = new ResponseDto();
        }

        [HttpGet("{key}")]
        public async Task<IActionResult> Get(string key)
        {
            var cache = await _cacheService.GetCache(key);
            if (cache != null)
            {
                var result = JsonSerializer.Deserialize<dynamic>(cache.Value);
                _responseDto.Result = result;
            }
            return Ok(_responseDto);
        }

        [HttpGet("contains/{date}")]
        public async Task<IActionResult> Get(DateTime date)
        {
            var caches = await _cacheService.GetCaches(_cacheService.GetStringByDate(date));

            _responseDto.Result = caches;
            return Ok(_responseDto);
        }
    }
}
