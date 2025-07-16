using System;
using Managers;
using UnityEngine;
using Utils;

namespace Timer
{
    public class GameTimer :  MonoBehaviour
    {
        [SerializeField, Tooltip("초단위")] private float maxTime;
        [SerializeField, Tooltip("강조 시간")] private float alertTime;
        
        private float _currentTime;
        private bool _isRunning;
        private bool _isExpired;
        private bool _isPlayedSfx;

        private void Start()
        {
            _isRunning = false;
            _isExpired = false;
        }

        public void ResetTimer()
        {
            _currentTime = maxTime;
            _isExpired = false;
            _isPlayedSfx = false;
            
            EventManager.Instance.TriggerEvent(GameEvents.TimerProgress, _currentTime/maxTime);
            ResumeTimer();
        }

        public void PauseTimer()
        {
            _isRunning = false;
        }

        public void ResumeTimer()
        {
            _isRunning = true;
        }

        private void Update()
        {
            if(_isRunning) 
            {
                _currentTime -= Time.deltaTime;
                EventManager.Instance.TriggerEvent(GameEvents.TimerProgress, _currentTime/maxTime);
                if (_currentTime <= alertTime && !_isPlayedSfx)
                {
                    _isPlayedSfx = true;
                    SoundManager.Instance.PlaySfx(Constants.SoundName.Time30Alert);
                    EventManager.Instance.TriggerEvent(GameEvents.Time30Alert);
                }
                
                if (_currentTime <= 0 && !_isExpired)
                {
                    _isExpired = true;
                    EventManager.Instance.TriggerEvent(GameEvents.TimerExpired);
                }
            }
        }
    }
}