using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Ecrã de vitória da partida. O Canvas e o painel estão desenhados na SampleScene;
/// este script só decide quando aparecem e o que fazem os botões.
///
/// Aparece quando todos os puzzles da partida estão feitos (ObjetivosPartida):
/// "Jogar de novo" volta ao lobby e "Menu inicial" à página inicial do StartMenu.
/// </summary>
public class WinScreen : MonoBehaviour
{
    private const string CenaMenu = "StartMenu";

    public static bool Visivel { get; private set; }

    private static WinScreen instancia;

    [Header("Painel")]
    public GameObject painel;

    [Header("Botões")]
    public Button botaoRepetir;
    public Button botaoSair;

    private bool apresentado;
    private bool aSair;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void LimparEstado()
    {
        Visivel = false;
        instancia = null;
    }

    /// <summary>Mostra o ecrã guardado na cena da partida. Pode ser chamado no anfitrião e no cliente.</summary>
    public static void Mostrar()
    {
        if (Visivel) return;
        if (instancia == null) instancia = FindAnyObjectByType<WinScreen>(FindObjectsInactive.Include);
        if (instancia != null) instancia.Apresentar();
    }

    private void Awake()
    {
        instancia = this;

        painel.SetActive(false);

        if (botaoRepetir != null) botaoRepetir.onClick.AddListener(JogarDeNovo);
        if (botaoSair != null) botaoSair.onClick.AddListener(SairParaMenu);
        //Mostrar();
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
}
