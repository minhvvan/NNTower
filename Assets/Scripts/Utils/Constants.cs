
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
        GameRestartPanelUI,
        Max
    }
    
    #endregion
}