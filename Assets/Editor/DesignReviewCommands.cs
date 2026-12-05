using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

using RedCliffMystery.Investigation;

public static class DesignReviewCommands
{
    [MenuItem("Tools/Design Review/Finish Review")]
    public static void FinishReview() { SessionState.EraseString("RedCliffMystery.TestSaveDirectory"); SaveStatus(); }
    [MenuItem("Tools/Design Review/Prepare")]
    public static void Prepare() { Run("prepare"); SaveStatus(); }
    [MenuItem("Tools/Design Review/Inspect Assets")]
    public static void InspectAssets() { Run("assets"); SaveStatus(); }
    [MenuItem("Tools/Design Review/Run Checks")]
    public static void Check() { Run("test"); }
    [MenuItem("Tools/Design Review/Status")]
    public static void SaveStatus() {
        Directory.CreateDirectory("Logs/DesignReview");
        File.WriteAllText("Logs/DesignReview/status.txt", Application.dataPath + "\nproduct=" + PlayerSettings.productName + "\nplaying=" + EditorApplication.isPlaying + "\nscene=" + SceneManager.GetActiveScene().path + "\nsave=" + InvestigationSaveStore.SavePath);
    }
    
    public static object Run(string action = "status")
    {
        if (action == "prepare")
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Leave Play before setup.");
            PlayerSettings.productName = "RedCliffsDeduction2";
            SessionState.SetString("RedCliffMystery.TestSaveDirectory", Path.GetFullPath("Temp/DesignReviewSaves"));
            AssetDatabase.SaveAssets();
        }
        if (action == "test") { OrderChapterChecks.RunPlay(); return new { started = true }; }
        if (action == "assets")
        {
            Directory.CreateDirectory("Logs/DesignReview");
            var lines = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(r => r.gameObject.scene.IsValid()).Select(r => {
                    var filter = r.GetComponent<MeshFilter>();
                    var mesh = r is SkinnedMeshRenderer sk ? sk.sharedMesh : filter != null ? filter.sharedMesh : null;
                    return r.name + " | " + AssetDatabase.GetAssetPath(mesh) + " | " +
                        string.Join(";", r.sharedMaterials.Select(m => m == null ? "MISSING" : AssetDatabase.GetAssetPath(m)));
                }).ToArray();
            File.WriteAllLines("Logs/DesignReview/scene-assets.txt", lines);
            return new { renderers = lines.Length, missingMaterials = lines.Count(l => l.Contains("MISSING")) };
        }
        return new {
            project = Application.dataPath, product = PlayerSettings.productName, playing = EditorApplication.isPlaying,
            scene = SceneManager.GetActiveScene().path, compiling = EditorApplication.isCompiling,
            save = InvestigationSaveStore.SavePath
        };
    }
}
