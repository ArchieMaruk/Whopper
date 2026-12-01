using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BackButton : MonoBehaviour
{
    // LeaveToOS: hand the app back to Android, like Home (no quit call, per the Week 12 checklist)
    public enum Action { LeaveToOS, LoadScene }

    [SerializeField] Action action;
    [SerializeField] string sceneName = "Menu";
    [SerializeField] GameObject closeFirst;   // optional: a panel to close first

    void Update()
    {
        // Android's back button counts as the Escape key in the Input System
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (closeFirst != null && closeFirst.activeSelf) { closeFirst.SetActive(false); return; }

        if (action == Action.LeaveToOS) MoveToBackground();
        else SceneManager.LoadScene(sceneName);
    }

    static void MoveToBackground()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
        activity.Call<bool>("moveTaskToBack", true);
#endif
    }
}