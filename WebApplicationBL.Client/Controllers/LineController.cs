using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;

namespace WebApplicationBL.Client.Controllers
{
    public class LineController : Controller
    {
        private readonly ILineService _lineService;

        public LineController(ILineService lineService)
        {
            _lineService = lineService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? page)
        {
            var pageNumber = page ?? 1;
            var response = await _lineService.GetAll(pageNumber);
            if (response != null && response.IsSuccess)
            {
                var paginationHeader = response.Headers != null ? JsonConvert.DeserializeObject<PaginationHeaderDto>(response.Headers!.ToString()!) : null;
                var lines = JsonConvert.DeserializeObject<List<LineDto>>(response.Result!.ToString()!);
                ViewData["Pagination"] = paginationHeader;
                return View(lines);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(LineDto lineDto, int? page)
        {
            var pageNumber = page ?? 1;
            var response = await _lineService.Add(lineDto);
            if (response != null && response.IsSuccess)
            {
                TempData["SuccessMessage"] = response.Message;
                return RedirectToAction("Index");
            }
            TempData["ErrorMessage"] = response.Message != "" ? response.Message : "Không có chuyền mới nào được thêm vào";
            return RedirectToAction("Index", new { page = pageNumber });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(LineDto lineDto, int? page)
        {
            var pageNumber = page ?? 1;
            var response = await _lineService.Update(lineDto);
            if (response != null && response.IsSuccess)
            {
                TempData["SuccessMessage"] = response.Message;
                return RedirectToAction("Index", new { page = pageNumber });
            }
            TempData["ErrorMessage"] = response.Message;
            return RedirectToAction("Index", new { page = pageNumber });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int lineId, int? page)
        {
            var pageNumber = page ?? 1;
            var response = await _lineService.Delete(lineId);
            if (response != null && response.IsSuccess)
            {
                TempData["SuccessMessage"] = response.Message;
                return RedirectToAction("Index", new { page = pageNumber });
            }
            TempData["ErrorMessage"] = "Vẫn còn dữ liệu trong chuyền";
            return RedirectToAction("Index", new { page = pageNumber });
        }
    }
}
