using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IClusterDiagramDetailService
    {
        Task<PagedList<ClusterDiagramDetailDto>> GetAll(ClusterDiagramDetailParams clusterDiagramDetailParams);
        Task<List<ClusterDiagramDetail>> GetAll();
        Task<List<ClusterDiagramDetail>> GetByClusterDiagramId(long clusterDiagramId);
        Task<ClusterDiagramDetail> Get(long id);
        Task<ClusterDiagramDetail> Get(string ip);
        Task<ClusterDiagramDetail> Get(long clusterDiagramId, int detailId);
        Task<ClusterDiagramDetail> GetBySerialNumber(long clusterDiagramId, int serialNumber);
        void Add(ClusterDiagramDetail clusterDiagramDetail);
        void Update(ClusterDiagramDetail clusterDiagramDetail);
        void Delete(ClusterDiagramDetail clusterDiagramDetail);
        void DeleteRange(List<ClusterDiagramDetail> clusterDiagramDetails);
    }
}
