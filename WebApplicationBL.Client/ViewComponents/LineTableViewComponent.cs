using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;

namespace WebApplicationBL.Client.ViewComponents
{
    public class LineTableViewComponent : ViewComponent
    {
        private readonly ILineService _lineService;

        public LineTableViewComponent(ILineService lineService)
        {
            _lineService = lineService;
        }

        public async Task<IViewComponentResult> InvokeAsync(List<LineDto> lines)
        {
            return await Task.FromResult(View(lines));
        }
    }
}
