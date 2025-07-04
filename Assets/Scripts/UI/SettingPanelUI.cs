using System;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SettingPanelUI : PanelUI
    {
        [SerializeField] private Button exitBtn;

        private void Start()
        {
            exitBtn.onClick.AddListener(OnExitButtonClick);
        }

        private void OnExitButtonClick()
        {
            Hide();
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