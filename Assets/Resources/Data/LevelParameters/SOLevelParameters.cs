using System.Collections.Generic;
using UnityEngine;

namespace Components.Data

{
    [CreateAssetMenu(menuName = "Data/LevelParameters")]
    public class SOLevelParameters : ScriptableObject
    {
        [SerializeField] private int _playerLife = 3;
        [SerializeField] private float _speed;
        [SerializeField] private int _cristalPickedToLevelUp = 0;
        [SerializeField] private List<Material> _cristalMaterials;
        [SerializeField] private List<Material> _chunkMaterials;

        [SerializeField] private List<GameObject> _chunkPrefabs;

        [SerializeField] private CollectibleTemplate _cristalTemplate;
        [SerializeField, Range(0, 99)] private int _cristalSpawnChance;

        [SerializeField] private CollectibleTemplate _heartTemplate;
        [SerializeField, Range(0, 99)] private int _heartSpawnChance;

        [Header("Mode infini (si niveau maximum atteint)")]
        [SerializeField] private float _speedIncreaseInterval = 10f;
        [SerializeField] private float _speedIncreaseAmount = 0.5f;

        public int PlayerLife => _playerLife;
        public float Speed => _speed;
        public int CristalPickedToLevelUp => _cristalPickedToLevelUp;

        public float SpeedIncreaseInterval => _speedIncreaseInterval;
        public float SpeedIncreaseAmount => _speedIncreaseAmount;
        public CollectibleTemplate CristalTemplate => _cristalTemplate;
        public int CristalSpawnChance => _cristalSpawnChance;

        public CollectibleTemplate HeartTemplate => _heartTemplate;
        public int HeartSpawnChance => _heartSpawnChance;
        public Material GetRandomCristalMaterial() => _cristalMaterials[Random.Range(0, _cristalMaterials.Count)];
        public Material GetRandomChunkMaterial() => _chunkMaterials[Random.Range(0, _chunkMaterials.Count)];

        public List<GameObject> ChunkPrefabs => _chunkPrefabs;
    }
}

