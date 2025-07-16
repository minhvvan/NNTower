using System;
using DG.Tweening;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI
{
    public class ItemPanelUI : PanelUI
    {
        [SerializeField] private ItemType itemType;
        [SerializeField] private Button useButton;
        [SerializeField] private Button useToAdButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Image backBlurImage;

        [SerializeField] private float fadeTime;
        
        private void Start()
        {
            useButton.onClick.AddListener(OnUseButtonClicked);
            useToAdButton.onClick.AddListener(OnUseToAdButtonClicked);
            quitButton.onClick.AddListener(OnQuitButtonClicked);
        }

        public override void Show(Action onShowCallback = null)
        {
            GameManager.Instance.GetTimer().PauseTimer();
            gameObject.SetActive(true);
            backBlurImage.color = new Color(0,0,0,0f);
            backBlurImage.DOFade(.6f, fadeTime);
                
            if (GameManager.Instance.GetItemController().GetItemNum(itemType) > 0)
            {
                useButton.gameObject.SetActive(true);
                useToAdButton.gameObject.SetActive(false);
            }
            else
            {
                useButton.gameObject.SetActive(false);
                useToAdButton.gameObject.SetActive(true);
            }
            
            UIAnimationUtil.PopupShow(rectTransform, 0.2f, onShowCallback);
        }

        public override void Hide(Action onHideCallback = null)
        {
            UIAnimationUtil.PopupHide(rectTransform, 0.2f, onHideCallback);
            
            GameManager.Instance.GetTimer().ResumeTimer();
        }

        private void HideWithFade()
        {
            Hide(() =>
            {
                backBlurImage.DOFade(0f,  fadeTime).OnComplete(() =>
                {
                    gameObject.SetActive(false);
                });
            });
        }

        private void OnUseButtonClicked()
        {
            HideWithFade();
            GameManager.Instance.GetItemController().UseItem(itemType);
        }
        private void OnUseToAdButtonClicked()
        {
            HideWithFade();
            //광고 적용 후
            AdsManager.Instance.ShowRewardedAd(()=>
            {
                GameManager.Instance.GetItemController().UseItem(itemType);
            });
        }
        private void OnQuitButtonClicked()
        {
            HideWithFade();
        }
    }
}