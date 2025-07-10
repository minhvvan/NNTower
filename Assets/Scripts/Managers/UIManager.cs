using System;
using AYellowpaper.SerializedCollections;
using Managers;
using UI;
using UI.BaseUI;
using UnityEngine;
using Utils;

public class UIManager: Singleton<UIManager>
{
    [SerializeField] private SerializedDictionary<Constants.UIName, PanelUI> uiDict = new ();

    private void Start()
    {
        // 게임 결과 event 구독        
        if (uiDict.TryGetValue(Constants.UIName.GameResultPanelUI, out var gameResultPanelUI))
        {
            if (gameResultPanelUI is GameResultPanelUI resultPanel)
            {
                EventManager.Instance.AddListener(GameEvents.GameOver, resultPanel.OnGameOver);
            }
        }
    }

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
}
