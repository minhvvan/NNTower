
public static class Constants
{
    #region EventName

    public static class EventName
    {
        public const string MoveBtnClicked = "MoveBtnClicked";
        public const string RotationBtnClicked = "RotationBtnClicked";
        public const string MaxHeightUpdate = "MaxHeightUpdate";
        public const string MaxCountUpdate = "MaxCountUpdate";
        
        public const string LeftMoveBtnClicked = "LeftMoveButtonClicked";
        public const string DropBtnClicked = "DropBtnClicked";
        public const string NewBlockSpawned = "NewBlockSpawned";
        
        public const string TimerProgress = "TimerProgress";
        public const string TimerExpired = "TimerExpired";
        
        public const string SetMaxScore = "SetMaxScore";
        public const string UpdateScore = "UpdateScore";
        
        public const string GameOver = "GameOver";
    }

    #endregion
    
    #region UIName

    public enum UIName
    {
        None,
        MainMenuPanelUI,
        GamePanelUI,
        SettingsPanelUI,
        PausePanelUI,
        GameResultPanelUI,
        Max
    }
    
    #endregion
    
    #region SoundName

    public enum SoundName
    {
        None,
        BGM,
        IntroMeow,
        ButtonClick,
        SwitchOn,
        SwitchOff,
        ButtonClickBubble,
        DropButtonClick,
        MoveButtonClick,
        RotateButtonClick,
        ItemContainerOpen,
        ItemContainerClose,
        BlockHit,
    }
    
    #endregion
}