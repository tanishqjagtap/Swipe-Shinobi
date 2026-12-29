using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallSpawner : MonoBehaviour
{
    [Header("Art")]
    [SerializeField] Sprite wallSprite;
    [SerializeField] int sortingOrder = -10;

    [Header("Position (tweak these while playing)")]
    [SerializeField] float leftX = -3f;
    [SerializeField] float rightX = 3f;
    [SerializeField] bool flipLeft = false;
    [SerializeField] bool flipRight = true;

    [Header("Seams")]
    [Tooltip("Extra space between pieces. Use a small negative number to remove gaps.")]
    [SerializeField] float pieceGap = 0f;

    readonly List<Transform> leftWalls = new List<Transform>();
    readonly List<Transform> rightWalls = new List<Transform>();

    Camera cam;
    float spacing;   // distance from the start of one piece to the start of the next
    bool ready;

    IEnumerator Start()
    {
        // wait one frame so the Pixel Perfect Camera sets its final size
        yield return null;

        cam = Camera.main;
        spacing = wallSprite.bounds.size.y + pieceGap;

        int count = Mathf.CeilToInt(cam.orthographicSize * 2f / spacing) + 2;
        float startY = cam.transform.position.y - cam.orthographicSize - spacing;

        for (int i = 0; i < count; i++)
        {
            float y = startY + i * spacing;
            leftWalls.Add(CreatePiece(leftX, y, flipLeft));
            rightWalls.Add(CreatePiece(rightX, y, flipRight));
        }

        ready = true;
    }

    Transform CreatePiece(float x, float y, bool flip)
    {
        var go = new GameObject("Wall");
        go.transform.SetParent(transform);
        go.transform.position = new Vector3(x, y, 0);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = wallSprite;
        sr.flipX = flip;
        sr.sortingOrder = sortingOrder;
        return go.transform;
    }

    // Unity calls this whenever you change a value in the Inspector
    void OnValidate()
    {
        if (!ready) return;
        Apply(leftWalls, leftX, flipLeft);
        Apply(rightWalls, rightX, flipRight);
    }

    void Apply(List<Transform> column, float x, bool flip)
    {
        foreach (var piece in column)
        {
            var p = piece.position;
            piece.position = new Vector3(x, p.y, 0);
            piece.GetComponent<SpriteRenderer>().flipX = flip;
        }
    }

    void Update()
    {
        if (!ready) return;
        Recycle(leftWalls);
        Recycle(rightWalls);
    }

    void Recycle(List<Transform> column)
    {
        float screenBottom = cam.transform.position.y - cam.orthographicSize;
        Transform lowest = column[0];

        if (lowest.position.y + spacing * 0.5f < screenBottom)
        {
            Transform highest = column[column.Count - 1];
            lowest.position = new Vector3(lowest.position.x, highest.position.y + spacing, 0);
            column.RemoveAt(0);
            column.Add(lowest);
        }
    }
}