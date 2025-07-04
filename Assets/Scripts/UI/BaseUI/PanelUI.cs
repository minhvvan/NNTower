using System;
using UnityEngine;

namespace UI.BaseUI
{
    public abstract class PanelUI: MonoBehaviour
    {
        [SerializeField] protected RectTransform rectTransform;
        
        public abstract void Show(Action onShowCallback = null);
        public abstract void Hide(Action onHideCallback = null);
    }
}