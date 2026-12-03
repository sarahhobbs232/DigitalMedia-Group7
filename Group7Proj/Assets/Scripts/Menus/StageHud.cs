using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// On the PauseMenu prefab, so every stage gets hearts, a status line and the "what to do" card.
public class StageHud : MonoBehaviour
{
    private static StageHud instance;

    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private TMP_Text runText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject introCard;
    [SerializeField] private TMP_Text introTitle;
    [SerializeField] private TMP_Text introBody;

    public static void SetStatus(string text)
    {
        if (instance != null)
            instance.statusText.text = text;
    }

    void Awake()
    {
        instance = this;
        statusText.text = "";

        switch (SceneManager.GetActiveScene().name)
        {
            case "BulletHell":
                introTitle.text = "DODGE!";
                introBody.text = "Survive 5 seconds without getting hit.\nMove with <b>W A S D</b>\nThe rocket aims at you. Move when its line appears!";
                break;
            case "CircleClicker":
                introTitle.text = "CLICK!";
                introBody.text = "Hit the target 10 times in 10 seconds.\nAim and click with the <b>MOUSE</b>";
                break;
            case "Platformer":
                introTitle.text = "REACH THE FLAG!";
                introBody.text = "Get to the green flag before time runs out.\nMove with <b>A D</b>, jump with <b>W</b>\nThe arrow fires when you enter its hallway!";
                break;
        }

        StartCoroutine(ShowIntro());
    }

    void Update()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].sprite = i < GameStatManager.health ? fullHeart : emptyHeart;
        runText.text = $"Round {GameStatManager.round} / {GameStatManager.RoundsToWin}    Score {GameStatManager.score}";
    }

    // Freezes the stage until the player presses something or the card times out.
    private IEnumerator ShowIntro()
    {
        Time.timeScale = 0f;
        introCard.SetActive(true);

        float shownFor = 0f;
        float limit = GameStatManager.round == 1 ? 6f : 2f;
        while (shownFor < limit && !(shownFor > 0.5f && AnyPress()))
        {
            yield return null;
            shownFor += Time.unscaledDeltaTime;
        }

        introCard.SetActive(false);
        Time.timeScale = 1f;
    }

    private static bool AnyPress()
    {
        return (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);
    }
}
