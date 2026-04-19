using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IFeedbackService
    {
        Task<PagedList<FeedbackDto>> GetAll(FeedbackParams feedbackParams);
        Task<List<Feedback>> GetAll();
        Task<Feedback> Get(long id);
        void Add(Feedback feedback);
        void Update(Feedback feedback);
        void Delete(Feedback feedback);
    }
}
