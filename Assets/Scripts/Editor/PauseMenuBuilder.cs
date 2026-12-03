#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Constrói o menu de pausa na SampleScene, sem guardar a cena automaticamente.</summary>
public static class PauseMenuBuilder
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Tools/KaMoon/Build Pause Menu")]
    public static void Build()
    {
        var cena = SceneManager.GetActiveScene();
        if (Application.isPlaying || cena.path != ScenePath)
        {
            Debug.LogError("Abre Assets/Scenes/SampleScene.unity e sai do Play Mode antes de construir o menu de pausa.");
            return;
        }

        Canvas canvas = null;
        foreach (var raiz in cena.GetRootGameObjects())
        {
            canvas = raiz.GetComponentInChildren<Canvas>(true);
            if (canvas != null) break;
        }

        if (canvas == null)
        {
            Debug.LogError("SampleScene precisa de um Canvas para o menu de pausa.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Build KaMoon Pause Menu");

        // Acima do GameHudCanvas (102), que tem GraphicRaycaster e bloqueava os cliques da pausa.
        if (canvas.sortingOrder < 200)
        {
            Undo.RecordObject(canvas, "Raise canvas above HUD");
            canvas.sortingOrder = 200;
        }

        var pause = canvas.GetComponent<PauseMenu>();
        if (pause == null) pause = Undo.AddComponent<PauseMenu>(canvas.gameObject);
        Undo.RecordObject(pause, "Layout do menu de pausa");

        // O desenho vive no PauseMenuLayout: o mesmo código corre em runtime,
        // por isso a cena e o jogo nunca ficam com layouts diferentes.
        PauseMenuLayout.Construir(pause, canvas.transform);

        Undo.CollapseUndoOperations(grupo);
        EditorSceneManager.MarkSceneDirty(cena);
        Debug.Log("Menu de pausa atualizado em SampleScene. Guarda a cena para manter as alterações.");
    }
}
#endif
