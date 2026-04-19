
using WebServerBL.Entities;
using WebServerBL.Services;
using WebServerBL.Services.IServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebServerBL.BackgroundServices
{
    public class UpdateProductPlanService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public UpdateProductPlanService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    //var trackOutputService = scope.ServiceProvider.GetRequiredService<ITrackOutputService>();
                    //var productionPlanService = scope.ServiceProvider.GetRequiredService<IProductionPlanService>();
                    //var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

                    //var theDayBefore = await trackOutputService.GetDayBefore(DateTime.Now);
                    //var trackOutputs = await trackOutputService.GetAll(DateTime.Now);
                    //var trackOutputIds = trackOutputs.Select(x => x.Id).ToList();
                    //var productionPlans = await productionPlanService.GetByTrackOutputIds(trackOutputIds);

                    //foreach (var productionPlan in productionPlans)
                    //{
                    //    var trackOutputTheDayBefore = await trackOutputService.GetTheDayBefore(productionPlan.TrackOutputId, theDayBefore);
                    //    if (trackOutputTheDayBefore != null)
                    //    {
                    //        var produtionPlansTheDayBefore = await productionPlanService.GetAll(trackOutputTheDayBefore.Id);
                    //        var produtionPlanTheDayBefore = produtionPlansTheDayBefore.FirstOrDefault(x => x.OrderId == productionPlan.OrderId);
                    //        if (produtionPlanTheDayBefore != null)
                    //        {
                    //            var startOutput = produtionPlanTheDayBefore.StartOutput + produtionPlanTheDayBefore.Output + trackOutputTheDayBefore.SupplementOutput;
                    //            productionPlan.IsManual = false;
                    //            productionPlan.StartOutput = startOutput;
                    //            productionPlan.EndNumber = startOutput + productionPlan.TargetOutput;
                    //        }
                    //        else
                    //        {
                    //            var startOutput = productionPlan.StartNumber - 1;
                    //            productionPlan.IsManual = true;
                    //            productionPlan.StartOutput = productionPlan.StartNumber != 0 ? startOutput : 0;
                    //            productionPlan.EndNumber = startOutput + productionPlan.TargetOutput;
                    //        }
                    //    }
                    //    productionPlanService.Update(productionPlan);
                    //}
                    //await userService.SaveAllChange();
                    
                }
                // Đợi 1 phút trước khi kiểm tra lại
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
