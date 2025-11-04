using Features.Leaderboard.Runtime;
using UI.SimplePopupManager.Services;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Features.Leaderboard.Installers
{
    public class LeaderboardEntryPoint : MonoBehaviour
    {
        [SerializeField] private Button m_Button;
        private IPopupManagerService m_PopupManagerService;
        private LeaderboardPopupController m_PopupController;

        [Inject]
        private void InjectDependencies(IPopupManagerService popupManagerService)
        {
            m_PopupManagerService = popupManagerService;
        }

        private void Awake()
        {
            if (m_PopupManagerService.TryGetController<LeaderboardPopupController>(out var controller))
            {
                m_PopupController = controller;
            }
        }

        private void OnEnable()
        {
            m_Button.onClick.AddListener(OnButtonClicked);
            m_PopupController.OnLeaderboardHided += HandleLeaderboardHided;
        }

        private void OnButtonClicked()
        {
            m_Button.gameObject.SetActive(false);
            m_PopupManagerService.ShowAsync<LeaderboardPopupController>();
        }

        private void HandleLeaderboardHided()
        {
            m_Button.gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            m_Button.onClick.RemoveListener(OnButtonClicked);
            m_PopupController.OnLeaderboardHided -= HandleLeaderboardHided;
        }
    }
}