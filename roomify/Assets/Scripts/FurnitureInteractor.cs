using UnityEngine;

/// <summary>
/// Unlocks a piece of furniture when it is clicked.
/// Attach to a furniture object that has a Collider and a MeshRenderer.
/// </summary>
public class FurnitureInteractor : MonoBehaviour
{
    // Tag a locked item must have to be unlocked
    [SerializeField] private string lockedTag = "LockedItem";

    // Tag given to the item after it is unlocked
    [SerializeField] private string unlockedTag = "UnlockedItem";

    // Color applied to the item after it is unlocked
    [SerializeField] private Color unlockedColor = Color.green;

    // Called by Unity when this object's Collider is clicked
    void OnMouseDown()
    {
        if (gameObject.CompareTag(lockedTag))
        {
            GetComponent<MeshRenderer>().material.color = unlockedColor;
            gameObject.tag = unlockedTag;
            Debug.Log(gameObject.name + " has been unlocked!");
        }
    }
}
