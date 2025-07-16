using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class PopEffect : MonoBehaviour
{
    [SerializeField] private List<Material> materials = new List<Material>();
    private ParticleSystem particleSystem;

    private void Start()
    {
        particleSystem = GetComponent<ParticleSystem>();

        ParticleSystemRenderer renderer = particleSystem.GetComponent<ParticleSystemRenderer>();

        // 랜덤 머티리얼 선택
        if (materials.Count > 0)
        {
            int randomIndex = Random.Range(0, materials.Count);
            renderer.material = materials[randomIndex];
        }
    }
}
