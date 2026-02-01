using Components.Data;
using System;
using UnityEngine;

public static class GameEventService
{
    public static Action OnCollision;
    public static Action OnCristalPicked;
    public static Action OnHeartPicked;
    public static Action OnGameStarted;

    public static Action<Material> OnChunkColorUpdated;
    public static Action<Material> OnCristalColorUpdated;

    public static Action<int> OnPlayerLifeUpdated;
    public static Action<int> OnCristalCountUpdated;

    public static Action<bool> OnCountdownState;
    public static Action<bool> OnGameOverState;
    public static Action<bool> OnGameState;

    public static Action<float> OnTimeScoreUpdated;
    public static Action<float> OnSpeedUpdated;
    public static Action<float> OnCountdownTick;

    public static Action<SOLevelParameters> OnLevelParametersUpdated;
}
