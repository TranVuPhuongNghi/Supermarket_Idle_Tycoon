using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModelSpawner : MonoBehaviour
{
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private Transform spawnPoint;

    [Header("Custom Rotation")]
    [SerializeField] private Vector3 spawnRotation;

    public void SpawnPrefab()
    {
        if (prefabToSpawn == null)
        {
            Debug.LogWarning("Prefab to spawn is not assigned.");
            return;
        }

        Quaternion finalRotation = Quaternion.Euler(spawnRotation);

        Instantiate(prefabToSpawn, spawnPoint.position, finalRotation);
    }
}
