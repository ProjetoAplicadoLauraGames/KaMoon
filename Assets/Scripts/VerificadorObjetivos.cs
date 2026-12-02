using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Sem rede nao ha servidor a decidir a vitoria: este verificador compara os
/// puzzles locais e mostra o ecra de vitoria quando todos estao feitos.
/// Em partida de rede fica calado (o servidor manda o estado).
/// </summary>
public class VerificadorObjetivos : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Instalar()
    {
        if (FindAnyObjectByType<VerificadorObjetivos>() != null) return;
        new GameObject("VerificadorObjetivos").AddComponent<VerificadorObjetivos>();
    }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnCenaCarregada;
    }

    private void OnDestroy() => SceneManager.sceneLoaded -= OnCenaCarregada;

    private void OnCenaCarregada(Scene cena, LoadSceneMode modo)
    {
        // Cada partida comeca do zero, tal como o relogio.
        if (cena.name == LobbyPlayer.CenaPartida) ObjetivosPartida.LimparFeitos();
    }

    private void Update()
    {
        if (WinScreen.Visivel) return;
        if (NetMatch.EmPartida) return; // Em rede quem decide a vitoria e o servidor.
        if (SceneManager.GetActiveScene().name != LobbyPlayer.CenaPartida) return;

        if (ObjetivosPartida.TodosResolvidos) WinScreen.Mostrar();
    }
}
