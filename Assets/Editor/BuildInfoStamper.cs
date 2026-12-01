using System;
using System.Diagnostics;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

// Sets BuildInfo.buildDate and gitHash before every build, so the About screen is never stale.
public class BuildInfoStamper : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:BuildInfo"))
        {
            var info = AssetDatabase.LoadAssetAtPath<BuildInfo>(AssetDatabase.GUIDToAssetPath(guid));
            if (info == null) continue;
            info.buildDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
            info.gitHash = GitShortHash();
            EditorUtility.SetDirty(info);
        }
        AssetDatabase.SaveAssets();
    }

    static string GitShortHash()
    {
        try
        {
            var p = Process.Start(new ProcessStartInfo("git", "rev-parse --short HEAD")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            });
            string hash = p.StandardOutput.ReadToEnd().Trim();
            p.WaitForExit();
            return hash;
        }
        catch { return ""; }
    }
}
