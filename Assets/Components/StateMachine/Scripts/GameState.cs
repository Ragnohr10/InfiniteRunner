using Components.Data;
using Components.SODataBase;
using UnityEditor.Overlays;
using UnityEngine;

namespace Components.StateMachine
{
    public class GameState : State
    {
        private int _currentLife;
        private int _cristalCount;
        private float _timeScore;
        private SOLevelParameters _currentLevelParameters;

        private bool _isEndlessMode;
        private float _endlessModeTimer;
        private float _currentSpeed;

        public GameState(StateMachine stateMachine, SOLevelParameters levelParameters) : base(stateMachine, levelParameters)
        {
            _currentLevelParameters = levelParameters;
            _currentSpeed = levelParameters.Speed;
        }

        public override void Enter()
        {
            GameEventService.OnGameState?.Invoke(true);
            GameEventService.OnCristalCountUpdated?.Invoke(_cristalCount);
            GameEventService.OnCollision += HandleCollision;
            GameEventService.OnCristalPicked += HandleCristalPicked;
            GameEventService.OnHeartPicked += HandleHeartPicked;
            _cristalCount = 0;
            _timeScore = 0;
            _currentLife = LevelParameters.PlayerLife;
        }

        public override void Update()
        {
            _timeScore += Time.deltaTime;
            GameEventService.OnTimeScoreUpdated?.Invoke(_timeScore);
            if (_isEndlessMode)
            {
                _endlessModeTimer += Time.deltaTime;

                if (_endlessModeTimer >= _currentLevelParameters.SpeedIncreaseInterval)
                {
                    // Reset le timer
                    _endlessModeTimer = 0f;
                    _currentSpeed += _currentLevelParameters.SpeedIncreaseAmount;

                    Debug.Log("Vitesse augmentée. Nouvelle vitesse : " + _currentSpeed);

                    GameEventService.OnSpeedUpdated?.Invoke(_currentSpeed);
                }
            }
        }

        public override void Exit()
        {
            GameEventService.OnGameState?.Invoke(false);
            GameEventService.OnCollision -= HandleCollision;
            GameEventService.OnCristalPicked -= HandleCristalPicked;
            GameEventService.OnHeartPicked -= HandleHeartPicked;
        }
        private void HandleCristalPicked()
        {
            _cristalCount++;
            GameEventService.OnCristalCountUpdated?.Invoke(_cristalCount);

            if(_currentLevelParameters.CristalPickedToLevelUp > 0)
            {
                if (_cristalCount >= _currentLevelParameters.CristalPickedToLevelUp && !_isEndlessMode)
                {
                    LevelUp();
                }
            }
        }

        private void HandleHeartPicked()
        {
            // Cannot exceed maximum life for the level.
            if (_currentLife == LevelParameters.PlayerLife)
            {
                return;
            }

            _currentLife++;
            GameEventService.OnPlayerLifeUpdated?.Invoke(_currentLife);
        }
        private void LevelUp()
        {

            if (!SaveService.TryLoad(out SaveData saveData))
            {
                saveData = new SaveData();
                saveData.LevelIndex = 1;
            }

            int nextLevel = saveData.LevelIndex + 1;

            SOLevelParameters LevelParameters = ScriptableObjectDataBase.Get<SOLevelParameters>("Level" + saveData.LevelIndex);

            if (LevelParameters != null)
            {
                saveData.LevelIndex = nextLevel;
                saveData.isInfiniteMode = false;
                SaveService.Save(saveData);

                _currentLevelParameters = LevelParameters;
                _cristalCount = 0;
                _isEndlessMode = false;

                GameEventService.OnLevelParametersUpdated?.Invoke(LevelParameters);
                GameEventService.OnCristalCountUpdated?.Invoke(_cristalCount);
                GameEventService.OnChunkColorUpdated?.Invoke(LevelParameters.GetRandomChunkMaterial());
                GameEventService.OnCristalColorUpdated?.Invoke(LevelParameters.GetRandomCristalMaterial());
            }
            else
            {
                SOLevelParameters EndlessMode = ScriptableObjectDataBase.Get<SOLevelParameters>("LevelInfinite");
                saveData.isInfiniteMode = true;
                SaveService.Save(saveData);

                _isEndlessMode = true;
                _endlessModeTimer = 0f;
                _currentSpeed = EndlessMode.Speed;
                _currentLevelParameters = EndlessMode;

                Debug.Log("Niveau maximum atteint, passage en mode infini");

                GameEventService.OnLevelParametersUpdated?.Invoke(EndlessMode);
                GameEventService.OnCristalCountUpdated?.Invoke(_cristalCount);
                GameEventService.OnChunkColorUpdated?.Invoke(EndlessMode.GetRandomChunkMaterial());
               GameEventService.OnCristalColorUpdated?.Invoke(EndlessMode.GetRandomCristalMaterial());
            }
        }
        private void HandleCollision()
        {
            _currentLife--;
            Debug.Log($"New life: {_currentLife}");
            GameEventService.OnPlayerLifeUpdated?.Invoke(_currentLife);

            if (_currentLife <= 0)
            {
                StateMachine.ChangeState(new GameOverState(StateMachine, _currentLevelParameters, _timeScore, _cristalCount));
            }
        }
    }
}
