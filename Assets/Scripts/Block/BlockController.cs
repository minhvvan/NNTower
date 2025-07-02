using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockController : MonoBehaviour
{
    [SerializeField] private List<GameObject> block;
    [SerializeField] private Transform floorPoint;
    
    private List<Rigidbody2D> blockList = new List<Rigidbody2D>();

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
    
    bool AreAllBlocksSleeping()
    {
        foreach (var rb in blockList)
        {
            if (rb.linearVelocity.magnitude > sleepThreshold)
                return false;
        }
        return true;
    }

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
    
    GameObject CreateBlock()
    {
        int rand = Random.Range(0, block.Count);
        GameObject newBlock = Instantiate(block[rand], transform.position, Quaternion.identity);
        Rigidbody2D rg = newBlock.GetComponent<Rigidbody2D>();
        rg.simulated = false;
        blockList.Add(rg);
        return newBlock;
    }
}
