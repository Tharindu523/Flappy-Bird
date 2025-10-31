using UnityEngine;

/// <summary>
/// Controls the movement and recycling of a single ground section to create an infinite loop.
/// </summary>
public class GroundMover : MonoBehaviour
{
    // The width of this specific ground section in world units.
    // Set this value in the Unity Inspector.
    public float groundWidth = 8.32f;
    public float speed = 2f;

    // The point at which the ground piece needs to be recycled (when its left edge 
    // moves off the left side of the camera view). 
    // This value is determined by the camera size and should be set to negative.
    public float recycleX = -8.32f;

    void Update()
    {
        // Check if the game is over. If so, stop moving immediately.
        if (GameManager.I != null && GameManager.I.gameOver)
        {
            return;
        }

        // Apply movement: Move left using the global game speed.

        transform.Translate(Vector3.left * speed * Time.deltaTime);

        // Check for recycling: If the ground section has moved past the recycle point, reposition it.
        if (transform.position.x < recycleX)
        {
            // Calculate the total distance of two ground pieces combined (e.g., 20 + 20 = 40).
            float totalWidth = groundWidth * 2f;

            // Reposition the ground piece to the far right, exactly where the next
            // section should begin, creating a seamless loop.
            transform.position = new Vector3(transform.position.x + totalWidth, transform.position.y, transform.position.z);
        }
    }
}