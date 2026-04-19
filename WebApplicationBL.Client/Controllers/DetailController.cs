using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;

namespace WebApplicationBL.Client.Controllers
{
    public class DetailController : Controller
    {
        private readonly IDetailService _detailService;

        public DetailController(IDetailService detailService)
        {
            _detailService = detailService;
        }

        public async Task<IActionResult> Index(int? page)
        {
            var pageNumber = page ?? 1;
            var response = await _detailService.GetAll(pageNumber);
            if (response != null && response.IsSuccess)
            {
                var paginationHeader = response.Headers != null ? JsonConvert.DeserializeObject<PaginationHeaderDto>(response.Headers!.ToString()!) : null;
                var lines = JsonConvert.DeserializeObject<List<DetailDto>>(response.Result!.ToString()!);
                ViewData["Pagination"] = paginationHeader;
                return View(lines);
            }
            return View();
        }
    }
}
