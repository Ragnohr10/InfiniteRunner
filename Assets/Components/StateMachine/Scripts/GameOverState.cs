using Components.Data;

namespace Components.StateMachine
{
    public class GameOverState : State
    {
        private readonly float _finalScore;
        private readonly int _cristalCollected;
        public GameOverState(StateMachine stateMachine, SOLevelParameters levelParameters, float finalScore, int cristals) : base(stateMachine, levelParameters)
        {
            _finalScore = finalScore;
            _cristalCollected = cristals;
        }
        private void SaveScoreResults()
        {
            if (!SaveService.TryLoad(out SaveData saveData))
            {
                saveData = new SaveData();
            }
            bool isNewRecord = _finalScore > saveData.BestTimeSurvived;

            if(isNewRecord)
            {
                saveData.BestTimeSurvived = _finalScore;
            }
            saveData.CristalPicked = _cristalCollected;

            SaveService.Save(saveData);
        }
        public override void Enter()
        {
            GameEventService.OnGameOverState?.Invoke(true);
            SaveScoreResults();

        }

        public override void Update()
        {
        }

        public override void Exit()
        {
            GameEventService.OnGameOverState?.Invoke(false);

        }
    }
}
