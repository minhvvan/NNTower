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
    private GameState _gameState = GameState.MainMenu;
    public SerializedDictionary<GameState, GameObject> CanvasDict = new ();
    
    public void ChangeState(GameState state)
    {
        if (_gameState == state) return;
        
        CanvasDict[_gameState].SetActive(false);
        _gameState =  state;
        CanvasDict[_gameState].SetActive(true);

        switch (_gameState)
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
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (_gameState == GameState.MainMenu)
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




