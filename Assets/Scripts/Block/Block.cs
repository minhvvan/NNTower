using System;
using Unity.VisualScripting;
using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] private GameObject attachPointSprite;
    
    public int blockID = -1;
    // 아이템 사용시 true
    public bool isConnect = false;
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isConnect)
        {
            Rigidbody2D otherRb = collision.rigidbody;

            if (otherRb != null)
            {
                // 접촉점 얻기
                ContactPoint2D contactPoint = collision.contacts[0];
                Vector2 contactWorldPos = contactPoint.point;
            
                // Joint 생성
                FixedJoint2D joint = gameObject.AddComponent<FixedJoint2D>();
                joint.connectedBody = otherRb;
                joint.enableCollision = false;
            
                // 접촉점을 각 오브젝트의 로컬 좌표로 변환하여 anchor 설정
                joint.anchor = transform.InverseTransformPoint(contactWorldPos);
                joint.connectedAnchor = otherRb.transform.InverseTransformPoint(contactWorldPos);
            
                // 접촉점에 스프라이트 생성
                Instantiate(attachPointSprite, contactWorldPos, Quaternion.identity, gameObject.transform);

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
