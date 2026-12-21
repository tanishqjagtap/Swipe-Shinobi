using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    [SerializeField] float speed = 6f;

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);
    }
}