using System;
using Managers;
using UnityEngine;
using Utils;

namespace Timer
{
    public class GameTimer :  MonoBehaviour
    {
        [SerializeField, Tooltip("초단위")] private float maxTime;
        
        private float _currentTime;
        private bool _isRunning;

        private void Start()
        {
            _isRunning = false;
        }

        public void ResetTimer()
        {
            _currentTime = maxTime;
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
            }
        }
    }
}