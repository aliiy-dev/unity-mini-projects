using UnityEngine;

/// <summary>
/// Tracks time spent in focus mode and awards coins at a fixed interval.
/// </summary>
public class RoomTimer : MonoBehaviour
{
    // Whether the player is currently in focus mode
    [SerializeField] private bool isFocusMode = true;

    // Seconds of focus required to earn one coin
    [SerializeField] private float secondsPerCoin = 10f;

    // Coins awarded each time the interval is reached
    [SerializeField] private int coinsPerReward = 1;

    // Total focus time in seconds (visible in the Inspector for debugging)
    [SerializeField] private float focusTime = 0f;

    // Total coins earned so far
    [SerializeField] private int coins = 0;

    // Focus time accumulated toward the next coin
    private float timeSinceLastCoin = 0f;

    void Update()
    {
        if (!isFocusMode)
        {
            return;
        }

        focusTime += Time.deltaTime;
        timeSinceLastCoin += Time.deltaTime;

        // Award a coin each time the interval is reached
        if (timeSinceLastCoin >= secondsPerCoin)
        {
            timeSinceLastCoin -= secondsPerCoin;
            coins += coinsPerReward;
            Debug.Log("Focus time: " + Mathf.FloorToInt(focusTime) + "s | Coins: " + coins);
        }
    }
}
