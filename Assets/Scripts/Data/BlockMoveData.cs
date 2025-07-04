using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/BlockMoveData", order = 1)]
public class BlockMoveData : ScriptableObject
{
    public float moveSpeed;
    public float rotateSpeed;
}
