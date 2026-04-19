using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebServerBL.Data;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly AppDbContext _context;
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly IMapper _mapper;

        public FeedbackService(AppDbContext context, IDbContextFactory<AppDbContext> dbContextFactory, IMapper mapper)
        {
            _context = context;
            _dbContextFactory = dbContextFactory;
            _mapper = mapper;
        }

        public void Add(Feedback feedback)
        {
            _context.Feedbacks.Add(feedback);
        }

        public void Delete(Feedback feedback)
        {
            _context.Feedbacks.Remove(feedback);
        }

        public async Task<Feedback> Get(long id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.Feedbacks.FindAsync(id))!;
        }

        public async Task<PagedList<FeedbackDto>> GetAll(FeedbackParams feedbackParams)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var query = context.Feedbacks.OrderByDescending(x => x.CreateTime).AsQueryable();

            if (feedbackParams.TrackOutputId != null)
            {
                query = query.Where(x => x.TrackOutputId == feedbackParams.TrackOutputId);
            }

            return await PagedList<FeedbackDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<FeedbackDto>(_mapper.ConfigurationProvider),
                feedbackParams.PageNumber,
                feedbackParams.PageSize);
        }

        public async Task<List<Feedback>> GetAll()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.Feedbacks.ToListAsync();
        }

        public void Update(Feedback feedback)
        {
            _context.Feedbacks.Update(feedback);
        }
    }
}
