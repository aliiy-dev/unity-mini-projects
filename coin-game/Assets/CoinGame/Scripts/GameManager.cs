using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// O'yin qoidalari: ochko, vaqt, g'alaba/mag'lubiyat va ekrandagi yozuvlar.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static bool IsPlaying { get; private set; }

    public float timeLimit = 60f;

    int score;
    int totalCoins;
    float timeLeft;
    string endMessage;

    GUIStyle hudStyle, bigStyle;

    void Awake()
    {
        Instance = this;
        IsPlaying = true;
        timeLeft = timeLimit;
    }

    void Start()
    {
        totalCoins = Coin.ActiveCount;
    }

    void Update()
    {
        if (IsPlaying)
        {
            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                EndGame("Vaqt tugadi! :(");
            }
        }

        var kb = Keyboard.current;
        if (kb != null && kb.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void CollectCoin()
    {
        score++;
        if (score >= totalCoins)
            EndGame("G'ALABA! Hamma tangalar yig'ildi!");
    }

    void EndGame(string message)
    {
        IsPlaying = false;
        endMessage = message;
    }

    // OnGUI: eng oddiy usulda ekranga matn chiqarish
    void OnGUI()
    {
        if (hudStyle == null)
        {
            hudStyle = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold };
            hudStyle.normal.textColor = Color.white;
            bigStyle = new GUIStyle(hudStyle) { fontSize = 48, alignment = TextAnchor.MiddleCenter };
            bigStyle.normal.textColor = Color.yellow;
        }

        GUI.Label(new Rect(20, 15, 500, 40), $"Tangalar: {score} / {totalCoins}", hudStyle);
        GUI.Label(new Rect(20, 55, 500, 40), $"Vaqt: {Mathf.CeilToInt(timeLeft)}", hudStyle);

        if (!IsPlaying)
        {
            var r = new Rect(0, Screen.height / 2f - 80, Screen.width, 160);
            GUI.Label(r, endMessage + "\nQayta boshlash: R", bigStyle);
        }
    }
}
