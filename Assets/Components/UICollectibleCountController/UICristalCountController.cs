using Components.Data;
using Components.SODataBase;
using TMPro;
using UnityEngine;

public class UICristalCountController : MonoBehaviour
{
    [SerializeField] private TMP_Text _cristalCountText;
    private int _cristalCountToLevelUp;
    private bool isInfinite;

    private void Start()
    {
        int levelIndex = 1;
        isInfinite = false;

        if (SaveService.TryLoad(out SaveData saveData))
        {
            levelIndex = saveData.LevelIndex;
            isInfinite = saveData.isInfiniteMode;
        }
        if (isInfinite)
        {
            var parameters = ScriptableObjectDataBase.Get<SOLevelParameters>("LevelInfinite");
            _cristalCountToLevelUp = 0;

            GameEventService.OnCristalCountUpdated += UpdateCristalCount;
        }
        else
        {
            var parameters = ScriptableObjectDataBase.Get<SOLevelParameters>("Level" + levelIndex);

            _cristalCountToLevelUp = parameters.CristalPickedToLevelUp;

            UpdateCristalCount(parameters.CristalPickedToLevelUp);

            GameEventService.OnLevelParametersUpdated += UpdateCristalToLevelUp;
            GameEventService.OnCristalCountUpdated += UpdateCristalCount;
        }
    }

    private void UpdateCristalToLevelUp(SOLevelParameters parameters)
    {
        _cristalCountToLevelUp = parameters.CristalPickedToLevelUp;
        if(_cristalCountToLevelUp > 500)
        {
            isInfinite = true;
        }
        Debug.Log("Cristal Count to level up updated !");
    }

    private void UpdateCristalCount(int cristalCount)
    {
        if(!isInfinite)
        {
            _cristalCountText.text = "Cristals :" + cristalCount + " / " + _cristalCountToLevelUp;

        }
        else
        {
            _cristalCountText.text = "Cristals :" + cristalCount;
        }
    }

    private void OnDestroy()
    {
        GameEventService.OnCristalCountUpdated -= UpdateCristalCount;
        GameEventService.OnLevelParametersUpdated -= UpdateCristalToLevelUp;
    }
}
