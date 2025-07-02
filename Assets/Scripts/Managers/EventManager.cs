using System;
using System.Collections.Generic;
using UnityEngine;

namespace Managers
{
    public class EventManager : Singleton<EventManager>
    {
        private Dictionary<string, Action> _events = new Dictionary<string, Action>();
        
        public void AddListener(string eventName, Action listener)
        {
            if (!_events.TryAdd(eventName, listener))
            {
                _events[eventName] += listener;
            }
        }

        public void RemoveListener(string eventName, Action listener)
        {
            if (_events.ContainsKey(eventName))
            {
                _events[eventName] -= listener;
            }
        }

        public void TriggerEvent(string eventName)
        {
            if (_events.ContainsKey(eventName))
            {
                _events[eventName].Invoke();
            }
        }

        public void ClearEvents()
        {
            _events.Clear();
        }

        public void ClearEvents(string eventName)
        {
            if (_events.ContainsKey(eventName))
            {
                _events[eventName] = null;
            }
        }
    }
}