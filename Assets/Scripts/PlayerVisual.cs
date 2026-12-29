using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] float wallOffset = 0f;   // moves the art toward the wall; adjust by eye

    SpriteRenderer sprite;
    Transform player;                          // the parent object (Player)

    void Awake()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
        player = transform.parent;
    }

    void LateUpdate()
    {
        // Is the player on the left half of the screen?
        bool onLeft = player.position.x < 0f;

        // Mirror the art on the left wall so the ninja faces up on both sides
        sprite.flipX = onLeft;

        // Rotate the art so the feet point at the wall
        transform.localRotation = Quaternion.Euler(0f, 0f, onLeft ? -90f : 90f);

        // Push the art toward the wall
        transform.localPosition = new Vector3(onLeft ? -wallOffset : wallOffset, 0f, 0f);
    }
}