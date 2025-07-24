using System;
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class CollisionPoint
{
    public Vector2 localPosition;
    public float radius = 0.1f;
    public bool wasColliding = false;
    public bool isColliding = false;
    public string pointName = "";
    
    public Vector2 GetWorldPosition(Transform transform)
    {
        return transform.TransformPoint(localPosition);
    }
}

public class MultiPointCollisionDetector : MonoBehaviour
{
    [Header("Collision Detection")]
    [SerializeField] private List<CollisionPoint> collisionPoints = new List<CollisionPoint>();
    [SerializeField] private LayerMask detectionLayer = -1;
    [SerializeField] private bool showGizmos = true;
    
    [Header("Sound Settings")]
    [SerializeField] private float soundCooldown = 0.02f;
    
    private float lastSoundTime = 0f;
    public bool isCurrentBlock = true;
    
    private Collider2D _blockCollider;

    private void Start()
    {
        _blockCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (isCurrentBlock)
        {
            CheckAllCollisionPoints();
        }
    }
    
    void CheckAllCollisionPoints()
    {
        bool anyNewCollision = false;
        
        for(int i = 0; i < collisionPoints.Count; i++)
        {
            CollisionPoint point = collisionPoints[i];
            
            // 이전 프레임 상태 저장
            point.wasColliding = point.isColliding;
            
            // 현재 프레임 충돌 체크
            Vector2 worldPos = point.GetWorldPosition(transform);
            Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, point.radius, detectionLayer);
            point.isColliding = false;
            foreach (var hit in hits)
            {
                if (hit == _blockCollider)
                {
                    continue;
                }

                point.isColliding = true;
            }
            
            // false -> true 변화 감지 (새로운 충돌)
            if (!point.wasColliding && point.isColliding)
            {
                anyNewCollision = true;
            }
        }
        
        // 새로운 충돌이 있으면 소리 재생
        if (anyNewCollision && CanPlaySound())
        {
            PlayHitSound();
        }
    }
    
    bool CanPlaySound()
    {
        return Time.time - lastSoundTime > soundCooldown;
    }
    
    void PlayHitSound()
    {
        SoundManager.Instance.PlaySfx(Constants.SoundName.BlockHit);
    }
    
    // 에디터에서 포인트 추가/제거 메서드
    public void AddCollisionPoint(Vector2 localPos)
    {
        CollisionPoint newPoint = new CollisionPoint();
        newPoint.localPosition = localPos;
        newPoint.pointName = $"Point_{collisionPoints.Count}";
        collisionPoints.Add(newPoint);
    }
    
    public void RemoveCollisionPoint(int index)
    {
        if (index >= 0 && index < collisionPoints.Count)
        {
            collisionPoints.RemoveAt(index);
        }
    }
    
    public void ClearAllPoints()
    {
        collisionPoints.Clear();
    }
    
    // 기존 PolygonCollider2D에서 포인트 가져오기
    [ContextMenu("Import From PolygonCollider2D")]
    public void ImportFromPolygonCollider()
    {
        PolygonCollider2D polyCollider = GetComponent<PolygonCollider2D>();
        if (polyCollider != null)
        {
            collisionPoints.Clear();
            Vector2[] points = polyCollider.points;
            
            for (int i = 0; i < points.Length; i++)
            {
                CollisionPoint newPoint = new CollisionPoint();
                newPoint.localPosition = points[i];
                newPoint.pointName = $"Poly_Point_{i}";
                newPoint.radius = 0.05f;
                collisionPoints.Add(newPoint);
            }
        }
    }
    
    // 공개 프로퍼티
    public List<CollisionPoint> CollisionPoints => collisionPoints;
    public int PointCount => collisionPoints.Count;
    
    // Gizmo 그리기
    void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        for (int i = 0; i < collisionPoints.Count; i++)
        {
            CollisionPoint point = collisionPoints[i];
            Vector2 worldPos = point.GetWorldPosition(transform);
            
            // 충돌 상태에 따라 색상 변경
            if (Application.isPlaying)
            {
                Gizmos.color = point.isColliding ? Color.red : Color.green;
            }
            else
            {
                Gizmos.color = Color.yellow;
            }
            
            Gizmos.DrawWireSphere(worldPos, point.radius);
            
            // 포인트 번호 표시
            #if UNITY_EDITOR
            UnityEditor.Handles.Label(worldPos + Vector2.up * 0.1f, i.ToString());
            #endif
        }
    }
    
    void OnDrawGizmosSelected()
    {
        if (!showGizmos) return;
        
        // 선택되었을 때 포인트들을 선으로 연결
        Gizmos.color = Color.cyan;
        for (int i = 0; i < collisionPoints.Count - 1; i++)
        {
            Vector2 currentPos = collisionPoints[i].GetWorldPosition(transform);
            Vector2 nextPos = collisionPoints[i + 1].GetWorldPosition(transform);
            Gizmos.DrawLine(currentPos, nextPos);
        }
        
        // 마지막과 첫 번째 포인트 연결 (닫힌 도형)
        if (collisionPoints.Count > 2)
        {
            Vector2 lastPos = collisionPoints[collisionPoints.Count - 1].GetWorldPosition(transform);
            Vector2 firstPos = collisionPoints[0].GetWorldPosition(transform);
            Gizmos.DrawLine(lastPos, firstPos);
        }
    }
}