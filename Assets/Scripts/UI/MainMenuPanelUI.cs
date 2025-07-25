using System;
using DG.Tweening;
using UI.BaseUI;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MainMenuPanelUI : PanelUI
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingButton;
        [SerializeField] private Button leaderBoardButton;
        [SerializeField] private Image logoImage;

        private Sequence _logoSequence;
        private bool _hasPlayedAnimation = false;

        private void Start()
        {
            if (!_hasPlayedAnimation)
            {
                _hasPlayedAnimation = true;
                PlayIntroAnimation();
            }
            
            startButton.onClick.AddListener(OnStartButtonClick);
            settingButton.onClick.AddListener(OnSettingButtonClick);
            leaderBoardButton.onClick.AddListener(OnOpenLeaderBoardButtonClick);
        }

        private void OnStartButtonClick()
        {
            GameManager.Instance.ChangeState(GameState.GamePlay);
        }
        
        private void OnSettingButtonClick()
        {
            UIManager.Instance.ShowPanel(Constants.UIName.SettingsPanelUI);
        }

        private void OnOpenLeaderBoardButtonClick()
        {
            NativeBridge.OpenLeaderBoard();
        }

        public override void Show(Action onShowCallback = null)
        {
            gameObject.SetActive(true);
            onShowCallback?.Invoke();
        }

        public override void Hide(Action onHideCallback = null)
        {
            gameObject.SetActive(false);
            onHideCallback?.Invoke();
        }

        private void PlayIntroAnimation()
        {
            // 데이터 로드
            var data = GameManager.Instance.Data;
            
            // 초기 상태 설정
            var startButtonRect = startButton.GetComponent<RectTransform>();
            var settingButtonRect = settingButton.GetComponent<RectTransform>();
            var leaderBoardButtonRect = leaderBoardButton.GetComponent<RectTransform>();
            
            startButtonRect.localScale = Vector3.zero;
            settingButtonRect.localScale = Vector3.zero;
            leaderBoardButtonRect.localScale = Vector3.zero;
        
            var originLogoPos = logoImage.rectTransform.anchoredPosition;
            logoImage.rectTransform.anchoredPosition = new Vector2(originLogoPos.x, Screen.height);

            // 애니메이션 시퀀스
            _logoSequence = DOTween.Sequence();
            _logoSequence.Append(logoImage.rectTransform.DOAnchorPosY(originLogoPos.y, 1f).SetEase(Ease.OutBounce))
                .InsertCallback(0.5f, () =>
                {
                    if (!data.BgmMute)
                    {
                        SoundManager.Instance.PlaySfx(Constants.SoundName.IntroMeow);
                    }
                })
                .Append(startButtonRect.DOScale(1f, .8f).SetEase(Ease.OutBack))
                .Join(leaderBoardButtonRect.DOScale(1f, .8f).SetEase(Ease.OutBack))
                .Join(settingButtonRect.DOScale(1f, .8f).SetEase(Ease.OutBack))
                .OnComplete(() =>
                {
                    SoundManager.Instance.PlayBgm(Constants.SoundName.BGM, .3f);
                });
        }
        
        protected override void OnDestroy()
        {
            base.OnDestroy();
            
            // DOTween 시퀀스 정리 (완료되지 않은 애니메이션도 즉시 종료)
            if (_logoSequence != null && _logoSequence.IsActive())
            {
                _logoSequence.Kill();
            }
    
            // 버튼 이벤트 리스너 제거
            if (startButton != null)
                startButton.onClick.RemoveListener(OnStartButtonClick);
            if (settingButton != null)
                settingButton.onClick.RemoveListener(OnSettingButtonClick);
        }
    }
}