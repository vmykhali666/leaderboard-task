using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Constants;
using Core.Factories;
using Features.Leaderboard.Data;
using UI.Popups;
using UI.Root;
using UnityEngine;

namespace Features.Leaderboard.Runtime
{
    /// <summary>
    /// Manages the display and behavior of the leaderboard popup in the user interface.
    /// </summary>
    public class LeaderboardPopupController : IPopupController
    {
        private readonly IAsyncPrefabFactory m_PrefabsFactory;

        private LeaderboardPopupView m_PopupView;
        private readonly ILeaderboardService m_LeaderboardService;
        private readonly IRootUI m_RootUI;
        private List<ILeaderboardItem> m_Items = new();

        public event Action OnLeaderboardShowed;
        public event Action OnLeaderboardHided;

        public LeaderboardPopupController(IAsyncPrefabFactory viewFactory,
            ILeaderboardService leaderboardService, IRootUI rootUI)
        {
            m_PrefabsFactory = viewFactory;
            m_LeaderboardService = leaderboardService;
            m_RootUI = rootUI;
        }

        public async Task ShowAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                if (m_PopupView == null)
                {
                    m_PopupView = await m_PrefabsFactory.CreateAsync<LeaderboardPopupView>(
                        GlobalVariables.LeaderboardPopup,
                        m_RootUI.PopupsContainer,
                        false,
                        cancellationToken);

                    if (m_PopupView == null)
                        return;
                }

                m_PopupView.OnCloseButtonClicked += HandleCloseButtonClicked;

                await m_PopupView.ShowAsync(cancellationToken);
                
                m_PopupView.LoadingSpinner.Show();

                m_PopupView.ContentContainer.gameObject.SetActive(false);
                var leaderboardData = await m_LeaderboardService.LoadAsync(cancellationToken);
                
                //just to show the spinner for a while =)
                await Task.Delay(500, cancellationToken);
                
                if (leaderboardData != null)
                {
                    await SpawnItemsAsync(leaderboardData, cancellationToken);
                }
                
                m_PopupView.ContentContainer.gameObject.SetActive(true);

                OnLeaderboardShowed?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
            finally
            {
                m_PopupView?.LoadingSpinner?.Hide();
            }
        }

        public async Task HideAsync(CancellationToken cancellationToken = default)
        {
            if (m_PopupView != null)
            {
                m_PopupView.OnCloseButtonClicked -= HandleCloseButtonClicked;
                await m_PopupView.HideAsync(cancellationToken);
                OnLeaderboardHided?.Invoke();
            }
        }

        private async Task SpawnItemsAsync(LeaderboardData leaderboardData,
            CancellationToken cancellationToken = default)
        {
            ClearItems();

            var place = 1;
            foreach (var playerEntry in leaderboardData.Leaderboard)
            {
                var leaderboardItem = await m_PrefabsFactory.CreateAsync<ILeaderboardItem>(
                    GlobalVariables.LeaderboardItem,
                    m_PopupView.ContentContainer,
                    false,
                    cancellationToken);

                if (leaderboardItem == null)
                    continue;

                leaderboardItem.UpdateData(
                    playerEntry.Name,
                    playerEntry.Score,
                    playerEntry.Avatar,
                    place,
                    playerEntry.Type);

                (leaderboardItem as Component)?.gameObject.SetActive(true);

                m_Items.Add(leaderboardItem);

                place++;
            }
        }

        private void ClearItems()
        {
            m_Items.ForEach(item =>
            {
                if (item is Component component)
                {
                    m_PrefabsFactory.Release(component.gameObject);
                }
            });

            m_Items.Clear();
        }

        private async void HandleCloseButtonClicked()
        {
            try
            {
                await HideAsync();
            }
            catch
            {
                Debug.LogError("Failed to hide popup view.");
            }
        }

        public void Dispose()
        {
            if (m_PopupView != null)
            {
                ClearItems();
                m_PopupView.OnCloseButtonClicked -= HandleCloseButtonClicked;
                m_PrefabsFactory.Release(m_PopupView.gameObject);
                m_PopupView.Dispose();
                m_PopupView = null;
            }
        }
    }
}