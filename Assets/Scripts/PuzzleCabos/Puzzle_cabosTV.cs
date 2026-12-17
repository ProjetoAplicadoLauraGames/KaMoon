using UnityEngine;
using UnityEngine.UI;

public class PuzzleCabosTV : MonoBehaviour, IInteragivel, IPuzzleObjetivo
{
    [Header("Painel UI")]
    public GameObject painelPuzzle;
    public Button botaoSair;

    [Header("Botoes")]
    public Button[] cabos;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip audioAcerto;
    public AudioClip audioErro;

    [Header("Regras")]
    [Tooltip("Indice do cabo certo (0=1º cabo, 1=2º cabo, etc.)")]
    [HideInInspector] public int indiceCaboCorreto; // Ex: segundo cabo (Azul)

    private bool moduloResolvido = false;
    // Em rede o índice vem do servidor; sem isto o Start voltava a sortear o seu.
    private bool indiceDefinidoPelaRede;
    private PlayerInteraction[] interacoesJogadores;

    // ---- Objetivo da partida (conta para a vitoria) ----
    public string IdObjetivo => "Cabos";
    public bool Resolvido => moduloResolvido;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        ObjetivosPartida.Registar(this);
    }

    void OnDestroy() => ObjetivosPartida.Desregistar(this);

    /// <summary>Modulo desarmado: avisa quem decide a vitoria.</summary>
    private void ConcluirModulo()
    {
        moduloResolvido = true;
        audioSource.PlayOneShot(audioAcerto);
        ObjetivosPartida.MarcarResolvido(IdObjetivo);
    }

    public void AplicarResolvido()
    {
        if (moduloResolvido) return;
        ConcluirModulo();
        if (cabos != null)
        {
            foreach (Button cabo in cabos)
                if (cabo != null) cabo.interactable = false;
        }
        FecharPuzzle();
    }

    /// <summary>Em rede quem manda é o índice do servidor (ver NetMatch).</summary>
    public void DefinirIndiceCaboCorreto(int indice)
    {
        if (cabos == null || indice < 0 || indice >= cabos.Length) return;
        indiceCaboCorreto = indice;
        indiceDefinidoPelaRede = true;
    }

    void Start()
    {
        if (!indiceDefinidoPelaRede) indiceCaboCorreto = Random.Range(0, cabos.Length);
        interacoesJogadores = FindObjectsByType<PlayerInteraction>(FindObjectsSortMode.None);

        if (painelPuzzle != null)
            painelPuzzle.SetActive(false);

        for (int i = 0; i < cabos.Length; i++)
        {
            int index = i;
            if (cabos[index] != null)
                cabos[index].onClick.AddListener(() => CortarCabo(index));
        }

        if (botaoSair != null)
            botaoSair.onClick.AddListener(FecharPuzzle);
    }

    void Update()
    {
        if (NetMatch.EmPartida) AplicarEstadoRede();
    }

    public void Interagir()
    {
        if (moduloResolvido || painelPuzzle == null || painelPuzzle.activeSelf) return;
        AbrirPuzzle();
    }

    private void AplicarEstadoRede()
    {
        if (moduloResolvido || !NetMatch.CaboResolvido) return;
        AplicarResolvido();
    }

    public void AbrirPuzzle()
    {
        DefinirEmPuzzle(true);
        PauseMenu.NotificarModal(true);
        painelPuzzle.SetActive(true);
    }

    public void FecharPuzzle()
    {
        if (painelPuzzle == null || !painelPuzzle.activeSelf) return;
        DefinirEmPuzzle(false);
        PauseMenu.NotificarModal(false);
        painelPuzzle.SetActive(false);
    }

    private void DefinirEmPuzzle(bool estado)
    {
        if (interacoesJogadores == null) return;
        foreach (PlayerInteraction pi in interacoesJogadores)
        {
            if (pi != null) pi.emPuzzle = estado;
        }
    }

    public void CortarCabo(int index)
    {
        // Em rede o servidor decide se o cabo esta certo; o tempo e ajustado aqui.
        if (NetMatch.EmPartida)
        {
            if (index == indiceCaboCorreto) GameTimer.RegistarAcerto();
            else GameTimer.RegistarErro();
            if (cabos[index] != null) cabos[index].interactable = false;
            NetMatch.PedirCabo(index);
            return;
        }

        cabos[index].interactable = false;

        if (index == indiceCaboCorreto)
        {
            GameTimer.RegistarAcerto();
            Debug.Log("<color=green>[PUZZLE]</color> Modulo Desativado!");
            ConcluirModulo();
            Invoke(nameof(FecharPuzzle), 1.0f);
        }
        else
        {
            GameTimer.RegistarErro();
            Debug.Log("<color=red>[PUZZLE]</color> Cabo Errado!");
            FecharPuzzle();
        }
    }
}