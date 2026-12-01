using UnityEngine;

// Visual squash for the burger model. Put it on the model under Player.
// The hitbox is handled by RunnerController; this only changes how it looks.
public class SlideSquash : MonoBehaviour
{
    public Vector3 slideSquash = new Vector3(1.35f, 0.5f, 1.35f);
    public Vector3 landSquash = new Vector3(1.2f, 0.8f, 1.2f);
    public float landSquashTime = 0.12f;
    public float squashSpeed = 18f;

    RunnerController runner;
    Vector3 baseScale, basePos;
    float feetDist;     // pivot to the bottom of the mesh
    bool wasGrounded = true;
    float landTimer;

    void Awake()
    {
        runner = GetComponentInParent<RunnerController>();
        baseScale = transform.localScale;
        basePos = transform.localPosition;

        float minY = float.MaxValue;
        foreach (var r in GetComponentsInChildren<Renderer>())
            minY = Mathf.Min(minY, r.bounds.min.y);
        feetDist = minY < float.MaxValue ? transform.position.y - minY : 0f;
    }

    void LateUpdate()
    {
        if (runner == null) return;

        if (runner.IsGrounded && !wasGrounded) landTimer = landSquashTime;
        wasGrounded = runner.IsGrounded;
        if (landTimer > 0f) landTimer -= Time.deltaTime;

        Vector3 k = Vector3.one;
        if (runner.IsSliding) k = slideSquash;
        else if (landTimer > 0f) k = landSquash;

        Vector3 target = Vector3.Scale(baseScale, k);
        transform.localScale = Vector3.Lerp(transform.localScale, target, squashSpeed * Time.deltaTime);

        // keep the feet on the floor while squashed
        float sy = transform.localScale.y / baseScale.y;
        transform.localPosition = basePos + Vector3.down * feetDist * (1f - sy);
    }
}
