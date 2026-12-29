using UnityEngine;

[DefaultExecutionOrder(100)]
public class ParallaxLayer : MonoBehaviour
{
    [Tooltip("ON = the image repeats upward forever (needs seamless art). OFF = one static image stuck to the camera.")]
    [SerializeField] bool repeatVertically = true;

    [Tooltip("1 = glued to the camera, 0 = fixed in the world.")]
    [Range(0f, 1f)]
    [SerializeField] float followCamera = 0.8f;

    Transform cam;
    float tileHeight;   // height of one tile in WORLD units (includes the object's scale)

    void Start()
    {
        cam = Camera.main.transform;
        if (!repeatVertically) return;

        var sr = GetComponent<SpriteRenderer>();
        float localTile = sr.sprite.bounds.size.y;

        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(sr.sprite.bounds.size.x, localTile * 3f);

        // The important line: multiply by the object's scale
        tileHeight = localTile * Mathf.Abs(transform.lossyScale.y);
    }

    void LateUpdate()
    {
        float camY = cam.position.y;
        float y;

        if (repeatVertically)
        {
            float baseY = camY * followCamera;
            float jump = Mathf.Round((camY - baseY) / tileHeight) * tileHeight;
            y = baseY + jump;
        }
        else
        {
            y = camY;
        }

        transform.position = new Vector3(transform.position.x, y, transform.position.z);
    }
}