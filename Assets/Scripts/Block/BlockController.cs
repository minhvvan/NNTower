using System;
using System.Collections;
using System.Collections.Generic;
using Managers;
using UI;
using UnityEngine;
using Utils;
using Random = UnityEngine.Random;

public class BlockController : MonoBehaviour
{
    [SerializeField] private List<GameObject> block;
    [SerializeField] private Transform floorPoint;
    [SerializeField] private BlockMoveData blockMoveData;
    
    //쌓은 블록들의 Rigidbody를 가지고 있는 리스트
    private List<Rigidbody2D> blocksRgList = new List<Rigidbody2D>();

    private float maxHeight = 0f; 
    GameObject currentBlock;
    bool isFalling;
    
    private bool isRotate;
    private float horizontal;
    private bool drop = false;
    private readonly float checkInterval = 0.1f;
    private readonly float sleepThreshold = 0.01f;
    
    
    
    void Start()
    {
        EventManager.Instance.AddListener(GameEvents.MoveBtnClicked, OnMoveBtnClicked);
        EventManager.Instance.AddListener(GameEvents.RotationBtnClicked, OnRotationBtnClicked);
        EventManager.Instance.AddListener(GameEvents.DropBtnClicked, OnDropBtnClicked);
        currentBlock = CreateBlock();
    }

    void Update()
    {
        // 떨어지지 않을 때만 체크
        if (!isFalling)
        {
            currentBlock.transform.position += new Vector3(horizontal, 0f, 0f) * (blockMoveData.moveSpeed * Time.deltaTime);
            
            if (drop)
            {
                drop = false;
                isFalling = true;
                currentBlock.GetComponent<Rigidbody2D>().simulated = true;
                StartCoroutine(CheckBlocksSleeping());
            }

            if (isRotate)
            {
                var currentRotation = currentBlock.transform.eulerAngles.z;
                currentRotation = Mathf.MoveTowardsAngle(
                    currentRotation,
                    currentRotation + 90f,
                    blockMoveData.rotateSpeed * Time.deltaTime
                );
                
                currentBlock.transform.rotation = Quaternion.Euler(0f, 0f, currentRotation);
            }
        }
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
                float height = currentBlock.transform.position.y - floorPoint.position.y;
                if (height > maxHeight)
                {
                    maxHeight = height;
                    if (Camera.main != null) Camera.main.transform.position = new Vector3(0, height, -10);
                    transform.position = new Vector3(0f, height+ 5.5f, 0f) + floorPoint.position;
                    EventManager.Instance.TriggerEvent(GameEvents.MaxHeightUpdate, maxHeight);
                }
                isFalling = false;
                EventManager.Instance.TriggerEvent(GameEvents.MaxCountUpdate, blocksRgList.Count);
                currentBlock = CreateBlock();
                yield break;
            }
            yield return wait;
        }
    }
    
    // 블럭 랜덤 생성함수
    GameObject CreateBlock()
    {
        int rand = Random.Range(0, block.Count);
        GameObject newBlock = Instantiate(block[rand], transform.position, Quaternion.identity);
        Rigidbody2D rg = newBlock.GetComponent<Rigidbody2D>();
        rg.simulated = false;
        blocksRgList.Add(rg);
        return newBlock;
    }

    private void OnMoveBtnClicked(float data)
    {
        horizontal = data;
    }

    private void OnRotationBtnClicked(bool rotate)
    {
        isRotate = rotate;
    }
    
    private void OnDropBtnClicked()
    {
        drop = true;
    }
}
