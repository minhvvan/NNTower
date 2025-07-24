using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI.BaseUI
{
    public abstract class PopupPanelUI: PanelUI
    {
        [SerializeField] protected Image backBlurImage;
        [SerializeField] protected float fadeTime;

        public override void Show(Action onShowCallback = null)
        {
            gameObject.SetActive(true);
            
            backBlurImage.color = new Color(0,0,0,0f);
            backBlurImage.DOFade(.95f, fadeTime);
            
            UIAnimationUtil.PopupShow(rectTransform, 0.2f, onShowCallback);
        }

        public override void Hide(Action onHideCallback = null)
        {
            UIAnimationUtil.PopupHide(rectTransform, 0.2f, () =>
            {
                backBlurImage.DOFade(0f,  fadeTime).OnComplete(() =>
                {
                    gameObject.SetActive(false);
                });
                
                onHideCallback?.Invoke();
            });
        }

        protected virtual void OnDestroy()
        {
            rectTransform.DOKill();
        }
    }
}