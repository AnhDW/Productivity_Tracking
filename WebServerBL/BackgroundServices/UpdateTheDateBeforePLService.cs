
using WebServerBL.Entities;
using WebServerBL.Services.IServices;

namespace WebServerBL.BackgroundServices
{
    public class UpdateTheDateBeforePLService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public UpdateTheDateBeforePLService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var trackOutputService = scope.ServiceProvider.GetRequiredService<ITrackOutputService>();
                    var clusterService = scope.ServiceProvider.GetRequiredService<IClusterService>();
                    var timeColumnService = scope.ServiceProvider.GetRequiredService<ITimeColumnService>();
                    var productionPlanService = scope.ServiceProvider.GetRequiredService<IProductionPlanService>();
                    var buttonPressHistoryService = scope.ServiceProvider.GetRequiredService<IButtonPressHistoryService>();
                    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

                    var trackOutputs = await trackOutputService.GetAll(DateTime.Now);
                    var theDayBefore = await trackOutputService.GetDayBefore(DateTime.Now);
                    var theDateOnlyBefore = DateOnly.FromDateTime(theDayBefore);

                    foreach (var trackOutput in trackOutputs)
                    {
                        var cluster = await clusterService.Get(trackOutput.ClusterId);
                        var timeColumns = await timeColumnService.GetAll(cluster.LineId, DateOnly.FromDateTime(DateTime.Now));
                        var productionPlans = await productionPlanService.GetByTrackOutputId(trackOutput.Id);
                        if (productionPlans.Count == 0) continue;
                        var trackOutputTheDayBefore = await trackOutputService.Get(trackOutput.ClusterId, trackOutput.DetailId, theDayBefore);
                        var lastProductionPlan = productionPlans.LastOrDefault();

                        List<Task> columnTask = new List<Task>();
                        List<int> timeColumnOutputs = new List<int>();
                        foreach (var column in timeColumns)
                        {
                            columnTask.Add(Task.Run(async () =>
                            {
                                var output = await buttonPressHistoryService.SumOutputByTime(trackOutput.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(trackOutput.Date));
                                timeColumnOutputs.Add(output);
                            }));
                        }
                        await Task.WhenAll(columnTask);
                        int totalOutput = timeColumnOutputs.Sum(x => x);
                        foreach (var productionPlan in productionPlans)
                        {
                            bool isLast = (lastProductionPlan == productionPlan);
                            var productionPlanTheDayBefore = trackOutputTheDayBefore == null ? new ProductionPlan() : await productionPlanService.Get(trackOutputTheDayBefore.Id, productionPlan.OrderId);
                            var startOutput = productionPlanTheDayBefore == null ? 0 : productionPlanTheDayBefore.StartOutput + productionPlanTheDayBefore.Output;

                            productionPlan.OutputTheDayBefore = productionPlanTheDayBefore == null ? 0 : productionPlanTheDayBefore.Output;
                            var supplementOutput = trackOutputTheDayBefore == null ? 0 : trackOutputTheDayBefore.SupplementOutput;

                            productionPlan.StartOutput = productionPlan.StartNumber - 1;

                            productionPlan.EndNumber = productionPlan.StartNumber + productionPlan.TargetOutput - 1;
                            if (!isLast)
                            {
                                if (totalOutput >= productionPlan.TargetOutput)
                                {
                                    productionPlan.Output = productionPlan.TargetOutput;
                                }
                                else
                                {
                                    productionPlan.Output = totalOutput;
                                }
                            }
                            else
                            {
                                productionPlan.Output = totalOutput > 0 ? totalOutput : 0;
                            }

                            totalOutput = totalOutput - productionPlan.TargetOutput;
                            productionPlanService.Update(productionPlan);
                        }
                    }
                    await userService.SaveAllChange();
                    Console.WriteLine("Đang chạy background task...");
                }
                // Đợi 1 phút trước khi kiểm tra lại
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
