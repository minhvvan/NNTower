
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
        
        public const string DeleteModeActivated = "DeleteModeActivated";
        public const string Time30Alert = "Time30Alert";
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
        BlockSpawn0,
        BlockSpawn1,
        BlockSpawn2,
        BlockSpawn3,
        BlockSpawn4,
        BlockSpawn5,
        BlockSpawn6,
        BlockSpawn7,
        CatFoot0,
        CatFoot1,
        CatFoot2,
        CatFoot3,
        GameOver,
        Time30Alert,
        AchieveHighScore,
    }
    
    #endregion
}