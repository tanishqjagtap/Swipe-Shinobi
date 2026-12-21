using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float offsetY = 6f;

    void LateUpdate()
    {
        if (player == null) return;

        transform.position = new Vector3(
            transform.position.x,
            player.position.y + offsetY,
            transform.position.z);
    }
}