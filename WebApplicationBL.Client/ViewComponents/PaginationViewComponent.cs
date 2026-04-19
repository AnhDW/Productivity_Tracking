using Microsoft.AspNetCore.Mvc;
using WebApplicationBL.Client.Models;

namespace WebApplicationBL.Client.ViewComponents
{
    public class PaginationViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(PaginationHeaderDto pagination, string controllerName)
        {
            ViewData["ControllerName"] = controllerName;
            return await Task.FromResult(View(pagination));
        }
    }
}
