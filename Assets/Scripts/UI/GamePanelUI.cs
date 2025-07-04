using System;
using Managers;
using TMPro;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utils;

namespace UI
{
    public class BtnData
    {
        public float horizontal;
        public bool rotate;
        
    }
    public class GamePanelUI : PanelUI
    {
        [SerializeField] Button leftMoveBtn;
        [SerializeField] Button rightMoveBtn;
        [SerializeField] Button rotationBtn;
        [SerializeField] Button dropBtn;
        
        [SerializeField] TMP_Text MaxHeightText;
        [SerializeField] TMP_Text MaxCountText;
        
        [SerializeField] private RectTransform rectTransform;

        public override void Show(Action callback = null)
        {
            UIAnimationUtil.SlideInRight(rectTransform, .2f, callback);
        }

        public override void Hide(Action callback = null)
        {
            UIAnimationUtil.SlideOutRight(rectTransform, .2f, callback);
        }

        private void Start()
        {
            RegisterButtonEvents();
            EventManager.Instance.AddListener(GameEvents.MaxHeightUpdate, UpdateMaxHeight);
            EventManager.Instance.AddListener(GameEvents.MaxCountUpdate, UpdateMaxCount);
        }

        private void RegisterButtonEvents()
        { 
            AddPointerEvents(leftMoveBtn.gameObject, () => EventManager.Instance.TriggerEvent(GameEvents.MoveBtnClicked, 
                -1), () => EventManager.Instance.TriggerEvent(GameEvents.MoveBtnClicked, 0));
            AddPointerEvents(rightMoveBtn.gameObject, () => EventManager.Instance.TriggerEvent(GameEvents.MoveBtnClicked, 
                1), () => EventManager.Instance.TriggerEvent(GameEvents.MoveBtnClicked, 0));
            AddPointerEvents(rotationBtn.gameObject, () => EventManager.Instance.TriggerEvent(GameEvents.RotationBtnClicked, 
                true), () => EventManager.Instance.TriggerEvent(GameEvents.RotationBtnClicked, false));
            dropBtn.onClick.AddListener(() => EventManager.Instance.TriggerEvent(GameEvents.DropBtnClicked));
        }

        private void AddPointerEvents(GameObject obj, Action onDown, Action onUp)
        {
            EventTrigger trigger = obj.GetComponent<EventTrigger>() ?? obj.AddComponent<EventTrigger>();

            var downEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            downEntry.callback.AddListener((_) => onDown?.Invoke());

            var upEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            upEntry.callback.AddListener((_) => onUp?.Invoke());

            trigger.triggers.Add(downEntry);
            trigger.triggers.Add(upEntry);
        }

        private void UpdateMaxHeight(float height)
        {
            MaxHeightText.text = "MaxHeight : " + height.ToString("0.00");
        }

        private void UpdateMaxCount(int count)
        {
            MaxCountText.text = "MaxCount : " + count;
        }
    }
}