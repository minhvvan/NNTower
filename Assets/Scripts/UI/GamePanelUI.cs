using UI.BaseUI;

namespace UI
{
    public class GamePanelUI : PanelUI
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