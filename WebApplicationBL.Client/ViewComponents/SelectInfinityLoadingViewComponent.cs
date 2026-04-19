using Microsoft.AspNetCore.Mvc;

namespace WebApplicationBL.Client.ViewComponents
{
    public class SelectInfinityLoadingViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return await Task.FromResult(View());
        }
    }
}
