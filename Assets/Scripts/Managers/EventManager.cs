using System;
using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace Managers
{
    public class EventManager : Singleton<EventManager>
    {
        private Dictionary<string, Delegate> _events = new Dictionary<string, Delegate>();

        // 매개변수 없는 이벤트 리스너 추가
        public void AddListener(EventKey eventKey, Action listener)
        {
            if (!_events.TryAdd(eventKey.Name, listener))
            {
                _events[eventKey.Name] = (Action)_events[eventKey.Name] + listener;
            }
        }

        // 매개변수 있는 이벤트 리스너 추가
        public void AddListener<T>(EventKey<T> eventKey, Action<T> listener)
        {
            if (!_events.TryAdd(eventKey.Name, listener))
            {
                _events[eventKey.Name] = (Action<T>)_events[eventKey.Name] + listener;
            }
        }

        // 매개변수 없는 이벤트 리스너 제거
        public void RemoveListener(EventKey eventKey, Action listener)
        {
            if (_events.ContainsKey(eventKey.Name))
            {
                _events[eventKey.Name] = (Action)_events[eventKey.Name] - listener;
                if (_events[eventKey.Name] == null)
                {
                    _events.Remove(eventKey.Name);
                }
            }
        }

        // 매개변수 있는 이벤트 리스너 제거
        public void RemoveListener<T>(EventKey<T> eventKey, Action<T> listener)
        {
            if (_events.ContainsKey(eventKey.Name))
            {
                _events[eventKey.Name] = (Action<T>)_events[eventKey.Name] - listener;
                if (_events[eventKey.Name] == null)
                {
                    _events.Remove(eventKey.Name);
                }
            }
        }

        // 매개변수 없는 이벤트 트리거
        public void TriggerEvent(EventKey eventKey)
        {
            if (_events.ContainsKey(eventKey.Name))
            {
                ((Action)_events[eventKey.Name])?.Invoke();
            }
        }

        // 매개변수 있는 이벤트 트리거
        public void TriggerEvent<T>(EventKey<T> eventKey, T parameter)
        {
            if (_events.ContainsKey(eventKey.Name))
            {
                ((Action<T>)_events[eventKey.Name])?.Invoke(parameter);
            }
        }

        // 모든 이벤트 정리
        public void ClearEvents()
        {
            _events.Clear();
        }

        // 특정 이벤트 정리 (매개변수 없음)
        public void ClearEvents(EventKey eventKey)
        {
            if (_events.ContainsKey(eventKey.Name))
            {
                _events.Remove(eventKey.Name);
            }
        }

        // 특정 이벤트 정리 (매개변수 있음)
        public void ClearEvents<T>(EventKey<T> eventKey)
        {
            if (_events.ContainsKey(eventKey.Name))
            {
                _events.Remove(eventKey.Name);
            }
        }

        private void OnDestroy()
        {
            ClearEvents();
        }
    }
}