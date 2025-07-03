using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public enum GameState
{
    MainMenu, 
    GamePlay,
    GameOver
}

public class GameManager : Singleton<GameManager>
{
    public GameData Data { get; set; } = new GameData();
    
    private GameState _curGameState = GameState.MainMenu;
    [SerializeField]
    private SerializedDictionary<GameState, GameObject> CanvasDict = new ();
    
    
    public void ChangeState(GameState state)
    {
        if (_curGameState == state) return;

        if (CanvasDict.TryGetValue(_curGameState, out var prevCanvas))
        {
            prevCanvas.SetActive(false);
        }
        _curGameState =  state;
        if (CanvasDict.TryGetValue(_curGameState, out var nextCanvas))
        {
            nextCanvas.SetActive(true);
        }

        //바뀐 게임 상태에 따른 동작 실행
        switch (_curGameState)
        {
            case GameState.MainMenu:
                break;
            case GameState.GamePlay:
                break;
            case GameState.GameOver:
                break;
            default: 
                break;
        }
    }

    public void Update()
    {
        //테스트 코드
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (_curGameState == GameState.MainMenu)
            {
                ChangeState(GameState.GamePlay);
            }
        }
    }

    public void SaveGameData()
    {
        string json = JsonUtility.ToJson(Data);
        PlayerPrefs.SetString("GameData", json);
        PlayerPrefs.Save();
    }
    public void LoadGameData()
    {
        string json = PlayerPrefs.GetString("GameData", "{}");
        Data = JsonUtility.FromJson<GameData>(json);
    }
    public void DeleteGameData()
    {
        Data = new GameData();
        SaveGameData();
    }
}




