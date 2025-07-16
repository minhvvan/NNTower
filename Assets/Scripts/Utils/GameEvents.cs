using System;
using UI;
using UnityEngine;

namespace Utils
{
    public static class GameEvents
    {
        // 매개변수 있는 이벤트들
        public static readonly EventKey<int> ScoreChanged = new EventKey<int>("ScoreChanged");
        public static readonly EventKey<GameState> GameStateChanged = new EventKey<GameState>("GameStateChanged");
        public static readonly EventKey<float> MoveBtnClicked = new EventKey<float>(Constants.EventName.MoveBtnClicked);
        public static readonly EventKey<bool> RotationBtnClicked = new EventKey<bool>(Constants.EventName.RotationBtnClicked);
        public static readonly EventKey<ItemType> ItemUsed = new EventKey<ItemType>("ItemUsed");
        public static readonly EventKey<float> TimerProgress  = new EventKey<float>(Constants.EventName.TimerProgress);
        public static readonly EventKey<float> PanelDragY = new EventKey<float>("PanelDragY");
        public static readonly EventKey<int> UpdateScore = new EventKey<int>(Constants.EventName.UpdateScore);
        public static readonly EventKey<int> GameOver = new EventKey<int>(Constants.EventName.GameOver);
        public static readonly EventKey<bool> DeleteModeActivated = new EventKey<bool>(Constants.EventName.DeleteModeActivated);
        // 매개변수 없는 이벤트들
        public static readonly EventKey LeftMoveBtnClicked = new EventKey(Constants.EventName.LeftMoveBtnClicked);
        public static readonly EventKey DropBtnClicked = new EventKey(Constants.EventName.DropBtnClicked);
        public static readonly EventKey TimerExpired  = new EventKey(Constants.EventName.TimerExpired);
        public static readonly EventKey SetMaxScore = new EventKey(Constants.EventName.SetMaxScore);
        public static readonly EventKey NewBlockSpawned = new EventKey(Constants.EventName.NewBlockSpawned);
        public static readonly EventKey Time30Alert = new EventKey(Constants.EventName.Time30Alert);
    }

    // 매개변수 있는 이벤트 키
    public class EventKey<T>
    {
        public string Name { get; }
        public Type ParameterType => typeof(T);
        
        public EventKey(string name)
        {
            Name = name;
        }
    }
    
    // 매개변수 없는 이벤트 키
    public class EventKey
    {
        public string Name { get; }
        
        public EventKey(string name)
        {
            Name = name;
        }
    }
}
