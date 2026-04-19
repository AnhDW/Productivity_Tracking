using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApplicationBL.Client.Models;
using WebApplicationBL.Client.Services.IServices;

namespace WebApplicationBL.Client.ViewComponents
{
    public class LineDropdownViewComponent : ViewComponent
    {
        private readonly ILineService _lineService;

        public LineDropdownViewComponent(ILineService lineService)
        {
            _lineService = lineService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await _lineService.GetAll(1);
            if(response == null)
            {
                return View(new List<LineDto>());
            }
            var lines = JsonConvert.DeserializeObject<List<LineDto>>(response.Result!.ToString()!);
            return View(lines);
        }
    }
}
