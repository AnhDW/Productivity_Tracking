using Microsoft.AspNetCore.Mvc;
using WebApplicationBL.Client.Models;

namespace WebApplicationBL.Client.ViewComponents
{
    public class ClusterCardViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(List<ClusterDto> clusters)
        {
            return await Task.FromResult(View(clusters));
        }
    }
}
