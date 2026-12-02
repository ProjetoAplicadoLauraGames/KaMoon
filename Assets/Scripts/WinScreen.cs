using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Ecrã de vitória da partida, desenhado em runtime (WinScreenLayout) para ficar
/// igual aos restantes menus sem builders nem edição de cenas.
///
/// Aparece quando todos os puzzles da partida estão feitos (ObjetivosPartida):
/// "Jogar de novo" volta ao lobby e "Menu inicial" à página inicial do StartMenu.
/// </summary>
public class WinScreen : MonoBehaviour
{
    private const string CenaMenu = "StartMenu";

    public static bool Visivel { get; private set; }

    private static WinScreen instancia;

    private GameObject painel;
    private Button botaoRepetir;
    private Button botaoSair;
    private bool apresentado;
    private bool aSair;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void LimparEstado()
    {
        Visivel = false;
        instancia = null;
    }

    /// <summary>Cria (uma vez) e mostra o ecrã. Pode ser chamado no anfitrião e no cliente.</summary>
    public static void Mostrar()
    {
        if (Visivel) return;
        if (instancia == null) instancia = Criar();
        if (instancia != null) instancia.Apresentar();
    }

    private static WinScreen Criar()
    {
        // Só faz sentido dentro da partida: no menu não há vitória nenhuma.
        if (SceneManager.GetActiveScene().name != LobbyPlayer.CenaPartida) return null;

        // Fica na cena da partida: volta ao menu com ela, sem sobras por cima do StartMenu.
        return new GameObject("WinScreen").AddComponent<WinScreen>();
    }

    private void Awake()
    {
        instancia = this;

        var raiz = new GameObject("WinCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        raiz.transform.SetParent(transform, false);

        // Mesma camada UI das outras telas de menu.
        raiz.layer = LayerMask.NameToLayer("UI");

        var canvas = raiz.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        // Acima de todos os canvas da partida (HUD, pausa e puzzles).
        canvas.sortingOrder = 100;

        // Mesmo canvas de referência das outras telas de menu.
        var scaler = raiz.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0f;

        painel = WinScreenLayout.Construir(raiz.transform, FonteDoJogo(), out botaoRepetir, out botaoSair);
        painel.SetActive(false);

        if (botaoRepetir != null) botaoRepetir.onClick.AddListener(JogarDeNovo);
        if (botaoSair != null) botaoSair.onClick.AddListener(SairParaMenu);
    }

    private void OnDestroy()
    {
        if (botaoRepetir != null) botaoRepetir.onClick.RemoveListener(JogarDeNovo);
        if (botaoSair != null) botaoSair.onClick.RemoveListener(SairParaMenu);

        if (instancia == this) instancia = null;
        Visivel = false;
    }

    private void Apresentar()
    {
        if (apresentado || painel == null) return;
        apresentado = true;
        Visivel = true;

        // Sem EventSystem ativo nenhum botão recebe cliques.
        PauseMenu.GarantirEventSystem();

        painel.SetActive(true);
        painel.transform.SetAsLastSibling();

        // A partida acabou: congela a cena e devolve o cursor ao jogador.
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (botaoRepetir != null && EventSystem.current != null)
            botaoRepetir.Select();
    }

    /// <summary>Nova partida: entra directamente no lobby, sem passar pelo menu principal.</summary>
    public void JogarDeNovo()
    {
        ModeMenu.AbrirLobbyAoIniciar = true;
        VoltarAoMenu();
    }

    /// <summary>Volta à página inicial do menu (Jogar / Opções / Sair).</summary>
    public void SairParaMenu()
    {
        ModeMenu.AbrirLobbyAoIniciar = false;
        VoltarAoMenu();
    }

    private void VoltarAoMenu()
    {
        // Dois cliques seguidos lançavam duas saídas para o menu.
        if (aSair) return;
        aSair = true;
        if (botaoRepetir != null) botaoRepetir.interactable = false;
        if (botaoSair != null) botaoSair.interactable = false;

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Para a rede e o NetworkManager antigo antes de carregar o menu.
        RetornoAoMenu.Iniciar(CenaMenu);
    }

    /// <summary>A fonte do menu (Rajdhani) vem dos textos que já existem na partida.</summary>
    private static TMP_FontAsset FonteDoJogo()
    {
        TMP_FontAsset outra = null;
        foreach (TMP_Text texto in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (texto.font == null) continue;
            if (texto.font.name.Contains("Rajdhani")) return texto.font;
            if (outra == null) outra = texto.font;
        }

        return outra != null ? outra : TMP_Settings.defaultFontAsset;
    }
}
