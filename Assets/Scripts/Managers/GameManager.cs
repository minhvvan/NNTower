using System;
using System.Collections;
using Managers;
using Timer;
using UnityEngine;
using Utils;

public enum GameState
{
    MainMenu, 
    GamePlay,
    GameOver,
}

[RequireComponent(typeof(GameTimer))]
public class GameManager : Singleton<GameManager>
{
    public GameData Data { get; set; } = new GameData();
    
    private GameState _curGameState = GameState.MainMenu;
    
    [SerializeField] private ItemController _itemController = null;
    [SerializeField] private BlockController _blockController = null;
    [SerializeField] private GameTimer gameTimer = null;
    
    [SerializeField] private GameObject transitionObject = null;
    [SerializeField] private GameObject gameCanvas;

    protected override void Initialize()
    {
        //InitializeControllers();
        LoadGameData();
        
    }

    public void InitializeControllers()
    {
        //아이템 및 블럭 초기화
        _itemController?.Initialize();
        _blockController?.Initialize();
    }
    
    public void ChangeState(GameState state)
    {
        if (_curGameState == state) return;

        // MainMenu, GamePlay일 때만 트랜지션
        if (state == GameState.MainMenu || state == GameState.GamePlay)
        {
            StartCoroutine(ChangeStateWithTransition(state));
        }
        else
        {
            // 나머지는 즉시 변경
            ApplyState(state);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SaveGameData(0);
        }
    }


    private IEnumerator ChangeStateWithTransition(GameState nextState)
    {
        // 트랜지션 활성화
        transitionObject.SetActive(true);
        yield return new WaitForSeconds(0.6f);
        ApplyState(nextState);
        yield return new WaitForSeconds(0.4f);
        transitionObject.SetActive(false);
    }

    private void ApplyState(GameState state)
    {
        _curGameState = state;

        switch (_curGameState)
        {
            case GameState.MainMenu:
                UIManager.Instance.ShowPanel(Constants.UIName.MainMenuPanelUI, () =>
                {
                    UIManager.Instance.HidePanel(Constants.UIName.GamePanelUI);
                });
                
                gameCanvas.gameObject.SetActive(false);
                break;

            case GameState.GamePlay:
                if (Camera.main != null) Camera.main.transform.position = new Vector3(0, 0, -10);
                UIManager.Instance.ShowPanel(Constants.UIName.GamePanelUI, () =>
                {
                    UIManager.Instance.HidePanel(Constants.UIName.MainMenuPanelUI);
                    ResetGame();
                });
                
                gameCanvas.gameObject.SetActive(true);
                break;

            case GameState.GameOver:
                gameTimer.PauseTimer();
                _blockController.GameOver();
                UIManager.Instance.ShowPanel(Constants.UIName.GameResultPanelUI);
                break;
        }
    }

    public void ResetGame()
    {
        _curGameState = GameState.GamePlay;
        InitializeControllers();
        
        // 타이머 재설정
        gameTimer.ResetTimer();
        // 타이머 종료 이벤트 구독
        EventManager.Instance.TriggerEvent(GameEvents.SetMaxScore);
        EventManager.Instance.RemoveListener(GameEvents.TimerExpired, OnTimerExpired);
        EventManager.Instance.AddListener(GameEvents.TimerExpired, OnTimerExpired);
    }

    private void OnTimerExpired()
    {
        // 타이머 종료시 게임 오버
        // TODO: GameMode 변경 적용시 변경되어야 함
        ChangeState(GameState.GameOver);
    }

    public void PauseGame()
    {
        UIManager.Instance.ShowPanel(Constants.UIName.PausePanelUI);
        gameTimer.PauseTimer();
    }

    public void ResumeGame()
    {
        gameTimer.ResumeTimer();
    }

    public void SaveGameData()
    {
        string json = JsonUtility.ToJson(Data);
        PlayerPrefs.SetString("GameData", json);
        PlayerPrefs.Save();
    }

    public void SaveGameData(int score)
    {
        if (score <= Data.MaxScore) return;
        Data.MaxScore = score;
        SaveGameData();
    }

    private void LoadGameData()
    {
        string json = PlayerPrefs.GetString("GameData", null);

        if (string.IsNullOrEmpty(json))
        {
            Debug.LogWarning("GameData not found in PlayerPrefs. Creating new data.");
            Data = new GameData();
            return;
        }

        try
        {
            Data = JsonUtility.FromJson<GameData>(json);
            if (Data == null)
            {
                Debug.LogError("Failed to parse GameData JSON. Creating new data.");
                Data = new GameData();
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Exception while parsing GameData: {e.Message}");
            Data = new GameData();
        }
    }
    public void DeleteGameData()
    {
        Data = new GameData();
        SaveGameData();
    }

    private void OnApplicationQuit()
    {
        SaveGameData();
    }

    public GameTimer GetTimer()
    {
        return gameTimer;
    }

    public ItemController GetItemController()
    {
        return _itemController;
    }
    public BlockController GetBlockController()
    {
        return _blockController;
    }
    
    public void OnAdLoadComplete(string result)
    {
        if (result == "success")
        {
            Debug.Log("광고 로드 성공");
            // 버튼 활성화 등 처리
        }
        else
        {
            Debug.Log("광고 로드 실패");
            // 에러 메시지 등 처리
        }
    }

    public void OnRewardedAdComplete(string result)
    {
        switch (result)
        {
            case "success":
                Debug.Log("광고 시청 완료 - 보상 지급");
                break;
            case "dismissed":
                Debug.Log("광고 닫힘 - 보상 없음");
                break;
            case "error":
                Debug.Log("광고 에러");
                break;
        }
    }
}




