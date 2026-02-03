using Components.Data;
using Components.SODataBase;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Generate random chunks and translate them.
/// </summary>
public class ObstacleGenerator : MonoBehaviour
{
    [Header("Parameters")]
    [SerializeField, Tooltip("Translation in m/s")] private float _translationSpeed = 1f;
    [SerializeField] private int _activeChunksCount = 5;
    [SerializeField] private int _behindChunksCount = 2;
    [SerializeField] private bool _preventSameChunkGeneration = true;


    [Header("Prefabs")]

    private ChunkController[] _chunkPrefabs;

    private readonly List<ChunkController> _activeChunks = new ();
    private ChunkController LastChunk => _activeChunks[_activeChunks.Count - 1];

    private int _lastChunkIndex = 0;
    private bool _enabled;

    private void Start()
    {
        int levelIndex = 1;
        if (SaveService.TryLoad(out SaveData saveData))
        {
            levelIndex = saveData.LevelIndex;
        }

        var parameters = ScriptableObjectDataBase.Get<SOLevelParameters>("Level" + levelIndex);
        _translationSpeed = parameters.Speed;

        List<GameObject> chunkList = parameters.ChunkPrefabs;

        _chunkPrefabs = new ChunkController[chunkList.Count];

        for (int i = 0; i < chunkList.Count; i++)
        {
            _chunkPrefabs[i] = chunkList[i].GetComponent<ChunkController>();
        }
        AddBaseChunks();
        GameEventService.OnGameState += HandleGameState;
        GameEventService.OnLevelParametersUpdated += HandleLevelParametersUpdated;
        GameEventService.OnSpeedUpdated += HandleSpeedUpdated;
    }

    private void OnDestroy()
    {
        GameEventService.OnGameState -= HandleGameState;
        GameEventService.OnLevelParametersUpdated -= HandleLevelParametersUpdated;
        GameEventService.OnSpeedUpdated -= HandleSpeedUpdated;
    }
    private void HandleGameState(bool enterState)
    {
        _enabled = enterState;
    }

    private void HandleLevelParametersUpdated(SOLevelParameters newParameters)
    {
        _translationSpeed = newParameters.Speed;
        Debug.Log("Vitesse mise à jour: " + _translationSpeed);
    }

    private void HandleSpeedUpdated(float newSpeed)
    {
        _translationSpeed = newSpeed;
    }

    private void AddBaseChunks()
    {
        for (int i = 0; i < _activeChunksCount; ++i)
        {
            // First chunk is always at the origin.
            if(i == 0)
            {
                AddChunk(Vector3.zero);
                continue;
            }
            AddChunk(LastChunk.EndAnchor.position);
        }
    }

    private ChunkController AddChunk(Vector3 position)
    {
        // avoid generating the same chunk twice in a row.
        var newChunkIndex = Random.Range(0, _chunkPrefabs.Length);

        if(_preventSameChunkGeneration)
        {
            for (int i = 0; i < 10; i++)
            {
                if (newChunkIndex == _lastChunkIndex)
                {
                    newChunkIndex = Random.Range(0, _chunkPrefabs.Length);
                }
            }
            _lastChunkIndex = newChunkIndex;
        }

        ChunkController chunk = Instantiate(_chunkPrefabs[newChunkIndex], transform);
        chunk.transform.position = position;
        _activeChunks.Add(chunk);

        return chunk;
    }

    private void Update()
    {
        if(!_enabled)
        {
            return;
        }

        foreach (ChunkController chunk in _activeChunks)
        {
            chunk.transform.Translate(Vector3.back * _translationSpeed * Time.deltaTime);
        }

        UpdateChunks();
    }

    private void UpdateChunks()
    {
        List<ChunkController> behindChunks = new();
        // Destroy chunks behind the camera.
        foreach (var chunk in _activeChunks)
        {
            if(chunk.isBehind)
            {
                behindChunks.Add(chunk);

            }
        }

        if(behindChunks.Count > _behindChunksCount)
        {
            int chunkToDeleteCount = behindChunks.Count - _behindChunksCount;

            for (int i = 0; i < chunkToDeleteCount; i++)
            {
                var chunkToDelete = behindChunks[i];
                _activeChunks.Remove(chunkToDelete);
                Destroy(chunkToDelete.gameObject);
            }
        }

        int missingChunkCount = _activeChunksCount - _activeChunks.Count;
        for (int i = 0; i < missingChunkCount; i++)
        {
            AddChunk(LastChunk.EndAnchor.position);
        }
    }
}
