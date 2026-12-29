using UnityEngine;

public class BrickFaller : MonoBehaviour
{
    [SerializeField] float fallSpeed = 8f;   // units per second

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }
}