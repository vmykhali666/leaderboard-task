using System;
using TMPro;
using UI.Popups;
using UnityEngine;
using UnityEngine.UI;

namespace Features.Leaderboard.Runtime
{
    /// <summary>
    /// Represents the visual component of a leaderboard popup in the user interface.
    /// Provides functionality for displaying and interacting with the leaderboard view.
    /// Inherits core popup behavior from the BasePopupView class.
    /// </summary>
    public class LeaderboardPopupView : BasePopupView
    {
        [SerializeField] private Button m_CloseButton;
        [SerializeField] private ScrollRect m_ScrollRect;

        [field: SerializeField] public Transform ContentContainer { get; private set; }
        
        [field: SerializeField] public SpinerRotator LoadingSpinner { get; private set; }

        public event Action OnCloseButtonClicked;

        private void OnEnable()
        {
            m_CloseButton.onClick.AddListener(HandleCloseButtonClicked);
            m_ScrollRect.verticalNormalizedPosition = 1f;
        }

        private void OnDisable()
        {
            m_CloseButton.onClick.RemoveListener(HandleCloseButtonClicked);
        }

        private void HandleCloseButtonClicked()
        {
            OnCloseButtonClicked?.Invoke();
        }
    }
}