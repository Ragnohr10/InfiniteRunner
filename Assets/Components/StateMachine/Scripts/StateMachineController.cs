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
            if (SaveService.TryLoad(out SaveData saveData))
            {
                saveData.LevelIndex = 1;
                saveData.isInfiniteMode = false;
                SaveService.Save(saveData);
            }

            SOLevelParameters parameters = ScriptableObjectDataBase.Get<SOLevelParameters>("Level1");

            _stateMachine = new StateMachine();
            var initialState = new CountdownState(_stateMachine, parameters);
            _stateMachine.ChangeState(initialState);
        }

        public void Update() => _stateMachine.Update();
    }
}