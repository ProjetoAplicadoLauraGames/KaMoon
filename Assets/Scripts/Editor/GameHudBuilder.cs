#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Constrói o HUD da partida na SampleScene, sem guardar a cena
/// automaticamente. O desenho vive em GameHudLayout: o mesmo código corre
/// em runtime, por isso a cena e o jogo nunca ficam com layouts diferentes.
/// </summary>
public static class GameHudBuilder
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Tools/KaMoon/Build HUD")]
    public static void Build()
    {
        var cena = SceneManager.GetActiveScene();
        if (Application.isPlaying || cena.path != ScenePath)
        {
            Debug.LogError("Abre Assets/Scenes/SampleScene.unity e sai do Play Mode antes de construir o HUD.");
            return;
        }

        GameHud hud = null;
        foreach (GameObject raiz in cena.GetRootGameObjects())
        {
            hud = raiz.GetComponentInChildren<GameHud>(true);
            if (hud != null) break;
        }

        if (hud == null)
        {
            Debug.LogError("SampleScene precisa do GameHudCanvas com o componente GameHud.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Build KaMoon HUD");
        Undo.RecordObject(hud, "Layout do HUD");

        // Reaproveita os HudP1/HudP2 existentes; só adiciona o que falta.
        GameHudLayout.Construir(hud);

        Undo.CollapseUndoOperations(grupo);
        EditorSceneManager.MarkSceneDirty(cena);
        Debug.Log("HUD atualizado em SampleScene. Guarda a cena para manter as alterações.");
    }

    /// <summary>Para linha de comandos: abre a cena, constrói o HUD e guarda.</summary>
    public static void BuildAndSave()
    {
        if (Application.isPlaying)
        {
            Debug.LogError("O HUD nao pode ser construido em Play Mode.");
            return;
        }

        var cena = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Build();
        EditorSceneManager.SaveScene(cena);
        Debug.Log("HUD guardado em " + ScenePath + ".");
    }
}
#endif
