using AutoMapper;
using WebServerBL.Dtos;
using WebServerBL.Entities;


namespace WebServerBL.Helpers
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<ApplicationUser, UserDto>().ReverseMap();
            CreateMap<ButtonPressHistory, ButtonPressHistoryDto>().ReverseMap();
            CreateMap<ClusterDiagramDetail, ClusterDiagramDetailDto>().ReverseMap();
            CreateMap<ClusterDiagram, ClusterDiagramDto>().ReverseMap();
            CreateMap<ClusterDiagram, ClusterDiagramDisplayDto>().ReverseMap();
            CreateMap<Cluster, ClusterDto>().ReverseMap();
            CreateMap<Detail, DetailDto>().ReverseMap();
            CreateMap<Line, LineDto>().ReverseMap();
            CreateMap<OutputBox, OutputBoxDto>().ReverseMap();
            CreateMap<TimeColumn, TimeColumnDto>().ReverseMap();
            CreateMap<TimeColumn, TimeColumnDisplayDto>().ReverseMap();
            CreateMap<TrackOutput, TrackOutputDto>().ReverseMap();
            CreateMap<TrackOutput, TrackOutputResultDto>().ReverseMap();
            CreateMap<LightBox, LightBoxDto>().ReverseMap();
            CreateMap<LightBox, LightBoxDisplayDto>().ReverseMap();
            CreateMap<LightSignal, LightSignalDto>().ReverseMap();
            CreateMap<RecordLightSignal, RecordLightSignalDto>().ReverseMap();
            CreateMap<ProductionPlan, ProductionPlanDto>().ReverseMap();
            CreateMap<ProductionPlan, ProductionPlanResultDto>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<Order, OrderDto>().ReverseMap();
            CreateMap<Order, OrderResultDto>().ReverseMap();
            CreateMap<UserLine, UserLineDto>().ReverseMap();
            CreateMap<Feedback, FeedbackDto>().ReverseMap();
            CreateMap<LightsSignalsHistory, LightsSignalsHistoryDto>().ReverseMap();
            CreateMap<Worker, WorkerDto>().ReverseMap();
            CreateMap<Enterprise, EnterpriseDto>().ReverseMap();
            CreateMap<Factory, FactoryDto>().ReverseMap();
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Customer, CustomerDto>().ReverseMap();
        }
    }
}
