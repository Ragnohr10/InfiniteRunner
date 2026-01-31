using UnityEngine;

namespace Components.StateMachine
{
    public class StateMachine
    {
        // Get = Uniquement la StateMachine peut définir son CurrentState.
        // Les autres scripts ne peuvent pas modifier le comportement de la StateMachine.
        public State CurrentState { get; private set; }

        public void ChangeState(State newState)
        {
            //Si on est déjà dans un état, on lui dit de se terminer proprement.
            CurrentState?.Exit();
            //On remplace l'ancien état par le nouveau.
            CurrentState = newState;
            //On dit au nouvel Etat de s'initialiser.
            CurrentState.Enter();
        }
        public void Update() => CurrentState?.Update();
    }
}

