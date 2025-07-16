using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Elements
{
    public class GradientSwitch : MonoBehaviour
    {
        [SerializeField] private Button switchButton;
        [SerializeField] private Image switchButtonImage;
        [SerializeField] private Image switchBackGroundImage;
        [SerializeField] private Image onTextImage;
        [SerializeField] private Image offTextImage;
        [SerializeField] private RectTransform switchCapRect;

        public Action<bool> onSwitchValueChanged;
        
        [Header("Red Gradient Theme")]
        public Color redStartColor = new Color(1f, 0.4f, 0.4f, 1f);      // 빨간 테마 위쪽
        public Color redEndColor = new Color(0.8f, 0f, 0f, 1f);     // 빨간 테마 아래쪽
        public Color redBGColor = new Color(0.8f, 0f, 0f, 1f);     // 빨간 테마 아래쪽
    
        [Header("Black Gradient Theme")]
        public Color blackStartColor = new Color(0.5f, 0.5f, 0.5f, 1f);  // 검은 테마 위쪽
        public Color blackEndColor = new Color(0f, 0f, 0f, 1f);     // 검은 테마 아래쪽
        public Color blackBGColor = new Color(0.8f, 0f, 0f, 1f);     // 빨간 테마 아래쪽
    
        [Header("Animation Settings")]
        public float switchDuration = 0.5f;
        public Ease easeType = Ease.OutQuad;
        
        [Header("Anchor Positions")]
        [Range(0f, 1f)] public float leftAnchorX = 0.2f;   // 왼쪽 위치
        [Range(0f, 1f)] public float rightAnchorX = 0.8f;  // 오른쪽 위치
        public float switchCapWidth = 0.6f;  // 스위치 캡 너비

        private bool _isOn;
        
        private static readonly int StartColorProperty = Shader.PropertyToID("_StartColor");
        private static readonly int EndColorProperty = Shader.PropertyToID("_EndColor");
        
        // Color
        private Material _material;
        private Color _currentTopColor;
        private Color _currentBottomColor;
        private Sequence _switchColorSequence;
        private Tween _backgroundColorTween;
        
        // Anim
        private Tween _switchTween;
        
        private void Awake()
        {
            _isOn = true;
            
            _material = new Material(switchButtonImage.material);
            switchButtonImage.material = _material;
            switchCapRect = switchButtonImage.rectTransform;
        
            // 초기 색상 설정
            _currentTopColor = _isOn ? redStartColor : blackStartColor;
            _currentBottomColor = _isOn ? redEndColor : blackEndColor;
            SetGradientColors(_currentTopColor, _currentBottomColor);
            
            switchButton.onClick.AddListener(OnSwitchButtonClick);
        }

        public void SetSwitch(bool isOn)
        {
            if (isOn)
            {
                switchBackGroundImage.color = redBGColor;
                SetGradientColors(redStartColor, redEndColor);
                SetAnchorX(leftAnchorX);
            }
            else
            {
                switchBackGroundImage.color = blackBGColor;
                SetGradientColors(blackStartColor, blackEndColor);
                SetAnchorX(rightAnchorX);
            }

            _isOn = isOn;
        }

        private void OnSwitchButtonClick()
        {
            if (_isOn)
            {
                // To Off
                ChangeSwitchColor(blackStartColor, blackEndColor);
                ChangeBackgroundColor(blackBGColor);
                AnimateSwitch(false);
                SoundManager.Instance.PlaySfx(Constants.SoundName.SwitchOff);
            }
            else
            {
                // To On
                ChangeSwitchColor(redStartColor, redEndColor);
                ChangeBackgroundColor(redBGColor);
                AnimateSwitch(true);
                SoundManager.Instance.PlaySfx(Constants.SoundName.SwitchOn);
            }
            
            _isOn = !_isOn;
            onSwitchValueChanged?.Invoke(_isOn);
        }

        private void ChangeBackgroundColor(Color targetColor)
        {
            if (_backgroundColorTween != null && _backgroundColorTween.IsActive())
            {
                _backgroundColorTween.Kill();
            }
            
            _backgroundColorTween = switchBackGroundImage.DOColor(targetColor, switchDuration).SetEase(easeType);
        }

        private void AnimateSwitch(bool on)
        {
            if (_switchTween != null && _switchTween.IsActive())
            {
                _switchTween.Kill();
            }
        
            float targetAnchor = on ? leftAnchorX : rightAnchorX;
        
            _switchTween = DOTween.To(
                () => switchCapRect.anchorMin.x,
                (value) => SetAnchorX(value),
                targetAnchor,
                switchDuration
            ).SetEase(easeType);
        }
    
        private void SetAnchorX(float anchorX)
        {
            Vector2 anchorMin = switchCapRect.anchorMin;
            Vector2 anchorMax = switchCapRect.anchorMax;
        
            anchorMin.x = anchorX;
            anchorMax.x = anchorX + switchCapWidth;
        
            switchCapRect.anchorMin = anchorMin;
            switchCapRect.anchorMax = anchorMax;
        }

        private void ChangeSwitchColor(Color startColor, Color endColor)
        {
            if (_switchColorSequence != null && _switchColorSequence.IsActive())
            {
                _switchColorSequence.Kill();
            }
            
            _switchColorSequence = DOTween.Sequence();
            
            // Top Color 트위닝
            _switchColorSequence.Join(
                DOTween.To(
                    () => _currentTopColor,
                    (color) => {
                        _currentTopColor = color;
                        SetGradientColors(_currentTopColor, _currentBottomColor);
                    },
                    startColor,
                    switchDuration
                ).SetEase(easeType)
            );
        
            // Bottom Color 트위닝 (동시에 실행)
            _switchColorSequence.Join(
                DOTween.To(
                    () => _currentBottomColor,
                    (color) => {
                        _currentBottomColor = color;
                        SetGradientColors(_currentTopColor, _currentBottomColor);
                    },
                    endColor,
                    switchDuration
                ).SetEase(easeType)
            );
        
            // 시퀀스 시작
            _switchColorSequence.Play();
        }

        void SetGradientColors(Color topColor, Color bottomColor)
        {
            if (_material != null)
            {
                _material.SetColor(StartColorProperty, topColor);
                _material.SetColor(EndColorProperty, bottomColor);
            }
        }
    }
}