using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class GameBackGroundController : MonoBehaviour
    {
        [SerializeField] private List<Transform> skyTiles;
        [SerializeField] private List<Transform> groundLeftTiles;
        [SerializeField] private List<Transform> groundRightTiles;

        [SerializeField]private float tileHeight;
        [SerializeField]private float tileWidth;
        [SerializeField] private float skyMinHeight;
        
        private Camera _camera;
        private Transform _cameraTransform;


        private void Start()
        {
            _camera =  Camera.main;
            _cameraTransform = _camera?.transform;
        }

        private void Update()
        {
            UpdateSkyBackgroundPositions();
            UpdateGroundBackgroundPositions();
        }

        private void UpdateSkyBackgroundPositions()
        {
            float cameraY = _cameraTransform.position.y;
            float cameraX = _cameraTransform.position.x;

            int baseTileY = Mathf.FloorToInt(cameraY / tileHeight);
            int baseTileX = Mathf.FloorToInt(cameraX / tileWidth);

            // 화면을 덮을 만큼의 타일 배치
            int tilesNeededVertically = Mathf.CeilToInt(_camera.orthographicSize * 2 / tileHeight) + 1;
            int tilesNeededHorizontally = Mathf.CeilToInt(_camera.orthographicSize * 2 * _camera.aspect / tileWidth) + 1;

            int tileIndex = 0;

            // 카메라 주변에 타일들 배치
            for (int y = -tilesNeededVertically/2; y <= tilesNeededVertically/2; y++)
            {
                for (int x = -tilesNeededHorizontally/2; x <= tilesNeededHorizontally/2; x++)
                {
                    if (tileIndex >= skyTiles.Count) return;

                    var calculatedY = (baseTileY + y) * tileHeight + skyMinHeight;
                    if(calculatedY < skyMinHeight) continue;

                    // 타일을 skyMinHeight부터 시작하는 좌표로 배치
                    Vector3 targetPosition = new Vector3(
                        (baseTileX + x) * tileWidth,
                        (baseTileY + y) * tileHeight + skyMinHeight,
                        skyTiles[tileIndex].position.z
                    );

                    skyTiles[tileIndex].position = targetPosition;
                    tileIndex++;
                }
            }
        }

        private void UpdateGroundBackgroundPositions()
        {
            float cameraX = _cameraTransform.position.x;
            int baseTileX = Mathf.FloorToInt(cameraX / tileWidth);
            int tilesNeededHorizontally = Mathf.CeilToInt(_camera.orthographicSize * 2 * _camera.aspect / tileWidth) + 1;

            int leftIndex = 0, rightIndex = 0;
    
            for (int x = -tilesNeededHorizontally/2; x <= tilesNeededHorizontally/2; x++)
            {
                float tileWorldX = (baseTileX + x) * tileWidth;
        
                if (tileWorldX < 0) // 왼쪽
                {
                    if (leftIndex >= groundLeftTiles.Count) continue;
                    if(tileWorldX > -tileWidth) continue;
            
                    groundLeftTiles[leftIndex].position = new Vector3(
                        tileWorldX,
                        groundLeftTiles[leftIndex].position.y,
                        groundLeftTiles[leftIndex].position.z
                    );
                    leftIndex++;
                }
                else // 오른쪽
                {
                    if (rightIndex >= groundRightTiles.Count) continue;
                    if(tileWorldX < tileWidth) continue;

                    groundRightTiles[rightIndex].position = new Vector3(
                        tileWorldX,
                        groundRightTiles[rightIndex].position.y,
                        groundRightTiles[rightIndex].position.z
                    );
                    rightIndex++;
                }
            }
        }
    }
}