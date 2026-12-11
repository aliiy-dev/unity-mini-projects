using UnityEngine;

// Tanga: aylanib turadi, o'yinchi tegsa yo'qoladi va ochko beradi.
public class Coin : MonoBehaviour
{
    public static int ActiveCount;   // sahnada nechta tanga qolgani

    public float rotateSpeed = 120f;
    public float bobHeight = 0.2f;

    Vector3 basePosition;

    void OnEnable() { ActiveCount++; }
    void OnDisable() { ActiveCount--; }

    void Start()
    {
        basePosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
        // Yuqori-pastga chayqalish
        transform.position = basePosition + Vector3.up * Mathf.Sin(Time.time * 3f) * bobHeight;
    }

    // Collider "Is Trigger" bo'lganda, biror narsa ichiga kirsa chaqiriladi
    void OnTriggerEnter(Collider other)
    {
        if (!GameManager.IsPlaying) return;
        if (other.GetComponent<PlayerController>() == null) return;

        GameManager.Instance.CollectCoin();
        Destroy(gameObject);
    }
}
