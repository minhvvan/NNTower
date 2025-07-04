using System;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MainMenuPanelUI : PanelUI
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingButton;

        private void Start()
        {
            startButton.onClick.AddListener(OnStartButtonClick);
            settingButton.onClick.AddListener(OnSettingButtonClick);
        }

        private void OnStartButtonClick()
        {
            GameManager.Instance.ChangeState(GameState.GamePlay);
        }
        
        private void OnSettingButtonClick()
        {
            UIManager.Instance.ShowPanel(Constants.UIName.SettingsPanelUI);
        }

        public override void Show(Action onShowCallback = null)
        {
            gameObject.SetActive(true);
            onShowCallback?.Invoke();
        }

        public override void Hide(Action onHideCallback = null)
        {
            gameObject.SetActive(false);
            onHideCallback?.Invoke();
        }
    }
}