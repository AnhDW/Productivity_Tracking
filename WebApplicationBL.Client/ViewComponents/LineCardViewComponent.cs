using Microsoft.AspNetCore.Mvc;
using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;

namespace WebApplicationBL.Client.ViewComponents
{
    public class LineCardViewComponent : ViewComponent
    {
        private readonly ILineService _lineService;

        public LineCardViewComponent(ILineService lineService)
        {
            _lineService = lineService;
        }

        public async Task<IViewComponentResult> InvokeAsync(List<LineDto> lines)
        {
            return await Task.FromResult(View(lines));
        }
    }
}
