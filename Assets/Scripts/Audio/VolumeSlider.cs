using UnityEngine;
using UnityEngine.UI;

// Put on a UI Slider (0 to 1). Changes and saves the music or effects volume.
public class VolumeSlider : MonoBehaviour
{
    public enum Kind { Music, Effects }
    [SerializeField] Kind kind;
    [SerializeField] Slider slider;

    void OnEnable()
    {
        if (slider == null) slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.SetValueWithoutNotify(kind == Kind.Music ? Sfx.MusicVolume : Sfx.FxVolume);
        slider.onValueChanged.AddListener(Set);
    }

    void OnDisable() => slider.onValueChanged.RemoveListener(Set);

    void Set(float v)
    {
        if (kind == Kind.Music) Sfx.MusicVolume = v;
        else
        {
            Sfx.FxVolume = v;
            Sfx.Play("coin");   // preview so you can hear the new level
        }
    }
}
