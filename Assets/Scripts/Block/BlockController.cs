using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using AYellowpaper.SerializedCollections;
using Managers;
using Unity.Cinemachine;
using UnityEngine;
using Utils;
using Random = UnityEngine.Random;

public class BlockController : MonoBehaviour
{
    [SerializeField] private List<GameObject> block;
    [SerializeField] private Transform floorPoint;
    [SerializeField] private BlockMoveData blockMoveData;
    [SerializeField] CinemachineCamera followCamera;
    [SerializeField] CinemachineCamera tiltCamera;
    
    //쌓은 블록들의 Rigidbody를 가지고 있는 리스트
    private List<Rigidbody2D> blocksRgList = new List<Rigidbody2D>();
    
    private float spawnHeight;
    private float maxHeight = 0f;
    GameObject currentBlock;
    bool isFalling;
    private int currentScore = 0;
    
    private bool _isDeleteMode = false;
    
    private bool isRotate;
    private float horizontal;
    private float stableTimer;
    private bool drop = false;
    private Vector3 startPos;

    private float minX = -3.8f;
    private float maxX = 3.8f;

    private readonly float checkInterval = 0.1f;
    private readonly float sleepThreshold = 0.01f;
    private readonly float stableTime = 0.3f;
    
    [SerializeField] private ParticleSystem popEffect;
    [SerializeField] private ParticleSystem smokeEffect;

    void Start()
    {
        startPos = transform.position;
        spawnHeight = transform.position.y - floorPoint.position.y;
        
        EventManager.Instance.AddListener(GameEvents.ItemUsed, OnUseItem);
        EventManager.Instance.AddListener(GameEvents.MoveBtnClicked, OnMoveBtnClicked);
        EventManager.Instance.AddListener(GameEvents.RotationBtnClicked, OnRotationBtnClicked);
        EventManager.Instance.AddListener(GameEvents.DropBtnClicked, OnDropBtnClicked);
        EventManager.Instance.AddListener(GameEvents.PanelDragY, OnPanelDragY);
    }

    void Update()
    {
        if (_isDeleteMode)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Collider2D hit = Physics2D.OverlapPoint(worldPos);
                if (hit != null)
                {
                    Rigidbody2D rb = hit.attachedRigidbody;
                    if (rb != null && blocksRgList.Contains(rb))
                    {
                        blocksRgList.Remove(rb);
                        Instantiate(smokeEffect,rb.transform.position,Quaternion.identity);
                        Destroy(rb.gameObject);
                        _isDeleteMode = false;
                        EventManager.Instance.TriggerEvent(GameEvents.DeleteModeActivated, false);
                    }
                }
            }
        }
    }

    void FixedUpdate()
    {
        // 떨어지지 않을 때만 체크
        if (!isFalling && !_isDeleteMode && currentBlock != null)
        {
            MoveBlock();
            
            if (drop)
            {
                DropBlock();
            }

            if (isRotate)
            {
                var currentRotation = currentBlock.transform.eulerAngles.z;
                currentRotation = Mathf.MoveTowardsAngle(
                    currentRotation,
                    currentRotation - 90f,
                    blockMoveData.rotateSpeed * Time.deltaTime
                );
                
                currentBlock.transform.rotation = Quaternion.Euler(0f, 0f, currentRotation);
            }
        }
    }

    void MoveBlock()
    {
        float moveAmount = horizontal * blockMoveData.moveSpeed * Time.deltaTime;
        Vector3 newPosition = currentBlock.transform.position + new Vector3(moveAmount, 0f, 0f);

        SpriteRenderer sr = currentBlock.GetComponent<SpriteRenderer>();
        if (sr == null) return;

        Bounds bounds = sr.bounds;
        float halfWidth = bounds.extents.x;

        // Clamp 사용해서 항상 허용 가능한 위치로 제한
        float clampedX = Mathf.Clamp(newPosition.x, minX + halfWidth, maxX - halfWidth);
        currentBlock.transform.position = new Vector3(clampedX, newPosition.y, newPosition.z);
    }
    
    // 모든 블럭들이 멈춤 상태인지 체크하는 함수
    bool AreAllBlocksSleeping()
    {
        foreach (var rb in blocksRgList)
        {
            if (rb.linearVelocity.magnitude > sleepThreshold)
                return false;
        }
        return true;
    }

    
    // 모든 블럭들이 멈춤 상태인지 확인 후 높이 및 카메라랑 스폰 위치 조절
    IEnumerator CheckBlocksSleeping()
    {
        var wait = new WaitForSeconds(checkInterval);
        yield return wait;
        
        while (true)
        {
            if (AreAllBlocksSleeping())
            {
                if(stableTime <= stableTimer)
                {
                    float height = currentBlock.GetComponent<Collider2D>().bounds.max.y - floorPoint.position.y;
                    if (height > maxHeight)
                    {
                        maxHeight = height;
                        transform.position = new Vector3(0f, height + spawnHeight, 0f) + floorPoint.position;
                    }
                    isFalling = false;
                    currentScore = CalculateScore();
                    EventManager.Instance.TriggerEvent(GameEvents.UpdateScore, currentScore);
                    
                    currentBlock = CreateBlock();
                    drop = false;
                    yield break;
                }
                stableTimer += checkInterval;
            }
            else
            {
                stableTimer = 0f;
            }
            yield return wait;
        }
    }
    
    // 블럭 랜덤 생성함수
    GameObject CreateBlock(int exceptId = -1)
    {
        // 현재 블록 체크 해제
        if (currentBlock && currentBlock.TryGetComponent<Block>(out var current))
        {
            current.isCurrentBlock = false;
        }
        
        int rand = Random.Range(0, block.Count);
        while (rand == exceptId)
        {
            rand = Random.Range(0, block.Count);
        }

        var soundKey = Constants.SoundName.BlockSpawn0;
        soundKey += rand;
        SoundManager.Instance.PlaySfx(soundKey);
        
        GameObject newBlock = Instantiate(block[rand], transform.position, Quaternion.identity);
        Rigidbody2D rg = newBlock.GetComponent<Rigidbody2D>();
        rg.simulated = false;
        
        //스폰 이펙트 생성
        SpawnPopEffect(newBlock.transform.position);
        //스폰 스케일 DoTween
        newBlock.transform.localScale = Vector3.zero;
        newBlock.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack);
        
        //새로 스폰될때 tilt카메라로 전환 
        tiltCamera.transform.position = new Vector3(0, Mathf.Max(0.5f,newBlock.transform.position.y), -15);
        SwapCamera(tiltCamera);
        
        EventManager.Instance.TriggerEvent(GameEvents.NewBlockSpawned);
        return newBlock;
    }

    private void DropBlock()
    {
        followCamera.transform.position = currentBlock.transform.position;
        followCamera.Follow = currentBlock.transform;
        SwapCamera(followCamera);
        
        isFalling = true;
        Rigidbody2D rg = currentBlock.GetComponent<Rigidbody2D>();
        blocksRgList.Add(rg);
        rg.simulated = true;
        StartCoroutine(CheckBlocksSleeping());
    }

    public void Initialize()
    {
        StopAllCoroutines();
        EventManager.Instance.TriggerEvent(GameEvents.UpdateScore, 0);
        maxHeight = 0;
        currentScore = 0;
        transform.position = startPos;
        isFalling = false;
        drop = false;
        _isDeleteMode = false;
        foreach (var block in blocksRgList)
        {
            Destroy(block.gameObject);
        }
        if(currentBlock != null) Destroy(currentBlock);
        blocksRgList.Clear();
        currentBlock = CreateBlock();
        
        //틸트 카메라 초기화
        tiltCamera.transform.position = new Vector3(0,0.5f,-15f);
    }
    
    private void OnUseItem(ItemType itemType)
    {
        if (AreAllBlocksSleeping())
        {
            switch (itemType)
            {
                case ItemType.Attach:
                    SetAttachCurBlock();
                    break;
                case ItemType.Change:
                    ChangeBlock();
                    break;
                case ItemType.Remove:
                    DeleteTouchedBlock();
                    break;
            }
        }
    }

    private void OnMoveBtnClicked(float data)
    {
        if(horizontal != 0 && data != 0) return;
        horizontal = data;
    }

    private void OnRotationBtnClicked(bool rotate)
    {
        isRotate = rotate;
    }
    
    private void OnDropBtnClicked()
    {
        if (_isDeleteMode) return;
        drop = true;
    }
    
    private void SetAttachCurBlock()
    {
        currentBlock.GetComponent<Block>().isConnect = true;
    }
    private void ChangeBlock()
    {
        int curBlockId = currentBlock.GetComponent<Block>().blockID;
        Destroy(currentBlock.gameObject);
        currentBlock = CreateBlock(curBlockId);
    }
    private void DeleteTouchedBlock()
    {
        if (blocksRgList.Count <= 0) return;
        _isDeleteMode = true;
        EventManager.Instance.TriggerEvent(GameEvents.DeleteModeActivated, true);
    }
    
    private void OnPanelDragY(float deltaY)
    {
        if (Camera.main != null)
        {
            float screenCenterY = Screen.height / 2f;
            Vector3 worldBefore = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width / 2f, screenCenterY, -10));
            Vector3 worldAfter = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width / 2f, screenCenterY+deltaY, -10));
            float worldDeltaY = worldAfter.y - worldBefore.y;

            Vector3 move = new Vector3(0f, worldDeltaY, 0f);

            Vector3 newPos = Camera.main.transform.position - move;
            newPos.y = Mathf.Clamp(newPos.y, 0.5f, Mathf.Max(0.5f,maxHeight-1f));

            //틸트 카메라 조정
            tiltCamera.transform.position = new Vector3(0,newPos.y,-15f);
        }
    }

    public void GameOver()
    {
        StopAllBlocks();
        EventManager.Instance.TriggerEvent(GameEvents.GameOver, currentScore);
        GameManager.Instance.SaveGameData(currentScore);
    }
    
    private void StopAllBlocks()
    {
        currentBlock.GetComponent<Rigidbody2D>().simulated = false;
        foreach (var blockRg in blocksRgList)
        {
            blockRg.simulated = false;
        }
        StopAllCoroutines();
    }

    private int CalculateScore()
    {
        return Mathf.RoundToInt(maxHeight * 100 + blocksRgList.Count * 30);
    }

    public int GetBlockCount()
    {
        return blocksRgList.Count;
    }

    private void SpawnPopEffect(Vector3 spawnPos)
    {
        Instantiate(popEffect, spawnPos, Quaternion.identity);
    }

    private void SwapCamera(CinemachineCamera nextCam)
    {
        if (followCamera == nextCam)
        {
            followCamera.Priority = 1;
            tiltCamera.Priority = 0;
        }
        else
        {
            followCamera.Priority = 0;
            tiltCamera.Priority = 1;
        }
    }
}
