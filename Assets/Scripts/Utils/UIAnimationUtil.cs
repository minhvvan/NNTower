using System;
using DG.Tweening;
using UnityEngine;

namespace Utils
{
    public static class UIAnimationUtil
    {
        public static void SlideInRight(RectTransform rectTransform, float duration = 0.2f, Action callback = null)
        {
            // 표시
            rectTransform.gameObject.SetActive(true);
            
            // 기존 위치 캐싱
            var position = rectTransform.anchoredPosition;

            //오른쪽 끝으로 이동
            rectTransform.DOAnchorPosX(Screen.width, 0f);
            
            // Slide-In
            rectTransform.DOAnchorPosX(position.x, duration).
                SetEase(Ease.Linear).
                OnComplete(() => callback?.Invoke());
        }
        
        public static void SlideOutRight(RectTransform rectTransform, float duration = 0.2f, Action callback = null)
        {
            // 기존 위치 캐싱
            var position = rectTransform.anchoredPosition;
            
            //오른쪽 끝으로 Slide-Out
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
            // 기존 스케일 캐싱
            rectTransform.gameObject.SetActive(true);
            var originScale = rectTransform.localScale;

            rectTransform.DOScale(0f, 0f);
            
            // Popup-Show
            rectTransform.DOScale(originScale, duration).
                SetEase(Ease.OutBack).
                OnComplete(() => callback?.Invoke());
        }
        
        public static void PopupHide(RectTransform rectTransform, float duration = 0.2f, Action callback = null)
        {
            // 기존 스케일 캐싱
            var originScale = rectTransform.localScale;

            // Popup-Hide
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