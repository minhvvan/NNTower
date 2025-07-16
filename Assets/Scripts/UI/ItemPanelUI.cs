using System;
using DG.Tweening;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI
{
    public class ItemPanelUI : PopupPanelUI
    {
        [SerializeField] private ItemType itemType;
        [SerializeField] private Button useButton;
        [SerializeField] private Button useToAdButton;
        [SerializeField] private Button quitButton;
        
        private void Start()
        {
            useButton.onClick.AddListener(OnUseButtonClicked);
            useToAdButton.onClick.AddListener(OnUseToAdButtonClicked);
            quitButton.onClick.AddListener(OnQuitButtonClicked);
        }

        public override void Show(Action onShowCallback = null)
        {
            GameManager.Instance.GetTimer().PauseTimer();
            
            base.Show(onShowCallback);
                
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
        }

        public override void Hide(Action onHideCallback = null)
        {
            base.Hide(onHideCallback);
            
            GameManager.Instance.GetTimer().ResumeTimer();
        }

        private void OnUseButtonClicked()
        {
            Hide();
            GameManager.Instance.GetItemController().UseItem(itemType);
        }
        private void OnUseToAdButtonClicked()
        {
            Hide();
            //광고 적용 후
            AdsManager.Instance.ShowRewardedAd(()=>
            {
                GameManager.Instance.GetItemController().UseItem(itemType);
            });
        }
        private void OnQuitButtonClicked()
        {
            Hide();
        }
    }
}