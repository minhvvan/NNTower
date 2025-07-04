using System;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.UI;
using Utils;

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
            UIAnimationUtil.PopupShow(rectTransform, 0.2f, onShowCallback);
        }

        public override void Hide(Action onHideCallback = null)
        {
            UIAnimationUtil.PopupHide(rectTransform, 0.2f, onHideCallback);
        }
    }
}