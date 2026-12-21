using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class NinjaController : MonoBehaviour
{
    [SerializeField] float climbSpeed = 6f;
    [SerializeField] float switchSpeed = 40f;
    [SerializeField] float leftX = -3.1f, rightX = 3.1f;
    [SerializeField] float minSwipe = 40f;

    Vector2 swipeStart;
    bool tracking;
    float targetX;

    void Awake()
    {
        if (!TryGetComponent(out BoxCollider2D box))
            box = gameObject.AddComponent<BoxCollider2D>();

        if (box == null)
        {
            Debug.LogError("Player has 3D components. Use a 2D Square sprite.");
            return;
        }
        box.isTrigger = true;

        if (!TryGetComponent(out Rigidbody2D body))
            body = gameObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
    }

    void Start()
    {
        targetX = leftX;
        transform.position = new Vector3(leftX, transform.position.y, 0);
    }

    void Update()
    {
        var p = Pointer.current;
        if (p != null)
        {
            if (p.press.wasPressedThisFrame)
            {
                swipeStart = p.position.ReadValue();
                tracking = true;
            }

            if (tracking && (p.press.isPressed || p.press.wasReleasedThisFrame))
            {
                float dx = p.position.ReadValue().x - swipeStart.x;
                if (Mathf.Abs(dx) > minSwipe)
                {
                    targetX = dx > 0 ? rightX : leftX;
                    tracking = false;
                }
            }
        }

        var pos = transform.position;
        pos.x = Mathf.MoveTowards(pos.x, targetX, switchSpeed * Time.deltaTime);
        pos.y += climbSpeed * Time.deltaTime;
        transform.position = pos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Hit: " + other.name + ", tag: " + other.tag);

        if (other.CompareTag("Obstacle"))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}