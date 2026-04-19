using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;

namespace WebApplicationBL.Client.Controllers
{
    public class ClusterDiagramDetailController : Controller
    {
        private readonly IClusterDiagramDetailService _clusterDiagramDetailService;

        public ClusterDiagramDetailController(IClusterDiagramDetailService clusterDiagramDetailService)
        {
            _clusterDiagramDetailService = clusterDiagramDetailService;
        }

        public async Task<IActionResult> Index(int? page, int? clusterDiagram)
        {
            var pageNumber = page ?? 1;
            var clusterDiagramId = clusterDiagram ?? 0;
            var response = await _clusterDiagramDetailService.GetAll(pageNumber, clusterDiagramId);
            if (response != null && response.IsSuccess)
            {
                var paginationHeader = response.Headers != null ? JsonConvert.DeserializeObject<PaginationHeaderDto>(response.Headers!.ToString()!) : null;
                var lines = JsonConvert.DeserializeObject<List<ClusterDiagramDetailDto>>(response.Result!.ToString()!);
                ViewData["Pagination"] = paginationHeader;
                return View(lines);
            }
            return View();
        }
    }
}
