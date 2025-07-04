using System;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UI
{
    public class PausePanelUI : PanelUI
    {
        [SerializeField] private Button restartButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button quitButton;

        private void Start()
        {
            restartButton.onClick.AddListener(OnRestartButtonClick);
            resumeButton.onClick.AddListener(OnResumeButtonClick);
            quitButton.onClick.AddListener(OnQuitButtonClick);
        }

        private void OnRestartButtonClick()
        {
            Hide();
            GameManager.Instance.ResetGame();
        }

        private void OnResumeButtonClick()
        {
            Hide();
            GameManager.Instance.ResumeGame();
        }

        private void OnQuitButtonClick()
        {
            Hide();
            GameManager.Instance.ChangeState(GameState.GameOver);
        }

        public override void Show(Action onShowCallback = null)
        {
            gameObject.SetActive(true);
        }

        public override void Hide(Action onHideCallback = null)
        {
            gameObject.SetActive(false);
        }
    }
}