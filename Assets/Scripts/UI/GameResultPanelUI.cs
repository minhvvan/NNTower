using System;
using Managers;
using TMPro;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Utils;

namespace UI
{
    public class GameResultPanelUI : PopupPanelUI
    {
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button openLeaderBoardButton;
        [SerializeField] private TMP_Text currentScoreText;
        [SerializeField] private TMP_Text bestScoreText;

        private int _currentScore;
        
        private void Start()
        {
            restartButton.onClick.AddListener(OnRestartButtonClick);
            mainMenuButton.onClick.AddListener(OnMainMenuButtonClick);
            openLeaderBoardButton.onClick.AddListener(OnLeaderBoardButtonClick);
        }

        private void OnRestartButtonClick()
        {
            Hide();
            GameManager.Instance.ResetGame();
        }
        
        private void OnLeaderBoardButtonClick()
        {
            NativeBridge.OpenLeaderBoard();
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
            
            bestScoreText.text = highScore.ToString("N0");
            currentScoreText.text = currentScore.ToString("N0");
        }
    }
}