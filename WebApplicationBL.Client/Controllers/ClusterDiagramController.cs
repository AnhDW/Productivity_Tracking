using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;

namespace WebApplicationBL.Client.Controllers
{
    public class ClusterDiagramController : Controller
    {
        private readonly IClusterDiagramService _clusterDiagramService;

        public ClusterDiagramController(IClusterDiagramService clusterDiagramService)
        {
            _clusterDiagramService = clusterDiagramService;
        }

        public async Task<IActionResult> Index(int? page, int? cluster)
        {
            var pageNumber = page ?? 1;
            var clusterId = cluster ?? 0;
            var response = await _clusterDiagramService.GetAll(pageNumber, clusterId);
            if (response != null && response.IsSuccess)
            {
                var paginationHeader = response.Headers != null ? JsonConvert.DeserializeObject<PaginationHeaderDto>(response.Headers!.ToString()!) : null;
                var lines = JsonConvert.DeserializeObject<List<ClusterDiagramDto>>(response.Result!.ToString()!);
                ViewData["Pagination"] = paginationHeader;
                return View(lines);
            }
            return View();
        }
    }
}
