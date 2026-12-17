using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Ecrã de vitória da partida. O desenho vive no WinScreenLayout (o builder do
/// Editor grava-o na SampleScene); este script decide quando aparece, anima a
/// entrada, mostra as estatísticas da partida e o que fazem os botões.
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

    [Header("Cartão e estatísticas")]
    public RectTransform cartao;
    public CanvasGroup grupoCartao;
    public TMP_Text textoTempoRestante;
    public TMP_Text textoObjetivos;

    // Entrada animada com tempo não escalado: a partida está congelada (timeScale 0).
    private const float DuracaoVeu = 0.35f;
    private const float AtrasoCartao = 0.12f;
    private const float DuracaoCartao = 0.45f;
    private const float DeslocamentoCartao = 26f;
    private const float EscalaInicialCartao = 0.94f;

    private CanvasGroup grupoPainel;
    private bool aAnimarEntrada;
    private float tempoEntrada;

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

        // Reconstrói o painel sempre: a cena pode ter sido guardada com o desenho antigo.
        // Tem de vir antes dos listeners, porque os botões são recriados.
        WinScreenLayout.Construir(this, transform);
        grupoPainel = painel != null ? painel.GetComponent<CanvasGroup>() : null;

        if (painel != null) painel.SetActive(false);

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

        AtualizarEstatisticas();

        // A entrada corre em tempo não escalado (ver Update): com o timeScale
        // a 0, um delta normal nunca avançava.
        aAnimarEntrada = true;
        tempoEntrada = 0f;
        AplicarEntrada(0f);

        if (botaoRepetir != null && EventSystem.current != null)
            botaoRepetir.Select();
    }

    private void Update()
    {
        if (!aAnimarEntrada) return;

        tempoEntrada += Time.unscaledDeltaTime;
        AplicarEntrada(tempoEntrada);

        if (tempoEntrada >= AtrasoCartao + DuracaoCartao)
            aAnimarEntrada = false;
    }

    /// <summary>Posição do véu e do cartão num instante da entrada (0 = invisível, fim = desenho final).</summary>
    private void AplicarEntrada(float tempo)
    {
        float tVeu = Mathf.Clamp01(tempo / DuracaoVeu);
        float veuSuave = tVeu * tVeu * (3f - 2f * tVeu);
        if (grupoPainel != null) grupoPainel.alpha = veuSuave;

        float tCartao = Mathf.Clamp01((tempo - AtrasoCartao) / DuracaoCartao);
        float entrada = 1f - Mathf.Pow(1f - tCartao, 3f);
        if (cartao != null)
        {
            cartao.localScale = Vector3.one * Mathf.Lerp(EscalaInicialCartao, 1f, entrada);
            cartao.anchoredPosition = new Vector2(0f, Mathf.Lerp(-DeslocamentoCartao, 0f, entrada));
        }
        if (grupoCartao != null) grupoCartao.alpha = entrada;
    }

    private void AtualizarEstatisticas()
    {
        if (textoTempoRestante != null)
            textoTempoRestante.text = GameTimer.Formatar(GameTimer.TempoRestante);

        if (textoObjetivos != null)
        {
            int total = ObjetivosPartida.Total;
            int feitos = ContarObjetivosConcluidos();
            if (total > 0) feitos = Mathf.Min(feitos, total);
            textoObjetivos.text = feitos + "/" + total;
        }
    }

    private static int ContarObjetivosConcluidos()
    {
        string lista = ObjetivosPartida.ListaFeitos();
        if (string.IsNullOrEmpty(lista)) return 0;
        return lista.Split('|').Length;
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
