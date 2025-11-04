using System.Threading;
using System.Threading.Tasks;
using Features.Leaderboard.Data;

namespace Features.Leaderboard.Runtime
{
    public interface ILeaderboardService
    {
        public Task<LeaderboardData> LoadAsync(CancellationToken cancellationToken = default);
    }
}