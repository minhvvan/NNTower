using System;
using Managers;
using TMPro;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI
{
    public class GameResultPanelUI : PanelUI
    {
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button scoreShareButton;
        [SerializeField] private TMP_Text currentScoreText;
        [SerializeField] private TMP_Text bestScoreText;

        private int _currentScore;
        
        private void Start()
        {
            restartButton.onClick.AddListener(OnRestartButtonClick);
            mainMenuButton.onClick.AddListener(OnMainMenuButtonClick);
            scoreShareButton.onClick.AddListener(OnScoreShareButtonClick);
        }

        private void OnRestartButtonClick()
        {
            Hide();
            GameManager.Instance.ResetGame();
        }
        
        private void OnScoreShareButtonClick()
        {
            NativeBridge.ShareScore(_currentScore);
        }

        private void OnMainMenuButtonClick()
        {
            Hide();
            GameManager.Instance.ChangeState(GameState.MainMenu);
        }

        public void OnGameOver(int currentScore)
        {
            var highScore = GameManager.Instance.Data.MaxScore;
            _currentScore = currentScore;

            if (_currentScore > highScore)
            {
                SoundManager.Instance.PlaySfx(Constants.SoundName.AchieveHighScore);
                highScore =  _currentScore;
            }
            else
            {
                SoundManager.Instance.PlaySfx(Constants.SoundName.GameOver);
            }
            
            bestScoreText.text = highScore.ToString();
            currentScoreText.text = currentScore.ToString();
        }
        
        public override void Show(Action onShowCallback = null)
        {
            UIAnimationUtil.PopupShow(rectTransform, 0.2f, onShowCallback);
        }

        public override void Hide(Action onHideCallback = null)
        {
            UIAnimationUtil.PopupHide(rectTransform, 0.2f, onHideCallback);
        }
    }
}