using UnityEngine;

public class MainMenu : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 1f;
        GameStatManager.ResetRun();
    }

    public void StartGame()
    {
        GameStatManager.StartNewRun();
    }

    // Stage select buttons. The index is the stage's place in GameStatManager.SceneNames.
    public void StartStage(int index)
    {
        GameStatManager.StartRunAt(index);
    }

    public void QuitGame()
    {
        GameStatManager.QuitGame();
    }
}
