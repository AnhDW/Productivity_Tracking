using WebServerBL.Entities;

namespace WebServerBL.Services.IServices
{
    public interface IColorOfProportionService
    {
        Task<List<ColorOfProportion>> GetAll();
        Task<ColorOfProportion> Get(int id);
        Task<string> GetColorByRate(double rate);
        Task<string> GetPingType(double rate);
        Task<bool> CheckPing(double rate);
        void Add(ColorOfProportion colorOfProportion);
        void Update(ColorOfProportion colorOfProportion);
        void Delete(ColorOfProportion colorOfProportion);
    }
}
