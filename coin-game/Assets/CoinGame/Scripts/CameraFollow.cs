using UnityEngine;

// Kamera o'yinchini silliq kuzatib boradi.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 10f, -10f);
    public float smooth = 5f;

    // LateUpdate: hamma harakatlar tugagandan keyin chaqiriladi — kamera uchun ideal
    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
        transform.LookAt(target.position);
    }
}
