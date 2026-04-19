using Microsoft.AspNetCore.Mvc;
using WebApplicationBL.Client.Models;

namespace WebApplicationBL.Client.ViewComponents
{
    public class ClusterModalViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(ModalDto modalDto)
        {
            return await Task.FromResult(View(modalDto));
        }
    }
}
