using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] LifecycleGuard guard;
    [SerializeField] GameObject settingsPanel;   // closed first by Back/Escape

    void OnEnable()  { LifecycleGuard.PausedChanged += Show; Show(LifecycleGuard.IsPaused); }
    void OnDisable() { LifecycleGuard.PausedChanged -= Show; }
    void Show(bool paused)
    {
        panel.SetActive(paused);
        if (!paused && settingsPanel) settingsPanel.SetActive(false);   // never left open in play
    }

    void Update()
    {
        var kb = Keyboard.current;
        // Escape on PC = Back button on Android
        if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;

        // Settings open: Back closes it and stays paused
        if (settingsPanel && settingsPanel.activeSelf)
        {
            settingsPanel.SetActive(false);
            return;
        }
        guard.SetPaused(!LifecycleGuard.IsPaused);
    }

    public void OnResumePressed() => guard.SetPaused(false);
}