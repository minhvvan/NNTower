using System;
using DG.Tweening;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI
{
    public class PausePanelUI : PanelUI
    {
        [Header("Settings")]
        [SerializeField] private Button sfxSettingButton;
        [SerializeField] private Button bgmSettingButton;
        [SerializeField] private Image sfxSettingButtonIcon;
        [SerializeField] private Image bgmSettingButtonIcon;
        
        [Header("Buttons")]
        [SerializeField] private Button restartButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button quitButton;

        [Header("Icon")]
        [SerializeField] private Sprite offSfxIcon;
        [SerializeField] private Sprite offBgmIcon;
        [SerializeField] private Sprite onSfxIcon;
        [SerializeField] private Sprite onBgmIcon;
        
        [SerializeField] private Image backBlurImage;
        [SerializeField] private float fadeDuration;

        private void Start()
        {
            sfxSettingButton.onClick.AddListener(OnSfxSettingButtonClick);
            bgmSettingButton.onClick.AddListener(OnBgmSettingButtonClick);
            
            restartButton.onClick.AddListener(OnRestartButtonClick);
            resumeButton.onClick.AddListener(OnResumeButtonClick);
            quitButton.onClick.AddListener(OnQuitButtonClick);
            
            var data = GameManager.Instance.Data;
            if(data.SfxMute) sfxSettingButtonIcon.sprite = offSfxIcon;
            if(data.BgmMute) bgmSettingButtonIcon.sprite = offBgmIcon;
        }

        private void OnSfxSettingButtonClick()
        {
            if (GameManager.Instance.Data.SfxMute)
            {
                // To On
                sfxSettingButtonIcon.sprite = onSfxIcon;
            }
            else
            {
                // To Off
                sfxSettingButtonIcon.sprite = offSfxIcon;
            }

            GameManager.Instance.Data.SfxMute = !GameManager.Instance.Data.SfxMute;
            GameManager.Instance.SaveGameData();
            
            SoundManager.Instance.SetSfxMute(GameManager.Instance.Data.SfxMute);
        }

        private void OnBgmSettingButtonClick()
        {
            if (GameManager.Instance.Data.BgmMute)
            {
                // To On
                bgmSettingButtonIcon.sprite = onBgmIcon;
            }
            else
            {
                // To Off
                bgmSettingButtonIcon.sprite = offBgmIcon;
            }

            GameManager.Instance.Data.BgmMute = !GameManager.Instance.Data.BgmMute;
            GameManager.Instance.SaveGameData();
            
            SoundManager.Instance.SetBgmMute(GameManager.Instance.Data.BgmMute);
        }

        private void OnRestartButtonClick()
        {
            Hide(FadeOutBackBlur);
            GameManager.Instance.ResetGame();
        }

        private void OnResumeButtonClick()
        {
            Hide(FadeOutBackBlur);
            GameManager.Instance.ResumeGame();
        }

        private void OnQuitButtonClick()
        {
            Hide(FadeOutBackBlur);
            GameManager.Instance.ChangeState(GameState.GameOver);
        }

        private void FadeOutBackBlur()
        {
            backBlurImage.DOFade(0f, fadeDuration).OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }

        public override void Show(Action onShowCallback = null)
        {
            transform.gameObject.SetActive(true);
            backBlurImage.color = new Color(0f, 0f, 0f, 0f);
            backBlurImage.DOFade(.6f, fadeDuration);
            
            UIAnimationUtil.PopupShow(rectTransform, 0.2f, onShowCallback);
        }

        public override void Hide(Action onHideCallback = null)
        {
            UIAnimationUtil.PopupHide(rectTransform, 0.2f, onHideCallback);
        }
    }
}