using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>Build pela linha de comando: cria a cena vazia (o jogo se monta por código) e gera o app macOS.</summary>
public static class BuildScript
{
    const string ScenePath = "Assets/Main.unity";

    public static void BuildMac()
    {
        if (!System.IO.File.Exists(ScenePath))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Builds/AGrandeSinuca.app", BuildTarget.StandaloneOSX, BuildOptions.None);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
