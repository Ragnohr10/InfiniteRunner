using Components.Data;
using Components.SODataBase;
using System;
using UnityEngine;

public class ChunkController : MonoBehaviour
{
    [SerializeField] private Transform _endAnchor;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Transform _obstacle;
    [SerializeField] private MeshRenderer _chunkMeshRenderer;
    private Renderer _spawnedCristalRenderer;
    public Transform EndAnchor => _endAnchor;

    public bool isBehind => _endAnchor.position.z <= 0;

    public void Start()
    {
        GameEventService.OnChunkColorUpdated += HandleChunkColorUpdated;
        GameEventService.OnCristalColorUpdated += HandleCristalColorUpdated;

        int levelIndex = 1;
        bool isInfiniteMode = false;

        if (SaveService.TryLoad(out SaveData saveData))
        {
            levelIndex = saveData.LevelIndex;
            isInfiniteMode = saveData.isInfiniteMode;
        }
        
        SOLevelParameters parameters;

        if (isInfiniteMode)
        {
            parameters = ScriptableObjectDataBase.Get<SOLevelParameters>("LevelInfinite");
        }
        else
        {
            parameters = ScriptableObjectDataBase.Get<SOLevelParameters>("Level" + levelIndex);
        }

        // Sécurités pour ne pas avoir d'erreur au GameOver.
        if (parameters == null)
        {
            return;
        }
        if (_chunkMeshRenderer == null)
        {
            return;
        }

        _chunkMeshRenderer.material = parameters.GetRandomChunkMaterial();

            if (parameters.CristalSpawnChance != 0)
            {
                bool randomSpawnChance = UnityEngine.Random.Range(0, 100) <= parameters.CristalSpawnChance;

                if (randomSpawnChance)
                {
                    CollectibleTemplate template = parameters.CristalTemplate;
                    GameObject cristal = CollectibleCreator.Create(template);

                    cristal.transform.position = _spawnPoint.position;
                    cristal.transform.SetParent(_obstacle.transform);

                _spawnedCristalRenderer = cristal.GetComponent<Renderer>();
                _spawnedCristalRenderer.material = parameters.GetRandomCristalMaterial();
                }
            }

        if (parameters.HeartSpawnChance != 0 && _spawnedCristalRenderer == null)
        {
            bool randomSpawnChance = UnityEngine.Random.Range(0, 100) <= parameters.HeartSpawnChance;

            if (randomSpawnChance)
            {
                CollectibleTemplate template = parameters.HeartTemplate;
                GameObject heart = CollectibleCreator.Create(template);

                heart.transform.position = _spawnPoint.position;
                heart.transform.SetParent(_obstacle.transform);
            }
        }
    }
    private void OnDestroy()
    {
        GameEventService.OnChunkColorUpdated -= HandleChunkColorUpdated;
        GameEventService.OnCristalColorUpdated -= HandleCristalColorUpdated;
    }

    private void HandleCristalColorUpdated(Material cristalMaterial)
    {
        if (_spawnedCristalRenderer != null)
        {
            _spawnedCristalRenderer.material = cristalMaterial;
        }
    }

    private void HandleChunkColorUpdated(Material newChunkMaterial)
    {
        _chunkMeshRenderer.material = newChunkMaterial;
    }
}
