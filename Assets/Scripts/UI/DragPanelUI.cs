using System;
using Managers;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace UI
{
    public class DragPanelUI : PanelUI, IDragHandler, IBeginDragHandler, IEndDragHandler
    {
        private float _prevY;

        public void OnBeginDrag(PointerEventData eventData)
        {
            _prevY = eventData.position.y;
        }

        public void OnDrag(PointerEventData eventData)
        {
            float currentY = eventData.position.y;
            float deltaY = currentY - _prevY;

            _prevY = currentY;

            // 델타Y를 이벤트로 트리거
            EventManager.Instance.TriggerEvent(GameEvents.PanelDragY, deltaY);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            //드래그 종료
        }

        public override void Show(Action onShowCallback = null)
        {
        }

        public override void Hide(Action onHideCallback = null)
        {
        }
    }
}