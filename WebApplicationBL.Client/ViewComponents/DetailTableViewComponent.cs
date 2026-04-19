using Microsoft.AspNetCore.Mvc;
using WebApplicationBL.Client.Models;

namespace WebApplicationBL.Client.ViewComponents
{
    public class DetailTableViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(List<DetailDto> details)
        {
            return await Task.FromResult(View(details));
        }
    }
}
