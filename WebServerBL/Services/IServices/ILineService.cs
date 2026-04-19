using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface ILineService
    {
        Task<PagedList<LineDto>> GetAll(LineParams lineParams);
        Task<List<Line>> GetLines();
        Task<List<Line>> GetLines(List<int> lineIds);
        Task<List<Line>> GetLinesByEnterpriseId(int? enterpriseId);
        Task<Line> Get(int id);
        Task<Line> GetByLineCode(int lineCode);
        void Add(Line line);
        void Update(Line line);
        void Delete(Line line);
        Task<bool> CheckLineCode(int serialNumber);
        Task<bool> CheckLineName(string lineName, int? enterpriseId);
    }
}
