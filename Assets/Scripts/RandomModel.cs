using UnityEngine;

public class RandomModel : MonoBehaviour
{
    [SerializeField] GameObject[] models;         // kitchen
    [SerializeField] GameObject[] diningModels;   // dining room (optional)

    void OnEnable()
    {
        foreach (var m in models) m.SetActive(false);
        foreach (var m in diningModels) m.SetActive(false);

        var set = Biome.Current == 1 && diningModels.Length > 0 ? diningModels : models;
        set[Random.Range(0, set.Length)].SetActive(true);
    }
}