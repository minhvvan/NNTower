using System;

namespace Utils
{
    public static class GameEvents
    {
        // 매개변수 있는 이벤트들
        public static readonly EventKey<int> ScoreChanged = new EventKey<int>("ScoreChanged");
        public static readonly EventKey<GameState> GameStateChanged = new EventKey<GameState>("GameStateChanged");
        
        // 매개변수 없는 이벤트들
        public static readonly EventKey LeftMoveBtnClicked = new EventKey(Constants.EventName.LeftMoveBtnClicked);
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
