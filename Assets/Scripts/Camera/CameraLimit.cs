using System;
using Unity.Cinemachine;
using UnityEngine;

public class CameraLimit : CinemachineExtension
{
    [SerializeField] private float minY;

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage, 
        ref CameraState state, 
        float deltaTime)
    {
        if (stage == CinemachineCore.Stage.Body)
        {
            var pos = state.RawPosition;

            if (pos.y < minY)
                pos.y = minY;

            state.RawPosition = pos;
        }
    }
}