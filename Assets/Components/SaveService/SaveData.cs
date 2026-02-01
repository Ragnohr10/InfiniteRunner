using System;

[Serializable]
public class SaveData
{
    public string PlayerName;
    public int RunCount;
    public int LevelIndex = 1;
    public int CristalPicked;
    public float BestTimeSurvived;
    public bool isInfiniteMode;
}
