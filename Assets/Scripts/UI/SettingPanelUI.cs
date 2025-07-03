using UI.BaseUI;

namespace UI
{
    public class SettingPanelUI : PanelUI
    {
        public override void Show()
        {
            gameObject.SetActive(true);
        }

        public override void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}