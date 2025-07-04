using System;
using DG.Tweening;
using UnityEngine;

namespace Utils
{
    public static class UIAnimationUtil
    {
        public static void SlideInRight(RectTransform rectTransform, float duration = 0.2f, Action callback = null)
        {
            rectTransform.gameObject.SetActive(true);
            var position = rectTransform.anchoredPosition;

            rectTransform.DOAnchorPosX(Screen.width, 0f);
            rectTransform.DOAnchorPosX(position.x, duration).
                SetEase(Ease.Linear).
                OnComplete(() => callback?.Invoke());
        }
        
        public static void SlideOutRight(RectTransform rectTransform, float duration = 0.2f, Action callback = null)
        {
            var position = rectTransform.anchoredPosition;
            
            rectTransform.DOAnchorPosX(Screen.width, duration).
                SetEase(Ease.Linear).
                OnComplete(() =>
                {
                    //원상 복구
                    rectTransform.anchoredPosition = position;
                    rectTransform.gameObject.SetActive(false);
                    callback?.Invoke();
                });
        }
        
        public static void PopupShow(RectTransform rectTransform, float duration = 0.2f, Action callback = null)
        {
            rectTransform.gameObject.SetActive(true);
            var originScale = rectTransform.localScale;

            rectTransform.DOScale(0f, 0f);
            rectTransform.DOScale(originScale, duration).
                SetEase(Ease.OutBack).
                OnComplete(() => callback?.Invoke());
        }
        
        public static void PopupHide(RectTransform rectTransform, float duration = 0.2f, Action callback = null)
        {
            var originScale = rectTransform.localScale;

            rectTransform.DOScale(0f, duration).
                SetEase(Ease.InBack).
                OnComplete(() =>
                {
                    rectTransform.localScale = originScale;
                    rectTransform.gameObject.SetActive(false);
                    callback?.Invoke();
                });
        }
    }
}