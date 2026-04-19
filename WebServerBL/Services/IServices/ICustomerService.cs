using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface ICustomerService
    {
        Task<PagedList<CustomerDto>> GetAll(CustomerParams customerParams);
        Task<List<Customer>> GetAll();
        Task<Customer> GetById(int id);
        void Add(Customer customer);
        void Update(Customer customer);
        void Delete(Customer customer);
    }
}
