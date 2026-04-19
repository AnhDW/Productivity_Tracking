using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;

namespace WebApplicationBL.Client.Controllers
{
    public class ClusterController : Controller
    {
        private readonly IClusterService _clusterService;

        public ClusterController(IClusterService clusterService)
        {
            _clusterService = clusterService;
        }

        public async Task<IActionResult> Index(int? page, int? line)
        {
            var pageNumber = page ?? 1;
            var lineId = line ?? 0;
            var response = await _clusterService.GetAll(pageNumber, lineId);
            if (response != null && response.IsSuccess)
            {
                var paginationHeader = response.Headers != null ? JsonConvert.DeserializeObject<PaginationHeaderDto>(response.Headers!.ToString()!) : null;
                var lines = JsonConvert.DeserializeObject<List<ClusterDto>>(response.Result!.ToString()!);
                ViewData["Pagination"] = paginationHeader;
                return View(lines);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(ClusterDto clusterDto, int? page)
        {
            var pageNumber = page ?? 1;
            var response = await _clusterService.Add(clusterDto);
            if (response != null && response.IsSuccess)
            {
                TempData["SuccessMessage"] = response.Message;
                return RedirectToAction("Index", new { page = pageNumber });
            }
            TempData["ErrorMessage"] = response.Message;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ClusterDto clusterDto, int? page)
        {
            var pageNumber = page ?? 1;
            var response = await _clusterService.Add(clusterDto);
            if (response != null && response.IsSuccess)
            {
                TempData["SuccessMessage"] = response.Message;
                return RedirectToAction("Index", new { page = pageNumber });
            }
            TempData["ErrorMessage"] = response.Message;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int clusterId, int? page)
        {
            var pageNumber = page ?? 1;
            var response = await _clusterService.Delete(clusterId);
            if (response != null && response.IsSuccess)
            {
                TempData["SuccessMessage"] = response.Message;
                return RedirectToAction("Index", new { page = pageNumber });
            }
            TempData["ErrorMessage"] = "Vẫn còn dữ liệu trong cụm";
            return RedirectToAction("Index");
        }
    }
}
