using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Configs;
using Core.Helpers.ImageLoader;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Features.Leaderboard.Runtime
{
    /// <summary>
    /// Represents a leaderboard item that displays player information such as username, score, avatar, position, and player type.
    /// </summary>
    public class LeaderboardItem : MonoBehaviour, ILeaderboardItem
    {
        [SerializeField] private TMP_Text m_Username;
        [SerializeField] private TMP_Text m_Score;
        [SerializeField] private Image m_Avatar;
        [SerializeField] private TMP_Text m_Place;
        [SerializeField] private Image m_TypeImage;
        [SerializeField] private LayoutElement m_LayoutElement;
        [SerializeField] private RectTransform m_RootItem;
        [SerializeField] private Image m_Frame;
        [SerializeField] private SpinerRotator m_LoadingSpinner;

        private PlayerConfigs m_PlayerConfigs;
        private string m_AvatarUrl;
        private PlayerType m_Type;
        private IAsyncImageLoader m_ImageLoader;
        private CancellationTokenSource m_CancellationTokenSource;
        private CancellationToken m_CancellationToken;

        [Inject]
        private void InjectDependencies(PlayerConfigs playerConfigs, IAsyncImageLoader imageLoader)
        {
            m_PlayerConfigs = playerConfigs;
            m_ImageLoader = imageLoader;
        }

        public void UpdateData(string username, int score, string avatar, int place, PlayerType type)
        {
            m_Username.text = username;
            m_Score.text = score.ToString();
            m_AvatarUrl = avatar;
            m_Place.text = place.ToString();
            m_Type = type;
            m_CancellationTokenSource?.Cancel();
            m_CancellationTokenSource?.Dispose();
            m_CancellationTokenSource = new CancellationTokenSource();
            m_CancellationToken = m_CancellationTokenSource.Token;

            ApplyTypeVisuals();
            LoadAvatarImage();
        }

        private async Task LoadAvatarImage()
        {
            try
            {
                m_LoadingSpinner.Show();
                m_Avatar.gameObject.SetActive(false);
                var sprite = await m_ImageLoader.LoadAsync(m_AvatarUrl, m_CancellationToken);
                
                m_Avatar.sprite = sprite;
            }
            catch (Exception ex)
            {
                //there you can put some default image
                Debug.LogError($"Failed to load avatar image: {ex}");
            }
            finally
            {
                m_LoadingSpinner.Hide();
                m_Avatar.gameObject.SetActive(true);
            }
        }

        private void ApplyTypeVisuals()
        {
            var config = m_PlayerConfigs.GetConfig(m_Type);
            m_TypeImage.color = config.ColorOfType;
            m_Frame.color = config.ColorOfType;
            m_LayoutElement.preferredWidth = m_RootItem.rect.width * config.Size.x;
            m_LayoutElement.preferredHeight = m_RootItem.rect.height * config.Size.y;
        }

        private void OnDestroy()
        {
            if (m_CancellationTokenSource == null) return;
            m_CancellationTokenSource.Cancel();
            m_CancellationTokenSource.Dispose();
            m_CancellationTokenSource = null;
        }

        private void OnValidate()
        {
            if (m_RootItem == null)
            {
                m_RootItem = GetComponent<RectTransform>();
            }
        }
    }
}