using UnityEngine;

/// <summary>
/// Moves the player character across the room floor using WASD / Arrow keys.
/// </summary>
public class RoomMover : MonoBehaviour
{
    // Movement speed in units per second (editable in the Inspector)
    [SerializeField] private float moveSpeed = 5f;

    void Start()
    {
        PrintInstructions();
    }

    void Update()
    {
        MovePlayer();
    }

    // Prints welcome instructions to the Console once at the start
    void PrintInstructions()
    {
        Debug.Log("Welcome to Roomify: Smart Workspace Simulator!");
        Debug.Log("Move around the room with WASD or the Arrow keys.");
        Debug.Log("Click on locked furniture to unlock it.");
    }

    // Reads keyboard input and moves the player on the X/Z plane
    void MovePlayer()
    {
        // Multiply by deltaTime so speed is frame-rate independent
        float xValue = Input.GetAxis("Horizontal") * Time.deltaTime * moveSpeed;
        float zValue = Input.GetAxis("Vertical") * Time.deltaTime * moveSpeed;

        // Y stays 0 so the player stays on the floor
        transform.Translate(xValue, 0f, zValue);
    }
}
