using UnityEngine;
using Component.SceneLoader;

public class UIMainMenuController : MonoBehaviour
{

    public void PlayGame()
    {
        // Load Scene
        SceneLoaderService.LoadLevel();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif

    }
}
