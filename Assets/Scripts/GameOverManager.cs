using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Fim da partida por derrota. Detona a bomba, espera 3 s e só então mostra o
/// ecrã de derrota (desenhado por GameOverLayout), congela o tempo e liberta
/// o cursor. "Jogar de novo" volta ao lobby e "Menu inicial" à página inicial
/// do StartMenu — os dois saem por RetornoAoMenu, que para o NetworkManager
/// antes de carregar o menu (recarregar a cena deixava a rede pendurada).
/// </summary>
public class GameOverManager : MonoBehaviour
{
    private const string CenaMenu = "StartMenu";
    private const float DuracaoCartao = 0.28f;
    private const float CartaoBaixo = -28f;
    private const float EscalaInicialCartao = 0.96f;

    public ExplosaoBomba Bomba;
    public GameObject GameOverUI;

    [Header("Painel (construido por GameOverLayout)")]
    public RectTransform cartao;
    public Button botaoRepetir;
    public Button botaoSair;
    public TMP_Text textoTempo;
    public TMP_Text textoObjetivos;

    private bool terminado;
    private bool apresentado;
    private bool aSair;
    private bool aAnimarCartao;
    private float tempoAnimacao;

    private void Awake()
    {
        // Reconstrói o painel sempre: a cena pode ter sido guardada com o botão
        // antigo (RestartGame), que em rede não limpava o NetworkManager.
        Transform canvas = GameOverUI != null ? GameOverUI.transform.parent : null;
        if (canvas == null)
        {
            PauseMenu pausa = FindAnyObjectByType<PauseMenu>();
            if (pausa != null) canvas = pausa.transform;
        }

        if (canvas != null) GameOverLayout.Construir(this, canvas);
        if (GameOverUI != null) GameOverUI.SetActive(false);

        if (botaoRepetir != null) botaoRepetir.onClick.AddListener(JogarDeNovo);
        if (botaoSair != null) botaoSair.onClick.AddListener(SairParaMenu);
    }

    private void OnDestroy()
    {
        if (botaoRepetir != null) botaoRepetir.onClick.RemoveListener(JogarDeNovo);
        if (botaoSair != null) botaoSair.onClick.RemoveListener(SairParaMenu);
    }

    public void GameOver()
    {
        // Varios sistemas podem pedir o fim da partida (timer, keypad, cabos, rede):
        // so o primeiro dispara a explosao e a UI.
        if (terminado) return;
        terminado = true;

        if (Bomba != null) Bomba.Detonar();
        StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(3f);
        Apresentar();
        // 3. (Opcional) Congela o tempo do jogo para parar animações, física e inimigos
        Time.timeScale = 0f;

        // 4. Libera o cursor do mouse para o jogador poder clicar nos botões do menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Apresentar()
    {
        if (apresentado || GameOverUI == null) return;
        apresentado = true;

        // Sem EventSystem ativo nenhum botão recebe cliques.
        PauseMenu.GarantirEventSystem();

        AtualizarEstatisticas();
        GameOverUI.SetActive(true);
        // Por cima da pausa e do HUD no mesmo canvas.
        GameOverUI.transform.SetAsLastSibling();

        IniciarAnimacaoCartao();

        if (botaoRepetir != null && EventSystem.current != null)
            botaoRepetir.Select();
    }

    private void Update()
    {
        // O jogo está congelado (timeScale 0): a entrada corre em tempo real.
        if (!aAnimarCartao) return;

        tempoAnimacao += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(tempoAnimacao / DuracaoCartao);
        float suave = t * t * (3f - 2f * t);

        if (cartao != null)
        {
            cartao.anchoredPosition = new Vector2(0f, Mathf.Lerp(CartaoBaixo, 0f, suave));
            float escala = Mathf.Lerp(EscalaInicialCartao, 1f, suave);
            cartao.localScale = new Vector3(escala, escala, 1f);
        }

        if (t >= 1f) aAnimarCartao = false;
    }

    private void IniciarAnimacaoCartao()
    {
        tempoAnimacao = 0f;
        aAnimarCartao = cartao != null;
        if (cartao == null) return;

        cartao.anchoredPosition = new Vector2(0f, CartaoBaixo);
        cartao.localScale = new Vector3(EscalaInicialCartao, EscalaInicialCartao, 1f);
    }

    private void AtualizarEstatisticas()
    {
        if (textoTempo != null)
            textoTempo.text = GameTimer.Formatar(GameTimer.TempoRestante);

        if (textoObjetivos != null)
            textoObjetivos.text = ContarFeitos() + "/" + ObjetivosPartida.Total;
    }

    private static int ContarFeitos()
    {
        string lista = ObjetivosPartida.ListaFeitos();
        if (string.IsNullOrEmpty(lista)) return 0;

        int total = 0;
        foreach (string id in lista.Split('|'))
            if (!string.IsNullOrEmpty(id)) total++;
        return total;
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
