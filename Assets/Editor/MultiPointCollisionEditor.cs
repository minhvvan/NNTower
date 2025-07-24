#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[CustomEditor(typeof(MultiPointCollisionDetector))]
public class MultiPointCollisionEditor : Editor
{
    private MultiPointCollisionDetector detector;
    private bool showPointList = true;
    private Vector2 newPointPosition = Vector2.zero;
    
    void OnEnable()
    {
        detector = (MultiPointCollisionDetector)target;
    }
    
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Collision Points Editor", EditorStyles.boldLabel);
        
        // 포인트 리스트 토글
        showPointList = EditorGUILayout.Foldout(showPointList, $"Collision Points ({detector.PointCount})");
        
        if (showPointList)
        {
            DrawPointList();
        }
        
        EditorGUILayout.Space();
        DrawPointControls();
        
        if (GUI.changed)
        {
            EditorUtility.SetDirty(detector);
        }
    }
    
    void DrawPointList()
    {
        List<CollisionPoint> points = detector.CollisionPoints;
        
        for (int i = 0; i < points.Count; i++)
        {
            EditorGUILayout.BeginHorizontal("box");
            
            EditorGUILayout.LabelField($"Point {i}", GUILayout.Width(60));
            
            // 이름 편집
            points[i].pointName = EditorGUILayout.TextField(points[i].pointName, GUILayout.Width(80));
            
            // 위치 편집
            points[i].localPosition = EditorGUILayout.Vector2Field("", points[i].localPosition, GUILayout.Width(120));
            
            // 반지름 편집
            EditorGUILayout.LabelField("R:", GUILayout.Width(15));
            points[i].radius = EditorGUILayout.FloatField(points[i].radius, GUILayout.Width(50));
            
            // 상태 표시
            if (Application.isPlaying)
            {
                string status = points[i].isColliding ? "HIT" : "---";
                Color originalColor = GUI.color;
                GUI.color = points[i].isColliding ? Color.red : Color.green;
                EditorGUILayout.LabelField(status, GUILayout.Width(30));
                GUI.color = originalColor;
            }
            
            // 삭제 버튼
            if (GUILayout.Button("X", GUILayout.Width(25)))
            {
                detector.RemoveCollisionPoint(i);
                break;
            }
            
            EditorGUILayout.EndHorizontal();
        }
    }
    
    void DrawPointControls()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Add New Point", EditorStyles.boldLabel);
        
        newPointPosition = EditorGUILayout.Vector2Field("Local Position:", newPointPosition);
        
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Add Point"))
        {
            detector.AddCollisionPoint(newPointPosition);
        }
        
        if (GUILayout.Button("Add at Center"))
        {
            detector.AddCollisionPoint(Vector2.zero);
        }
        
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.Space();
        
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Import from PolygonCollider2D"))
        {
            detector.ImportFromPolygonCollider();
        }
        
        if (GUILayout.Button("Clear All Points") && 
            EditorUtility.DisplayDialog("Clear All Points", "Are you sure you want to clear all collision points?", "Yes", "No"))
        {
            detector.ClearAllPoints();
        }
        
        EditorGUILayout.EndHorizontal();
        
        EditorGUILayout.EndVertical();
    }
    
    // Scene 뷰에서 포인트 편집
    void OnSceneGUI()
    {
        List<CollisionPoint> points = detector.CollisionPoints;
        
        for (int i = 0; i < points.Count; i++)
        {
            CollisionPoint point = points[i];
            Vector3 worldPos = detector.transform.TransformPoint(point.localPosition);
            
            // 핸들 크기 설정
            float handleSize = HandleUtility.GetHandleSize(worldPos) * 0.1f;
            
            // 충돌 상태에 따라 색상 변경
            Handles.color = Application.isPlaying && point.isColliding ? Color.red : Color.yellow;
            
            // 위치 편집 핸들
            EditorGUI.BeginChangeCheck();
            var fmh_142_68_638884518567563776 = Quaternion.identity; Vector3 newWorldPos = Handles.FreeMoveHandle(worldPos, handleSize, Vector3.zero, Handles.CircleHandleCap);
            
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(detector, "Move Collision Point");
                point.localPosition = detector.transform.InverseTransformPoint(newWorldPos);
                EditorUtility.SetDirty(detector);
            }
            
            // 포인트 번호 라벨
            Handles.Label(worldPos + Vector3.up * 0.2f, $"{i}");
            
            // 반지름 핸들
            Handles.color = Color.white;
            float newRadius = Handles.RadiusHandle(Quaternion.identity, worldPos, point.radius);
            if (newRadius != point.radius)
            {
                Undo.RecordObject(detector, "Change Collision Point Radius");
                point.radius = newRadius;
                EditorUtility.SetDirty(detector);
            }
        }
        
        // 우클릭으로 포인트 추가
        if (Event.current.type == EventType.MouseDown && Event.current.button == 1)
        {
            Vector2 mousePos = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition).origin;
            Vector2 localPos = detector.transform.InverseTransformPoint(mousePos);
            
            GenericMenu menu = new GenericMenu();
            menu.AddItem(new GUIContent("Add Collision Point Here"), false, () => {
                detector.AddCollisionPoint(localPos);
                EditorUtility.SetDirty(detector);
            });
            menu.ShowAsContext();
            Event.current.Use();
        }
    }
}
#endif