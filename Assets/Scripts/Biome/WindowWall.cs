using UnityEngine;

// The window the burger jumps through at the biome switch.
// Only the low sill has a Hazard collider, so you must jump.
public class WindowWall : MonoBehaviour
{
    [SerializeField] GameObject glass;          // hidden when it breaks
    [SerializeField] ParticleSystem shatter;    // optional
    public System.Action Passed;
    bool passed;

    public void Launch(float z)
    {
        transform.position = new Vector3(0f, 0f, z);
        passed = false;
        if (glass) glass.SetActive(true);
        gameObject.SetActive(true);
    }

    void Update()
    {
        float speed = GameManager.Instance.Speed;
        transform.Translate(0f, 0f, -speed * Time.deltaTime, Space.World);

        // burger goes through: break the glass, switch biome
        if (!passed && transform.position.z <= 0.5f)
        {
            passed = true;
            if (glass) glass.SetActive(false);
            if (shatter) shatter.Play();
            Sfx.Play("glass");
            Haptics.Pulse();
            Passed?.Invoke();
        }

        if (transform.position.z < -15f) gameObject.SetActive(false);
    }
}