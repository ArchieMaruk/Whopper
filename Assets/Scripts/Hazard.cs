using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] float despawnZ = -10f;
    [SerializeField] float popTime = 0.25f;   // grow-in time when spawned
    HazardPool pool;
    Vector3 baseScale;
    float popT;

    void Awake() => baseScale = transform.localScale;

    // active pickups, so the magnet doesn't have to search the scene
    public static readonly System.Collections.Generic.List<Hazard> ActivePickups = new();
    bool isPickup;

    void OnEnable()
    {
        isPickup = CompareTag("Pickup");
        if (isPickup) ActivePickups.Add(this);
        popT = 0f;
        transform.localScale = baseScale * 0.01f;
    }

    public Hazard Init(HazardPool p) { pool = p; return this; }

    void Update()
    {
        float speed = GameManager.Instance.Speed;
        transform.Translate(0f, 0f, -speed * Time.deltaTime, Space.World);
        if (transform.position.z < despawnZ) Despawn();

        // pop in: grow from nothing with a small overshoot
        if (popT < popTime)
        {
            popT += Time.deltaTime;
            float k = EaseOutBack(Mathf.Clamp01(popT / popTime));
            transform.localScale = baseScale * Mathf.Max(0.01f, k);
        }
    }

    void OnDisable()
    {
        if (isPickup) ActivePickups.Remove(this);
    }

    static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float a = x - 1f;
        return 1f + c3 * a * a * a + c1 * a * a;
    }

    public void Despawn() => pool.Release(this);
}