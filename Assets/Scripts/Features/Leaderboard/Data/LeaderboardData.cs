using Core.Configs;

namespace Features.Leaderboard.Data
{
    public class LeaderboardData
    {
        public PlayerEntry[] Leaderboard;

        [System.Serializable]
        public class PlayerEntry
        {
            public string Name;
            public int Score;
            public string Avatar;
            public PlayerType Type;
        }
    }
}