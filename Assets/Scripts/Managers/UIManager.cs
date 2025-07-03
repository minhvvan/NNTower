using AYellowpaper.SerializedCollections;
using UI.BaseUI;
using UnityEngine;

public class UIManager: Singleton<UIManager>
{
    [SerializeField] private SerializedDictionary<Constants.UIName, PanelUI> uiDict = new ();

    public void ShowPopupPanel(Constants.UIName panelName)
    {
        if (uiDict.TryGetValue(panelName, out var panel))
        {
            panel.Show();
        }   
    }
    
    public void HidePopupPanel(Constants.UIName panelName)
    {
        if (uiDict.TryGetValue(panelName, out var panel))
        {
            panel.Hide();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            ShowPopupPanel(Constants.UIName.MainMenuPanelUI);
        }
        else if (Input.GetKeyDown(KeyCode.W))
        {
            HidePopupPanel(Constants.UIName.MainMenuPanelUI);
        }
    }
}
