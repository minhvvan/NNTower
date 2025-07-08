using System;
using DG.Tweening;
using UnityEngine;

namespace UI.BaseUI
{
    public abstract class PanelUI: MonoBehaviour
    {
        [SerializeField] protected RectTransform rectTransform;
        
        public abstract void Show(Action onShowCallback = null);
        public abstract void Hide(Action onHideCallback = null);

        protected virtual void OnDestroy()
        {
            rectTransform.DOKill();
        }
    }
}