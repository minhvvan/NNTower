using UnityEngine;

public class Block : MonoBehaviour
{
    public int blockID = -1;
    // 아이템 사용시 true
    public bool isConnect = false;
    public bool isCurrentBlock = true;
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isCurrentBlock)
        {
            SoundManager.Instance.PlaySfx(Constants.SoundName.BlockHit);
        }
        
        if (isConnect) // 떨어지는 블럭일 때만 결합
        {
            // JointConnect
            Rigidbody2D otherRb = collision.rigidbody;

            if (otherRb != null)
            {
                //Debug.Log(otherRb.name);
                // 결합: 현재 블럭에 FixedJoint 추가하고 상대 블럭에 연결
                FixedJoint2D joint = gameObject.AddComponent<FixedJoint2D>();
                joint.connectedBody = otherRb;
                joint.enableCollision = false;

                isConnect = false;
            }
        }
    }
    
    // 제거 아아템 함수
    public void DestroyBlock()
    {
        Destroy(gameObject);
    }
}
