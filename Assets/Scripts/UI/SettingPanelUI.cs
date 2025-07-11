using System;
using UI.BaseUI;
using UI.Elements;
using UnityEngine;
using UnityEngine.UI;
using Utils;
using VFolders.Libs;

namespace UI
{
    public class SettingPanelUI : PanelUI
    {
        [SerializeField] private Button exitBtn;
        [SerializeField] private GradientSwitch sfxSwitch;
        [SerializeField] private GradientSwitch bgmSwitch;

        private void Start()
        {
            var data = GameManager.Instance.Data;
            if (data.BgmMute) bgmSwitch.SetSwitch(false);
            if (data.SfxMute) bgmSwitch.SetSwitch(false);
            
            exitBtn.onClick.AddListener(OnExitButtonClick);
            sfxSwitch.onSwitchValueChanged += OnSfxSwitchChanged;
            bgmSwitch.onSwitchValueChanged += OnBgmSwitchChanged;
        }

        private void OnSfxSwitchChanged(bool isOn)
        {
            SoundManager.Instance.SetSfxMute(!isOn);
            GameManager.Instance.Data.SfxMute = !isOn;
            GameManager.Instance.SaveGameData();
        }

        private void OnBgmSwitchChanged(bool isOn)
        {
            SoundManager.Instance.SetBgmMute(!isOn);
            GameManager.Instance.Data.BgmMute = !isOn;
            GameManager.Instance.SaveGameData();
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