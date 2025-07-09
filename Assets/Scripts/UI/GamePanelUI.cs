using System;
using Managers;
using TMPro;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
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
        [Header("Buttons")]
        [SerializeField] private Button leftMoveBtn;
        [SerializeField] private Button rightMoveBtn;
        [SerializeField] private Button rotationBtn;
        [SerializeField] private Button dropBtn;
        
        [Header("Text")]
        [SerializeField] private TMP_Text CurrentMaxHeightText;
        [SerializeField] private TMP_Text CurrentMaxCountText;
        [SerializeField] private TMP_Text CurrentScoreText;
        [SerializeField] private TMP_Text MaxScoreText;
        
        [Header("Timer")]
        [SerializeField] private Slider timerSlider;
        
        public override void Show(Action callback = null)
        {
            UIAnimationUtil.SlideInRight(rectTransform, .2f, callback);
            SetMaxScore();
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
            EventManager.Instance.AddListener(GameEvents.SetMaxScore, SetMaxScore);
            EventManager.Instance.AddListener(GameEvents.UpdateScore, UpdateScore);
            
            // Timer Binding
            EventManager.Instance.AddListener(GameEvents.TimerProgress, UpdateTimer);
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
            CurrentMaxHeightText.text = "MaxHeight : " + height.ToString("0.00");
        }

        private void UpdateMaxCount(int count)
        {
            CurrentMaxCountText.text = "MaxCount : " + count;
        }
        
        private void UpdateTimer(float sliderValue)
        {
            //TODO: 비율에 따라 색상 변경
            timerSlider.value = sliderValue;
        }

        private void SetMaxScore()
        {
            var data = GameManager.Instance.Data;
            if(data == null) return;
            MaxScoreText.text =  data.MaxScore.ToString();
        }

        private void UpdateScore(int score)
        {
            CurrentScoreText.text = score.ToString();
        }
    }
}