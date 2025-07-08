using System;
using AYellowpaper.SerializedCollections;
using UI.BaseUI;
using UnityEngine;

public class UIManager: Singleton<UIManager>
{
    [SerializeField] private SerializedDictionary<Constants.UIName, PanelUI> uiDict = new ();

    public void ShowPanel(Constants.UIName panelName, Action callback = null)
    {
        if (uiDict.TryGetValue(panelName, out var panel))
        {
            panel.Show(callback);
        }   
    }
    
    public void HidePanel(Constants.UIName panelName, Action callback = null)
    {
        if (uiDict.TryGetValue(panelName, out var panel))
        {
            panel.Hide(callback);
        }
    }

    public PanelUI GetPanel(Constants.UIName panelName)
    {
        return uiDict[panelName];
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            ShowPanel(Constants.UIName.MainMenuPanelUI);
        }
        else if (Input.GetKeyDown(KeyCode.W))
        {
            HidePanel(Constants.UIName.MainMenuPanelUI);
        }
    }
}
