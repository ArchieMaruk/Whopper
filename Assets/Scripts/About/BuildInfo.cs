using UnityEngine;

// Build date and git hash, filled in automatically before every build
// by Assets/Editor/BuildInfoStamper.cs (Week 12 Lab A).
[CreateAssetMenu(menuName = "Game/Build Info")]
public class BuildInfo : ScriptableObject
{
    public string buildDate = "2026-12-01";
    public string gitHash = "";
}
