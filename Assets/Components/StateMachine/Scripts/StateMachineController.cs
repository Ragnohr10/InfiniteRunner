using Components.Data;
using Components.SODataBase;
using UnityEngine;

namespace Components.StateMachine
{
    public class StateMachineController : MonoBehaviour
    {
        private StateMachine _stateMachine;

        private void Start()
        {
            int levelIndex = 1;
            bool isInfiniteMode = false;
            if(SaveService.TryLoad(out SaveData saveData))
            {
                if (saveData.isInfiniteMode)
                {
                    saveData.isInfiniteMode = false;
                    // C'est cette ligne qui manquait :
                    SaveService.Save(saveData);

                    Debug.Log("Mode infini désactivé dans la sauvegarde au lancement de la partie.");
                }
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

            _stateMachine = new StateMachine();
            var initialState = new CountdownState(_stateMachine, parameters);

            _stateMachine.ChangeState(initialState);
        }

        public void Update() => _stateMachine.Update();
    }
}

