using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Circle circle;
    public int nextSceneIndex = 3;
    public float timeLimit = 10f;
    public int target = 10;

    float timeLeft;
    int clicks;
    bool gameOver;
    SceneResultTransition sceneTransition;

    void Start()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            sceneTransition = mainCamera.GetComponent<SceneResultTransition>();
            if (sceneTransition == null)
                sceneTransition = mainCamera.gameObject.AddComponent<SceneResultTransition>();
        }

        timeLeft = timeLimit;
        circle.transform.localScale /= GameStatManager.Difficulty;
        circle.MoveToRandomSpot();
        UpdateUI();
    }

    void Update()
    {
        if (gameOver) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame(false);
        }
        UpdateUI();
    }

    public void RegisterClick()
    {
        if (gameOver || Time.timeScale == 0f) return;

        clicks++;
        GameFeel.Burst(circle.transform.position, Color.cyan);
        AudioManager.Play("sfx_hit");
        if (clicks >= target) EndGame(true);
        else circle.MoveToRandomSpot();
        UpdateUI();
    }

    void EndGame(bool won)
    {
        gameOver = true;
        GameStatManager.addScore(100 * clicks);
        if (!won)
            GameStatManager.takeDamage(1, false);

        if (sceneTransition != null)
            sceneTransition.Play(circle.transform, won, nextSceneIndex);
        else
            GameStatManager.AdvanceToScene(nextSceneIndex);
    }

    void UpdateUI()
    {
        StageHud.SetStatus(clicks + " / " + target + "    Time " + timeLeft.ToString("F1"));
    }
}