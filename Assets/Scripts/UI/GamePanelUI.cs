using System;
using DG.Tweening;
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
        
        [SerializeField] private Button pauseButton;
        
        [Header("Text")]
        [SerializeField] private TMP_Text currentScoreText;
        [SerializeField] private TMP_Text maxScoreText;
        [SerializeField] private TMP_Text deleteModeText;
        
        [Header("Timer")]
        [SerializeField] private Slider timerSlider;
        [SerializeField] private Color timerHighlightColor;

        private Sequence _timerHighlightSequence;
        
        public override void Show(Action callback = null)
        {
            rectTransform.gameObject.SetActive(true);
            ResetTimerImage();
            callback?.Invoke();
            SetMaxScore();
        }

        public override void Hide(Action callback = null)
        {
            rectTransform.gameObject.SetActive(false);
            callback?.Invoke();
        }

        private void Start()
        {
            RegisterButtonEvents();
            EventManager.Instance.AddListener(GameEvents.SetMaxScore, SetMaxScore);
            EventManager.Instance.AddListener(GameEvents.UpdateScore, UpdateScore);
            pauseButton.onClick.AddListener(() => {GameManager.Instance.PauseGame();});
            
            // Timer Binding
            EventManager.Instance.AddListener(GameEvents.TimerProgress, UpdateTimer);
            EventManager.Instance.AddListener(GameEvents.Time30Alert, HighlightTimer);

            deleteModeText.transform.DOScale(1.1f, 1f).SetLoops(-1, LoopType.Yoyo);
            EventManager.Instance.AddListener(GameEvents.DeleteModeActivated, DeleteModeTextActivate);
            
            //드랍중에 일시정지 방지
            EventManager.Instance.AddListener(GameEvents.DropBtnClicked,() =>
                SetEnablePauseButton(false));
            EventManager.Instance.AddListener(GameEvents.NewBlockSpawned,()=>
                SetEnablePauseButton(true));
            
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
        
        private void UpdateTimer(float sliderValue)
        {
            //타이머 보이는 만큼으로 밸류 값 조정
            timerSlider.value = sliderValue*0.92f+0.08f;
        }
        
        private void HighlightTimer()
        {
            if (_timerHighlightSequence != null && _timerHighlightSequence.IsActive())
            {
                ResetTimerImage();
            }

            if (timerSlider.fillRect.TryGetComponent<Image>(out var fillImage))
            {
                _timerHighlightSequence = DOTween.Sequence()
                    .Append(timerSlider.transform.DOScale(1.05f, 0.2f))
                    .Join(fillImage.DOColor(timerHighlightColor, 0.2f))
                    .SetLoops(4, LoopType.Yoyo)
                    .SetEase(Ease.InOutSine);
            }
        }

        private void ResetTimerImage()
        {
            if (timerSlider.fillRect.TryGetComponent<Image>(out var fillImage))
            {
                fillImage.color = Color.white;
                timerSlider.transform.localScale = Vector3.one;
            }
            
            _timerHighlightSequence.Kill();
        }

        private void SetMaxScore()
        {
            var data = GameManager.Instance.Data;
            if(data == null) return;
            maxScoreText.text =  data.MaxScore.ToString("N0");
        }

        private void UpdateScore(int score)
        {
            currentScoreText.text = score.ToString("N0");
        }

        private void DeleteModeTextActivate(bool activate)
        {
            deleteModeText.enabled = activate;
        }
        
        private void SetEnablePauseButton(bool enable)
        {
            pauseButton.interactable = enable;
        }
    }
}