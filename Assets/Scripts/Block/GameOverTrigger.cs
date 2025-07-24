using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class GameOverTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //떨어진 고양이로 카메라 비추기
        CinemachineCamera tiltCamera = GameManager.Instance.GetBlockController().GetTiltCamera();
        tiltCamera.transform.position = collision.transform.position+new Vector3(0,0,-15f);
        GameManager.Instance.GetBlockController().SwapCamera(tiltCamera);
        
        GameManager.Instance.ChangeState(GameState.GameOver);
    }
}
