using Core.Configs;

namespace Features.Leaderboard.Runtime
{
    public interface ILeaderboardItem
    {
        void UpdateData(string username, int score, string avatar, int place, PlayerType type);
    }
}