using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IProductionPlanService
    {
        Task<PagedList<ProductionPlanResultDto>> GetAll(ProductionPlanParams productionPlanParams);
        Task<List<ProductionPlan>> GetAll();
        Task<List<ProductionPlan>> GetAll(long trackOutputId);
        Task<List<ProductionPlan>> GetByTrackOutputId(long trackOutputId);
        Task<List<ProductionPlan>> GetByTrackOutputIds(List<long> trackOutputIds);
        Task<ProductionPlan> Get(long trackOutputId, int orderId);
        void Add(ProductionPlan productionPlan);
        void Update(ProductionPlan productionPlan);
        void Delete(ProductionPlan productionPlan);
        void DeleteRange(List<ProductionPlan> productionPlans);
    }
}
