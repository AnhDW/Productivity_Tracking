using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IClusterDiagramService
    {
        Task<PagedList<ClusterDiagramDisplayDto>> GetAll(ClusterDiagramParams clusterDiagramParams);
        Task<List<ClusterDiagram>> GetAll();
        Task<List<ClusterDiagram>> GetAll(int clusterId);
        Task<ClusterDiagram> Get(long id);
        void Add(ClusterDiagram clusterDiagram);
        void Update(ClusterDiagram clusterDiagram);
        void Delete(ClusterDiagram clusterDiagram);
        Task<bool> CheckClusterDiagramName(int clusterId, string clusterDiagramName);
    }
}
