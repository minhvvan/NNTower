using System;
using DG.Tweening;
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
        [SerializeField] private Image backBlurImage;

        [SerializeField] private float fadeTime;
        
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
            Hide(() =>
            {
                backBlurImage.DOFade(0f,  fadeTime).OnComplete(() =>
                {
                    gameObject.SetActive(false);
                });
            });
        }

        public override void Show(Action onShowCallback = null)
        {
            gameObject.SetActive(true);
            
            backBlurImage.color = new Color(0,0,0,0f);
            backBlurImage.DOFade(.6f, fadeTime);
            
            UIAnimationUtil.PopupShow(rectTransform, 0.2f, onShowCallback);
        }

        public override void Hide(Action onHideCallback = null)
        {
            UIAnimationUtil.PopupHide(rectTransform, 0.2f, onHideCallback);
        }
    }
}