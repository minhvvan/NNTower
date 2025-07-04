using System;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class GameResultPanelUI : PanelUI
    {
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;

        private void Start()
        {
            restartButton.onClick.AddListener(OnRestartButtonClick);
            mainMenuButton.onClick.AddListener(OnMainMenuButtonClick);
        }

        private void OnRestartButtonClick()
        {
            Hide();
            GameManager.Instance.ResetGame();
        }

        private void OnMainMenuButtonClick()
        {
            Hide();
            GameManager.Instance.ChangeState(GameState.MainMenu);
        }

        public override void Show(Action callback = null)
        {
            gameObject.SetActive(true);
        }

        public override void Hide(Action callback = null)
        {
            gameObject.SetActive(false);
        }
    }
}