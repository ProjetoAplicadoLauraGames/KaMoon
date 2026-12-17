#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Constrói o ecrã de derrota na SampleScene, sem guardar a cena automaticamente.</summary>
public static class GameOverBuilder
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Tools/KaMoon/Build Game Over")]
    public static void Build()
    {
        var cena = SceneManager.GetActiveScene();
        if (Application.isPlaying || cena.path != ScenePath)
        {
            Debug.LogError("Abre Assets/Scenes/SampleScene.unity e sai do Play Mode antes de construir o ecrã de derrota.");
            return;
        }

        GameOverManager manager = null;
        PauseMenu pausa = null;
        foreach (var raiz in cena.GetRootGameObjects())
        {
            if (manager == null) manager = raiz.GetComponentInChildren<GameOverManager>(true);
            if (pausa == null) pausa = raiz.GetComponentInChildren<PauseMenu>(true);
            if (manager != null && pausa != null) break;
        }

        if (manager == null)
        {
            Debug.LogError("SampleScene precisa de um GameOverManager para construir o ecrã de derrota.");
            return;
        }

        // O painel vive no mesmo canvas da pausa (sortingOrder 200).
        Transform canvas = manager.GameOverUI != null ? manager.GameOverUI.transform.parent : null;
        if (canvas == null && pausa != null) canvas = pausa.transform;
        if (canvas == null)
        {
            Debug.LogError("SampleScene precisa de um Canvas com o menu de pausa para o ecrã de derrota.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Build KaMoon Game Over");
        Undo.RecordObject(manager, "Layout do ecrã de derrota");

        // O desenho vive no GameOverLayout: o mesmo código corre em runtime,
        // por isso a cena e o jogo nunca ficam com layouts diferentes.
        GameOverLayout.Construir(manager, canvas);

        Undo.CollapseUndoOperations(grupo);
        EditorSceneManager.MarkSceneDirty(cena);
        Debug.Log("Ecrã de derrota atualizado em SampleScene. Guarda a cena para manter as alterações.");
    }
}
#endif
