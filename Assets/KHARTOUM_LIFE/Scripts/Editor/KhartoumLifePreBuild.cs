using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace KhartoumLife.Editor
{
    /// <summary>
    /// Ensures the Milestone 1 scene and URP presets exist before any Android/Player build
    /// (both locally and in GitHub Actions CI).
    /// </summary>
    public class KhartoumLifePreBuild : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            const string scenePath = "Assets/KHARTOUM_LIFE/Scenes/Milestone1_Playground.unity";
            if (!File.Exists(scenePath) || EditorBuildSettings.scenes.Length == 0)
            {
                KhartoumLifeMilestone1Setup.BuildMilestone1();
            }
        }
    }
}
