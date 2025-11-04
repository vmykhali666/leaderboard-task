using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Constants;
using Features.Leaderboard.Data;
using Newtonsoft.Json;
using UnityEngine;

namespace Features.Leaderboard.Runtime
{
    public class ResourcesLeaderboardService : ILeaderboardService
    {
        public async Task<LeaderboardData> LoadAsync(CancellationToken cancellationToken = default)
        {
            var resourceRequest = Resources.LoadAsync<TextAsset>(GlobalVariables.LeaderboardFileName);

            while (!resourceRequest.isDone)
            {
                await Task.Yield();
            }
            
            var textAsset = resourceRequest.asset as TextAsset;
            if (textAsset == null)
                throw new InvalidOperationException(
                    $"Leaderboard file '{GlobalVariables.LeaderboardFileName}' not found or not a TextAsset.");
            
            var leaderboardData = JsonConvert.DeserializeObject<LeaderboardData>(textAsset.text);

            if (leaderboardData == null)
                throw new InvalidOperationException("Failed to deserialize leaderboard data.");

            return leaderboardData;
        }
    }
}