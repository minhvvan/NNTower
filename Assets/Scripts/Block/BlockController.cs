using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockController : MonoBehaviour
{
    [SerializeField] private List<GameObject> block;
    [SerializeField] private Transform floorPoint;
    
    //쌓은 블록들의 Rigidbody를 가지고 있는 리스트
    private List<Rigidbody2D> blocksRgList = new List<Rigidbody2D>();

    private float maxHeight = 0f; 
    GameObject currentBlock;
    bool isFalling;
    
    private readonly float checkInterval = 0.1f;
    private readonly float moveSpeed = 1f;
    private readonly float sleepThreshold = 0.01f;
    
    void Start()
    {
        currentBlock = CreateBlock();
    }

    void Update()
    {
        // 떨어지지 않을 때만 체크
        if (!isFalling)
        {
            float horizontal = Input.GetAxis("Horizontal");
            currentBlock.transform.position += new Vector3(horizontal, 0f, 0f) * (moveSpeed * Time.deltaTime);
            
            if (Input.GetKeyDown(KeyCode.Space))
            {
                isFalling = true;
                currentBlock.GetComponent<Rigidbody2D>().simulated = true;
                StartCoroutine(CheckBlocksSleeping());
            }

            if (Input.GetKey(KeyCode.R))
            {
                var currentRotation = currentBlock.transform.eulerAngles.z;
                currentRotation = Mathf.MoveTowardsAngle(
                    currentRotation,
                    currentRotation + 90f,
                    50f * Time.deltaTime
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
                }
                isFalling = false;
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
}
