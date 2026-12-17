#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Constrói o ecrã de vitória na SampleScene. O menu não guarda a cena
/// (dá para rever e desfazer); <see cref="BuildAndSave"/> existe para correr
/// em batch e gravar logo.
/// </summary>
public static class WinScreenBuilder
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Tools/KaMoon/Build Win Screen")]
    public static void Build() => ConstruirCena(false);

    /// <summary>Batch: -executeMethod WinScreenBuilder.BuildAndSave</summary>
    public static void BuildAndSave() => ConstruirCena(true);

    private static void ConstruirCena(bool guardar)
    {
        var cena = SceneManager.GetActiveScene();
        if (guardar && cena.path != ScenePath)
        {
            cena = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        if (Application.isPlaying || cena.path != ScenePath)
        {
            Debug.LogError("Abre Assets/Scenes/SampleScene.unity e sai do Play Mode antes de construir o ecrã de vitória.");
            return;
        }

        WinScreen ecra = null;
        Canvas canvas = null;
        foreach (var raiz in cena.GetRootGameObjects())
        {
            ecra = raiz.GetComponentInChildren<WinScreen>(true);
            if (ecra == null) continue;
            canvas = ecra.GetComponentInParent<Canvas>();
            break;
        }

        if (ecra == null || canvas == null)
        {
            Debug.LogError("SampleScene precisa do WinCanvas com o componente WinScreen.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Build KaMoon Win Screen");

        // Referência 1280x720 com Expand: o cartão de 640px cabe em 16:9 e em
        // 16:10 sem cortar o texto.
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            Undo.RecordObject(scaler, "Scale win canvas");
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.matchWidthOrHeight = 0.5f;
        }

        Undo.RecordObject(ecra, "Layout do ecrã de vitória");

        // O desenho vive no WinScreenLayout: o mesmo código corre em runtime,
        // por isso a cena e o jogo nunca ficam com layouts diferentes.
        WinScreenLayout.Construir(ecra, canvas.transform);

        if (ecra.painel == null || ecra.botaoRepetir == null || ecra.botaoSair == null ||
            ecra.cartao == null || ecra.textoTempoRestante == null || ecra.textoObjetivos == null)
        {
            Debug.LogError("O ecrã de vitória ficou com referências em falta depois de construir.");
        }

        Undo.CollapseUndoOperations(grupo);
        EditorSceneManager.MarkSceneDirty(cena);

        if (guardar)
        {
            EditorSceneManager.SaveScene(cena);
            Debug.Log("Ecrã de vitória construído e guardado em SampleScene.");
        }
        else
        {
            Debug.Log("Ecrã de vitória atualizado em SampleScene. Guarda a cena para manter as alterações.");
        }
    }
}
#endif
