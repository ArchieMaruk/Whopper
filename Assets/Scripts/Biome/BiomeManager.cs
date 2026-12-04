using UnityEngine;

// At switchDistance: stop spawning, send the window, and when the burger
// goes through it, swap the corridor materials and the hazard models.
public class BiomeManager : MonoBehaviour
{
    [System.Serializable]
    public class Swap
    {
        public Renderer renderer;
        public Material dining;
    }

    [SerializeField] float switchDistance = 1000f;
    [SerializeField] float clearTime = 2.5f;     // empty lane before the window
    [SerializeField] float windowZ = 40f;        // same as the spawner's Spawn Z
    [SerializeField] HazardSpawner spawner;
    [SerializeField] WindowWall window;
    [SerializeField] Swap[] swaps;
        [Header("Dining room fog")]
    [SerializeField] Color diningFog = new Color(0.55f, 0.35f, 0.3f);   // warm red-brown
    [SerializeField] Camera cam;   // Main Camera, so the background matches the fog

    int stage;          // 0 waiting, 1 clearing, 2 window sent, 3 done
    float timer;

    void Awake()
    {
        Biome.Reset();
        window.gameObject.SetActive(false);
        window.Passed += Enter;
    }

    void OnDestroy() => window.Passed -= Enter;

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        if (stage == 0 && gm.Distance >= switchDistance)
        {
            spawner.Hold = true;   // let the lane empty
            timer = clearTime;
            stage = 1;
        }
        else if (stage == 1)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                window.Launch(windowZ);
                stage = 2;
            }
        }
    }

    void Enter()
    {
        foreach (var s in swaps)
            if (s.renderer && s.dining) s.renderer.material = s.dining;

        RenderSettings.fogColor = diningFog;
        if (cam) cam.backgroundColor = diningFog;
        
        Biome.Set(1);
        spawner.Hold = false;
        stage = 3;
        Telemetry.Log("biome_reached", ("biome", "dining"),
            ("distance_m", (int)GameManager.Instance.Distance));
    }
}