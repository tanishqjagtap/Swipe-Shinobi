using System.Collections.Generic;
using UnityEngine;

public class FallingHazardSpawner : MonoBehaviour
{
    // One row in the Inspector list: a prefab, how common it is, and how many to prepare
    [System.Serializable]
    public class HazardType
    {
        public GameObject prefab;
        [Min(0f)] public float weight = 1f;       // bigger = appears more often
        [Range(1, 20)] public int poolSize = 4;   // how many of this type can exist at once
    }

    [SerializeField] List<HazardType> hazards = new List<HazardType>();

    [Header("Lanes (match the Player's Left X and Right X)")]
    [SerializeField] float leftX = -2f;
    [SerializeField] float rightX = 2f;

    [Header("Timing")]
    [SerializeField] float minInterval = 1.5f;   // seconds between hazards
    [SerializeField] float maxInterval = 3.5f;
    [SerializeField] float spawnMargin = 2f;     // how far above the screen they appear

    // One pool (queue of switched-off objects) per hazard type
    Queue<GameObject>[] pools;
    float[] weights;
    float totalWeight;

    // Remembers which pool each active hazard belongs to
    class ActiveHazard
    {
        public GameObject go;
        public int type;
    }
    readonly List<ActiveHazard> active = new List<ActiveHazard>();

    Camera cam;
    float timer;

    void Awake()
    {
        cam = Camera.main;

        minInterval = Mathf.Max(0.3f, minInterval);
        maxInterval = Mathf.Max(minInterval, maxInterval);

        pools = new Queue<GameObject>[hazards.Count];
        weights = new float[hazards.Count];

        for (int i = 0; i < hazards.Count; i++)
        {
            pools[i] = new Queue<GameObject>();
            var h = hazards[i];

            if (h.prefab == null)
            {
                Debug.LogError("FallingHazardSpawner: element " + i + " has no prefab, skipping it.", this);
                continue;
            }

            // A prefab containing this spawner would copy itself forever
            if (h.prefab.GetComponentInChildren<FallingHazardSpawner>(true) != null)
            {
                Debug.LogError("FallingHazardSpawner: element " + i + " contains the spawner. Use the hazard prefab.", this);
                continue;
            }

            weights[i] = h.weight;
            totalWeight += h.weight;

            // Make this type's objects once, switched off
            for (int n = 0; n < h.poolSize; n++)
            {
                var obj = Instantiate(h.prefab, transform);
                obj.SetActive(false);
                pools[i].Enqueue(obj);
            }
        }

        if (totalWeight <= 0f)
        {
            Debug.LogError("FallingHazardSpawner: add at least one prefab with a weight above 0.", this);
            enabled = false;
            return;
        }

        timer = minInterval;
    }

    void Update()
    {
        float top = cam.transform.position.y + cam.orthographicSize;
        float bottom = cam.transform.position.y - cam.orthographicSize;

        // Time to spawn?
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            int type = PickType();

            if (pools[type].Count > 0)
            {
                var obj = pools[type].Dequeue();
                float x = Random.value < 0.5f ? leftX : rightX;
                obj.transform.position = new Vector3(x, top + spawnMargin, 0f);
                obj.SetActive(true);
                active.Add(new ActiveHazard { go = obj, type = type });

                timer = Random.Range(minInterval, maxInterval);
            }
            else
            {
                timer = 0.2f;   // this type has none free, try again very soon
            }
        }

        // Return hazards that fell off the bottom of the screen back to their pool
        for (int i = active.Count - 1; i >= 0; i--)
        {
            var a = active[i];
            if (a.go.transform.position.y < bottom - spawnMargin)
            {
                a.go.SetActive(false);
                pools[a.type].Enqueue(a.go);
                active.RemoveAt(i);
            }
        }
    }

    // Chooses a type, so a weight of 2 appears twice as often as a weight of 1
    int PickType()
    {
        float roll = Random.value * totalWeight;

        for (int i = 0; i < weights.Length; i++)
        {
            if (weights[i] <= 0f) continue;
            if (roll < weights[i]) return i;
            roll -= weights[i];
        }

        // Floating-point safety: fall back to the last valid type
        for (int i = weights.Length - 1; i >= 0; i--)
            if (weights[i] > 0f) return i;

        return 0;
    }
}