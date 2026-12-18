using MVC.Entites;
using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModels.IAnalyticsViewModel;


namespace MVC.Services.Classess
{

    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepo;
        private readonly IGenericRepository<Trainer> _trainerRepo;
        private readonly IGenericRepository<Session> _sessionRepo;
        private readonly IGenericRepository<plan> _planRepo;

        public AnalyticsService(
            IGenericRepository<Member> memberRepo,
            IGenericRepository<Trainer> trainerRepo,
            IGenericRepository<Session> sessionRepo,
            IGenericRepository<plan> planRepo)
        {
            _memberRepo = memberRepo;
            _trainerRepo = trainerRepo;
            _sessionRepo = sessionRepo;
            _planRepo = planRepo;
        }
        public async Task<AnalyticsViewModel> GetData(CancellationToken ct = default)
        {

            var now = DateTime.UtcNow;
            return new AnalyticsViewModel()
            {
                TotalMembers = await _memberRepo.CountAsync(ct: ct), //Count()
                TotalTrainers = await _trainerRepo.CountAsync(ct: ct), // Count()
                ActiveMembers = await _memberRepo.CountAsync(m => m.MemberShip.Any(ms => ms.StartDate <= now && ms.EndDate > now), ct), // Count(Condition)
                ActivePlans = await _planRepo.CountAsync(p => p.IsActive), // Count(Condition)
                CompletedSessions = await _sessionRepo.CountAsync(s => s.EndDate < now, ct), // Count(Condition)
                OngoingSessions = await _sessionRepo.CountAsync(s => s.StartDate < now && s.EndDate > now, ct), // Count(Condition)
                UpcomingSessions = await _sessionRepo.CountAsync(s => s.StartDate > now) // Count(Condition)
            };
        }

    }
}
