

using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace POPBlocks.Scripts.Editor
{
    public class DeleteUnnecessaryResources : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        string[] paths = new string[]
        {
            Application.dataPath + "/POPBlocks/Prefabs/snapshots"
        };

        public int callbackOrder => default;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (!report.summary.options.HasFlag(BuildOptions.Development))
                for (int i = 0; i < paths.Length; i++)
                    AssetDatabase.MoveAsset(paths[i], paths[i] + "~");
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            if (!report.summary.options.HasFlag(BuildOptions.Development))
                for (int i = 0; i < paths.Length; i++)
                    AssetDatabase.MoveAsset(paths[i] + "~", paths[i]);
            AssetDatabase.Refresh();
        }
    }
}