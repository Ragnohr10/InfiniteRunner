using Components.Data;
using TMPro;
using UnityEngine;

public class UILevelController : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private TMP_Text _levelText;

    private void Start()
    {
        SetLevel(null);
        GameEventService.OnLevelParametersUpdated += SetLevel;
    }

    private void SetLevel(SOLevelParameters parameters)
    {
        int levelIndex = 0;
        bool isInfinite = false;

        if (SaveService.TryLoad(out SaveData saveData))
        {
            levelIndex = saveData.LevelIndex;
            isInfinite = saveData.isInfiniteMode;
        }

        if (isInfinite)
        {
            _levelText.text = "Level: Endless";
        }
        else
        {
            _levelText.text = "Level: " + levelIndex;
        }
    }

    private void OnDestroy()
    {
        GameEventService.OnLevelParametersUpdated -= SetLevel;
    }
}
