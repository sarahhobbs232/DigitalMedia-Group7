using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameStatManager
{
    public const string MainMenuScene = "MainMenu";
    public const string GameOverScene = "GameOver";
    public const string VictoryScene = "Victory";
    public const int StartingHealth = 3;
    public const int RoundsToWin = 3;

    private static string[] SceneNames = {"BulletHell", "CircleClicker", "FPSShooter", "Platformer"};
    public static int health = StartingHealth;
    public static int score = 0;

    // A round is one trip through every stage. Each round plays 25% faster than the last.
    public static int round { get; private set; } = 1;
    public static float Difficulty => 1f + 0.25f * (round - 1);

    // Score of the run that just ended, shown on the Game Over and Victory screens.
    public static int finalScore { get; private set; }

    // Resets static state when entering Play Mode with domain reload turned off.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        health = StartingHealth;
        score = 0;
        round = 1;
        finalScore = 0;
    }

    public static bool IsMinigameScene(string sceneName)
    {
        return System.Array.IndexOf(SceneNames, sceneName) >= 0;
    }

    public static void LoadScene(int index = 0){
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneNames[index]);
    }

    // Use this after a minigame ends: goes to the next minigame, to Game Over if out of health,
    // or to Victory once the last round is cleared. Going back to stage 0 starts a new round.
    public static void AdvanceToScene(int nextIndex){
        if (health <= 0)
            GameOver();
        else if (nextIndex == 0 && ++round > RoundsToWin)
            Victory();
        else
            LoadScene(nextIndex);
    }

    public static void addScore(int increase){
        score += increase;
    }

    public static void takeDamage(int decrease = 1, bool endRunWhenEmpty = true){
        health -= decrease;
        if(health <= 0 && endRunWhenEmpty){
            GameOver();
        }
    }

    public static void ResetRun(){
        health = StartingHealth;
        score = 0;
        round = 1;
    }

    public static void StartNewRun(){
        StartRunAt(0);
    }

    // Stage select: a normal run that begins at the given stage.
    public static void StartRunAt(int index){
        ResetRun();
        LoadScene(index);
    }

    // Kept so older calls still work.
    public static void restartGame(){
        StartNewRun();
    }

    public static void GameOver(){
        finalScore = score;
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameOverScene);
    }

    private static void Victory(){
        finalScore = score;
        Time.timeScale = 1f;
        SceneManager.LoadScene(VictoryScene);
    }

    public static void ReturnToMainMenu(){
        ResetRun();
        Time.timeScale = 1f;
        SceneManager.LoadScene(MainMenuScene);
    }

    public static void QuitGame(){
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
