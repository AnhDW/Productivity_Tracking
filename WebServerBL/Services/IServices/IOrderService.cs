using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IOrderService
    {
        Task<PagedList<OrderResultDto>> GetAll(OrderParams orderParams);
        Task<List<Order>> GetAll();
        Task<List<Order>> GetAll(DateOnly date);
        Task<List<Order>> GetByIds(List<int> ids);
        Task<Order> Get(int id);
        Task<Order> GetOrderBefore(int id);
        void Add(Order order);
        void Update(Order order);
        void Delete(Order order);
    }
}
