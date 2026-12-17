using System;
using System.Collections.Generic;
using Mirror;
using Mirror.Discovery;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Lobby de multiplayer em rede sobre Mirror.</summary>
public class ModeMenu : MonoBehaviour
{
    [Header("Paineis")]
    public GameObject modePanel;
    public GameObject lobbyPanel;

    [Header("Lobby")]
    public Button createButton;
    public Button startButton;
    public Button readyButton;
    public TMP_InputField nameField;
    public TMP_InputField ipField;
    public TMP_Text lobbyStatus;
    public TMP_Text playersLabel;
    public TMP_Text netStatus;
    public GameObject roomChoice;
    [Tooltip("Opcional: grupo onde a lista de salas é construída (criado pelo builder).")]
    public RectTransform roomsContainer;
    public Button roomOneButton;
    public Button roomTwoButton;
    public TMP_Text roomOneLabel;
    public TMP_Text roomTwoLabel;
    public Color roomNormalColor = new Color(0.87f, 0.94f, 0.91f);
    public Color roomSelectedColor = new Color(0.9f, 0.6f, 0.25f);

    [Header("Navegacao")]
    public MainMenu mainMenu;
    public Button modeFirstButton;

    private bool tentouLigar;
    private bool erroLigacao;
    private float proximaAtualizacao;
    private RectTransform listaSalas;
    private TMP_Text estadoSalas;
    private string assinaturaSalas;
    private GameObject ultimoFocoLobby;
    private bool tinhaFocoLobby;

    private static bool Ligado => NetworkClient.active || NetworkServer.active;

    public static bool AbrirLobbyAoIniciar;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void LimparFlagRegresso() => AbrirLobbyAoIniciar = false;

    private void OnEnable()
    {
        MenuLocalization.LanguageChanged += AtualizarLobby;
        ReporLobby();

        if (AbrirLobbyAoIniciar)
        {
            AbrirLobbyAoIniciar = false;
            if (mainMenu != null) mainMenu.gameObject.SetActive(false);
            AbrirLobby();
        }
    }

    private void OnDisable()
    {
        MenuLocalization.LanguageChanged -= AtualizarLobby;
    }

    private void Update()
    {
        if (lobbyPanel == null || !lobbyPanel.activeSelf)
            return;
        if (Time.unscaledTime < proximaAtualizacao)
            return;

        proximaAtualizacao = Time.unscaledTime + 0.2f;
        if (tentouLigar && !Ligado)
            erroLigacao = true;

        AtualizarLobby();
        AtualizarSalas();
    }

    public void AbrirLobby()
    {
        if (mainMenu != null) mainMenu.gameObject.SetActive(false);
        modePanel.SetActive(false);
        // Limpar antes de mostrar: os campos antigos não podem aparecer um frame.
        LimparLegado();
        lobbyPanel.SetActive(true);
        ReporLobby();
        PrepararLista();
        DisporLobby();
        assinaturaSalas = null;
        LobbyDiscovery.Procurar();
        AtualizarSalas();
        Focar(createButton);
    }

    public void CriarSala()
    {
        if (Ligado || !TemNetworkManager()) return;

        GuardarNome();
        // O IP não é pedido ao anfitrião: quem cria a sala não escreve o próprio endereço.
        // A partida le GameSession em Awake: tem de estar posto antes de a cena carregar.
        GameSession.room = LobbySession.Sala;
        NetworkManager.singleton.StartHost();
        LobbyDiscovery.Anunciar();
        tentouLigar = true;
        erroLigacao = false;
        MatchGuard.Aviso = null;
        AtualizarLobby();
    }

    /// <summary>Entra numa sala anunciada na rede (sem escrever IP).</summary>
    public void EntrarEm(string endereco)
    {
        if (Ligado || !TemNetworkManager()) return;
        if (string.IsNullOrEmpty(endereco)) return;

        GuardarNome();
        // A partida le GameSession em Awake: tem de estar posto antes de a cena carregar.
        GameSession.room = LobbySession.Sala;
        NetworkManager.singleton.StartClient(new Uri(endereco));
        LobbyDiscovery.Parar();
        tentouLigar = true;
        erroLigacao = false;
        MatchGuard.Aviso = null;
        assinaturaSalas = null;
        AtualizarLobby();
    }

    public void AlternarPronto()
    {
        if (!LobbyRules.SalaValida(LobbySession.Sala)) return;   // escolhe a sala primeiro

        LobbySession.Pronto = !LobbySession.Pronto;
        EnviarEscolhas();
        AtualizarLobby();
    }

    public void EscolherSala1() => EscolherSala(1);

    public void EscolherSala2() => EscolherSala(2);

    public void Iniciar()
    {
        // O servidor valida de novo (incluindo se o pedido vem do anfitrião);
        // um cliente a chamar isto não arranca nada.
        LobbyDiscovery.Parar();
        LobbyPlayer.Local?.CmdIniciar();
    }

    public void VoltarLobby()
    {
        ReporLobby();
        lobbyPanel.SetActive(false);
        modePanel.SetActive(true);
        Focar(modeFirstButton);
    }

    public void Voltar()
    {
        ReporLobby();
        lobbyPanel.SetActive(false);
        modePanel.SetActive(false);
        if (mainMenu != null) mainMenu.gameObject.SetActive(true);
        // Foco inicial visivel ao regressar com comando (o OnEnable do menu limpa a selecao).
        if (mainMenu != null && mainMenu.firstSelectedButton != null && EventSystem.current != null)
            mainMenu.firstSelectedButton.Select();
    }

    private void EscolherSala(int sala)
    {
        LobbySession.Sala = sala;
        GameSession.room = sala;
        EnviarEscolhas();
        AtualizarLobby();
        Focar(readyButton);
    }

    private void ReporLobby()
    {
        if (NetworkManager.singleton != null)
        {
            if (NetworkServer.active) NetworkManager.singleton.StopHost();
            else if (NetworkClient.active) NetworkManager.singleton.StopClient();
        }

        LobbyDiscovery.Parar();
        assinaturaSalas = null;
        tentouLigar = false;
        erroLigacao = false;
        LobbySession.Sala = 0;
        LobbySession.Pronto = false;

        if (nameField != null && string.IsNullOrWhiteSpace(nameField.text))
            nameField.SetTextWithoutNotify(Environment.MachineName);
        if (ipField != null && string.IsNullOrWhiteSpace(ipField.text))
            ipField.SetTextWithoutNotify("127.0.0.1");

        AtualizarLobby();

        GameSession.room = 0; // sem sala escolhida até nova escolha online
    }

    private bool TemNetworkManager()
    {
        if (NetworkManager.singleton != null) return true;

        Debug.LogError("[Lobby] NetworkManager em falta. Corre Tools > KaMoon > Build Networking.");
        erroLigacao = true;
        AtualizarLobby();
        return false;
    }

    private void GuardarNome()
    {
        string nome = nameField != null ? nameField.text.Trim() : "";
        LobbySession.Nome = nome.Length > 0 ? nome : Environment.MachineName;
    }

    private static string NomeAtual() => string.IsNullOrEmpty(LobbySession.Nome)
        ? Environment.MachineName
        : LobbySession.Nome;

    /// <summary>Empurra sala/prontidão para o servidor; avisa quando ainda não há jogador local.</summary>
    private void EnviarEscolhas()
    {
        LobbyPlayer local = LobbyPlayer.Local;
        if (local == null)
        {
            Debug.LogWarning("[Lobby] Ainda sem LobbyPlayer local; as escolhas serão reenviadas ao entrar.");
            return;
        }

        Debug.Log($"[Lobby] a enviar escolhas: sala {LobbySession.Sala}, pronto {LobbySession.Pronto}.");
        local.EnviarEscolhas(NomeAtual(), LobbySession.Sala, LobbySession.Pronto);
    }

    private void AtualizarLobby()
    {
        if (lobbyPanel == null) return;

        bool ligado = Ligado;
        bool confirmado = NetworkClient.isConnected;
        bool anfitriao = NetworkServer.active && NetworkServer.activeHost;
        List<LobbyPlayer> jogadores = Jogadores();

        if (createButton != null) createButton.gameObject.SetActive(!ligado);
        if (nameField != null) nameField.gameObject.SetActive(false);
        if (ipField != null) ipField.gameObject.SetActive(false);
        if (roomChoice != null) roomChoice.SetActive(confirmado);
        if (readyButton != null)
            readyButton.gameObject.SetActive(confirmado && LobbyRules.SalaValida(LobbySession.Sala));
        if (lobbyStatus != null) lobbyStatus.gameObject.SetActive(anfitriao);

        if (startButton != null)
        {
            startButton.gameObject.SetActive(confirmado);
            startButton.interactable = anfitriao && PodeArrancar(jogadores);
        }

        if (lobbyStatus != null)
            lobbyStatus.text = MenuLocalization.GetText(MenuTextKey.LobbyHost);

        if (playersLabel != null)
            playersLabel.text = confirmado ? DescreverSalas(jogadores) : "";

        if (netStatus != null)
            netStatus.text = TextoEstado(ligado, confirmado, anfitriao, jogadores);

        if (readyButton != null)
        {
            TMP_Text rotulo = readyButton.GetComponentInChildren<TMP_Text>();
            if (rotulo != null)
                rotulo.text = MenuLocalization.GetText(
                    LobbySession.Pronto ? MenuTextKey.LobbyNotReady : MenuTextKey.LobbyReady);
        }

        PintarSala(roomOneLabel, LobbySession.Sala == 1);
        PintarSala(roomTwoLabel, LobbySession.Sala == 2);

        DisporLobby();
        ReporFocoLobby();
    }

    /// <summary>
    /// Se o controlo focado foi desativado (ex.: o CriarSala ao ligar), o
    /// EventSystem fica sem selecao e o comando deixa de navegar. Nesse caso
    /// o foco passa para o proximo controlo visivel do lobby. Uma selecao
    /// limpa de proposito (rato) nao e tocada.
    /// </summary>
    private void ReporFocoLobby()
    {
        if (lobbyPanel == null || !lobbyPanel.activeInHierarchy || EventSystem.current == null) return;

        GameObject atual = EventSystem.current.currentSelectedGameObject;
        if (atual != null && atual.activeInHierarchy)
        {
            ultimoFocoLobby = atual;
            tinhaFocoLobby = true;
            return;
        }

        if (!tinhaFocoLobby) return;
        if (ultimoFocoLobby != null && ultimoFocoLobby.activeInHierarchy) return;

        if (startButton != null && startButton.gameObject.activeInHierarchy && startButton.interactable)
            Focar(startButton);
        else if (readyButton != null && readyButton.gameObject.activeInHierarchy)
            Focar(readyButton);
        else if (roomChoice != null && roomChoice.activeInHierarchy)
            Focar(roomOneButton);
        else
            Focar(createButton);
    }

    private string TextoEstado(bool ligado, bool confirmado, bool anfitriao, List<LobbyPlayer> jogadores)
    {
        if (!ligado)
        {
            if (!string.IsNullOrEmpty(MatchGuard.Aviso)) return MatchGuard.Aviso;
            if (erroLigacao) return MenuLocalization.GetText(MenuTextKey.LobbyFailed);
            // A ajuda já está no aviso do painel: aqui só interessa o estado da ligação.
            return tentouLigar ? MenuLocalization.GetText(MenuTextKey.LobbyConnecting) : string.Empty;
        }

        if (!confirmado)
            return MenuLocalization.GetText(MenuTextKey.LobbyConnecting);

        // O anfitrião anuncia-se na rede; não há IP para escrever.
        if (anfitriao)
            return MenuLocalization.GetText(MenuTextKey.LobbyHostAdvertised);

        if (!PodeArrancar(jogadores))
            return MesmaSala(jogadores)
                ? MenuLocalization.GetText(MenuTextKey.LobbyRoomConflict)
                : MenuLocalization.GetText(MenuTextKey.LobbyWaiting);

        return string.Empty;
    }

    private static List<LobbyPlayer> Jogadores() => LobbyPlayer.Todos();

    private static bool PodeArrancar(List<LobbyPlayer> jogadores)
    {
        if (jogadores.Count != LobbyRules.MaxPlayers) return false;

        bool prontos = true;
        foreach (LobbyPlayer jogador in jogadores)
            prontos &= jogador.ready;

        return LobbyRules.PodeComecar(jogadores.Count, prontos, jogadores[0].room, jogadores[1].room);
    }

    private static bool MesmaSala(List<LobbyPlayer> jogadores)
        => jogadores.Count == LobbyRules.MaxPlayers && jogadores[0].room == jogadores[1].room;

    private static string DescreverSalas(List<LobbyPlayer> jogadores)
        => LinhaSala(jogadores, 1, MenuTextKey.LobbyRoomOne) + "\n" + LinhaSala(jogadores, 2, MenuTextKey.LobbyRoomTwo);

    private static string LinhaSala(List<LobbyPlayer> jogadores, int sala, MenuTextKey chave)
    {
        string titulo = MenuLocalization.GetText(chave);
        foreach (LobbyPlayer jogador in jogadores)
        {
            if (jogador.room != sala) continue;
            // A Rajdhani-Menu não tem o glifo ✓: usar um marcador ASCII presente na fonte.
            return titulo + " — " + jogador.displayName + (jogador.ready ? "  *" : "");
        }
        return titulo + " — " + MenuLocalization.GetText(MenuTextKey.LobbyFree);
    }

    private void PintarSala(TMP_Text rotulo, bool escolhida)
    {
        if (rotulo != null) rotulo.color = escolhida ? roomSelectedColor : roomNormalColor;
    }

    /// <summary>Esconde o que sobrou das versões antigas do painel (nome, IP e botão Entrar).</summary>
    private void LimparLegado()
    {
        if (nameField != null) nameField.gameObject.SetActive(false);
        if (ipField != null) ipField.gameObject.SetActive(false);
        OcultarPorNome("NameLabel");
        OcultarPorNome("IpLabel");
        OcultarPorNome("Join");
    }

    private void OcultarPorNome(string nome)
    {
        if (lobbyPanel == null) return;

        foreach (Transform filho in lobbyPanel.GetComponentsInChildren<Transform>(true))
            if (filho.name == nome) filho.gameObject.SetActive(false);
    }

    /// <summary>Cria (uma vez) o cartão com o título, o estado e as salas descobertas.</summary>
    private void PrepararLista()
    {
        if (listaSalas != null || lobbyPanel == null) return;

        if (roomsContainer == null)
        {
            var grupo = new GameObject("RoomsList", typeof(RectTransform));
            roomsContainer = grupo.GetComponent<RectTransform>();
            roomsContainer.SetParent(lobbyPanel.transform, false);
        }

        listaSalas = roomsContainer;
        listaSalas.anchorMin = listaSalas.anchorMax = listaSalas.pivot = new Vector2(0.5f, 0.5f);
        listaSalas.anchoredPosition = new Vector2(0f, LobbyLayout.RoomsY);
        listaSalas.sizeDelta = new Vector2(LobbyLayout.RoomsWidth, LobbyLayout.RoomsHeight);

        if (listaSalas.Find("RoomsCard") == null)
        {
            var cartao = new GameObject("RoomsCard", typeof(RectTransform), typeof(Image));
            var rt = cartao.GetComponent<RectTransform>();
            rt.SetParent(listaSalas, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var imagem = cartao.GetComponent<Image>();
            imagem.color = LobbyLayout.CardColor;
            imagem.raycastTarget = false;
            cartao.transform.SetAsFirstSibling();
        }

        TMP_Text titulo = CriarTextoLista("RoomsTitle", new Vector2(0f, LobbyLayout.RoomsTitleY),
            LobbyLayout.RoomsTitleHeight, 20, FontStyles.Bold);
        Chave(titulo, MenuTextKey.LobbyRoomsTitle);

        estadoSalas = CriarTextoLista("RoomsStatus", new Vector2(0f, LobbyLayout.RoomsStatusY),
            LobbyLayout.RoomsStatusHeight, 18, FontStyles.Normal);
        Chave(estadoSalas, MenuTextKey.LobbyNoRooms);
    }

    private static void Chave(TMP_Text texto, MenuTextKey chave)
    {
        MenuLocalizedText localizado = texto.GetComponent<MenuLocalizedText>();
        if (localizado == null) localizado = texto.gameObject.AddComponent<MenuLocalizedText>();
        localizado.SetKey(chave);
    }

    private TMP_Text CriarTextoLista(string nome, Vector2 posicao, float altura, int tamanho, FontStyles estilo)
    {
        Transform existente = listaSalas.Find(nome);
        TMP_Text texto = existente != null ? existente.GetComponent<TMP_Text>() : null;
        if (texto == null)
        {
            var go = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(listaSalas, false);
            texto = go.GetComponent<TMP_Text>();
        }

        var rt = texto.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posicao;
        rt.sizeDelta = new Vector2(LobbyLayout.RoomsWidth, altura);

        TMP_Text modelo = playersLabel != null ? playersLabel : lobbyStatus;
        if (modelo != null) texto.font = modelo.font;
        texto.fontSize = tamanho;
        texto.fontStyle = estilo;
        texto.color = roomNormalColor;
        texto.alignment = TextAlignmentOptions.Center;
        texto.raycastTarget = false;
        return texto;
    }

    /// <summary>Reconstrói a lista quando o conjunto de salas encontradas muda.</summary>
    private void AtualizarSalas()
    {
        if (lobbyPanel == null || !lobbyPanel.activeSelf) return;

        PrepararLista();
        if (listaSalas == null) return;

        bool ligado = Ligado;
        // Com ligação a lista de LAN deixa de fazer sentido: o espaço é dos jogadores.
        listaSalas.gameObject.SetActive(!ligado);
        if (ligado) return;

        List<LobbyServerResponse> encontradas = LobbyDiscovery.Lista();
        string assinatura = Assinatura(encontradas);
        if (assinatura == assinaturaSalas) return;
        assinaturaSalas = assinatura;

        for (int i = listaSalas.childCount - 1; i >= 0; i--)
        {
            Transform filho = listaSalas.GetChild(i);
            if (filho.name == "RoomsTitle" || filho.name == "RoomsStatus" || filho.name == "RoomsCard") continue;
            Destroy(filho.gameObject);
        }

        if (estadoSalas != null)
        {
            MenuTextKey chave = encontradas.Count == 0 ? MenuTextKey.LobbyNoRooms : MenuTextKey.LobbySearching;
            Chave(estadoSalas, chave);
        }

        for (int i = 0; i < encontradas.Count && i < 2; i++)
            CriarBotaoSala(encontradas[i].uri, encontradas[i].anfitrao, i);
    }

    private static string Assinatura(List<LobbyServerResponse> salas)
    {
        var texto = new System.Text.StringBuilder();
        foreach (LobbyServerResponse sala in salas)
            texto.Append(sala.serverId).Append('|');
        return texto.ToString();
    }

    private void CriarBotaoSala(Uri uri, string anfitrao, int indice)
    {
        var go = new GameObject("Room" + indice, typeof(RectTransform), typeof(Image), typeof(Button));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(listaSalas, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f,
            LobbyLayout.RoomsFirstRowY - indice * LobbyLayout.RoomsRowSpacing);
        rt.sizeDelta = new Vector2(LobbyLayout.RoomsRowWidth, LobbyLayout.RoomsRowHeight);

        var imagem = go.GetComponent<Image>();
        var botao = go.GetComponent<Button>();
        botao.targetGraphic = imagem;
        botao.colors = new ColorBlock
        {
            normalColor = new Color(0.08f, 0.17f, 0.18f, 1f),
            highlightedColor = new Color(0.3f, 0.48f, 0.39f, 1f),
            pressedColor = new Color(0.9f, 0.6f, 0.25f, 1f),
            selectedColor = new Color(0.65f, 0.4f, 0.16f, 1f),
            disabledColor = new Color(0.15f, 0.18f, 0.18f, 0.65f),
            colorMultiplier = 1f,
            fadeDuration = 0.12f
        };

        var rotulo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        var rotuloRt = rotulo.GetComponent<RectTransform>();
        rotuloRt.SetParent(go.transform, false);
        rotuloRt.anchorMin = Vector2.zero;
        rotuloRt.anchorMax = Vector2.one;
        rotuloRt.offsetMin = rotuloRt.offsetMax = Vector2.zero;

        var texto = rotulo.GetComponent<TextMeshProUGUI>();
        TMP_Text modelo = playersLabel != null ? playersLabel : lobbyStatus;
        if (modelo != null) texto.font = modelo.font;
        texto.fontSize = 20;
        texto.color = roomNormalColor;
        texto.alignment = TextAlignmentOptions.Center;
        texto.raycastTarget = false;
        string nome = string.IsNullOrWhiteSpace(anfitrao)
            ? MenuLocalization.GetText(MenuTextKey.LobbyHost)
            : anfitrao;
        texto.text = MenuLocalization.GetText(MenuTextKey.LobbyHost) + ": " + nome +
                     "  —  " + MenuLocalization.GetText(MenuTextKey.LobbyJoinRoom);

        string endereco = uri.ToString();
        botao.onClick.AddListener(() => EntrarEm(endereco));
    }

    /// <summary>Dispõe o painel inteiro: é o runtime que manda, para a cena não divergir do código.</summary>
    private void DisporLobby()
    {
        if (lobbyPanel == null) return;

        Transform painel = lobbyPanel.transform;

        Colocar(painel, "Title", new Vector2(0f, LobbyLayout.TitleY),
            new Vector2(620f, LobbyLayout.TitleHeight));
        Colocar(painel, "HostBadge", new Vector2(LobbyLayout.HostBadgeX, LobbyLayout.HostBadgeY),
            new Vector2(180f, 36f));
        Colocar(painel, "Note", new Vector2(0f, LobbyLayout.NoteY),
            new Vector2(860f, LobbyLayout.NoteHeight));

        Colocar(painel, "Create", new Vector2(0f, LobbyLayout.ActionY),
            new Vector2(LobbyLayout.ActionWidth, LobbyLayout.ActionHeight));
        Colocar(painel, "Players", new Vector2(0f, LobbyLayout.PlayersY),
            new Vector2(820f, LobbyLayout.PlayersHeight));

        Transform escolha = painel.Find("RoomChoice");
        if (escolha != null)
        {
            Colocar(escolha, "RoomTitle", new Vector2(0f, LobbyLayout.RoomTitleY),
                new Vector2(760f, LobbyLayout.RoomTitleHeight));
            Colocar(escolha, "RoomOne", new Vector2(-LobbyLayout.RoomButtonsX, LobbyLayout.RoomButtonsY),
                new Vector2(270f, LobbyLayout.RoomButtonHeight));
            Colocar(escolha, "RoomTwo", new Vector2(LobbyLayout.RoomButtonsX, LobbyLayout.RoomButtonsY),
                new Vector2(270f, LobbyLayout.RoomButtonHeight));
        }

        Colocar(painel, "Ready", new Vector2(0f, LobbyLayout.ReadyY),
            new Vector2(270f, LobbyLayout.ReadyHeight));
        Colocar(painel, "Start", new Vector2(0f, LobbyLayout.StartY),
            new Vector2(270f, LobbyLayout.StartHeight));
        Colocar(painel, "NetStatus", new Vector2(0f, LobbyLayout.NetStatusY),
            new Vector2(860f, LobbyLayout.NetStatusHeight));
        Colocar(painel, "Back", new Vector2(0f, LobbyLayout.BackY),
            new Vector2(LobbyLayout.BackWidth, LobbyLayout.BackHeight));
    }

    private static void Colocar(Transform pai, string nome, Vector2 posicao, Vector2 tamanho)
    {
        Transform filho = pai.Find(nome);
        if (filho == null) return;

        var rt = filho.GetComponent<RectTransform>();
        if (rt == null) return;

        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posicao;
        rt.sizeDelta = tamanho;
    }

    private void Focar(Button botao)
    {
        if (botao != null && botao.gameObject.activeInHierarchy && EventSystem.current != null)
            botao.Select();
    }
}

/// <summary>
/// Coordenadas do painel de lobby (ancoragem central), partilhadas pelo builder da cena
/// (ModeMenuBuilder) e pelo fallback em runtime, para o layout nao voltar a divergir.
/// </summary>
public static class LobbyLayout
{
    // O canvas de referencia e 1280x720, logo o painel so tem 360 unidades para
    // cada lado do centro: tudo o que passe dai fica cortado no ecra.
    public const float TitleY = 300f;
    public const float TitleHeight = 50f;
    public const float HostBadgeX = 350f;
    public const float HostBadgeY = 303f;

    public const float NoteY = 246f;
    public const float NoteHeight = 46f;

    // Botao principal de quem cria a sala (so aparece desligado).
    public const float ActionY = 172f;
    public const float ActionWidth = 600f;
    public const float ActionHeight = 66f;

    // Cartao da lista de salas em LAN.
    public const float RoomsY = 20f;
    public const float RoomsWidth = 620f;
    public const float RoomsHeight = 180f;
    public const float RoomsTitleY = 64f;
    public const float RoomsTitleHeight = 24f;
    public const float RoomsStatusY = 34f;
    public const float RoomsStatusHeight = 24f;
    public const float RoomsFirstRowY = -8f;
    public const float RoomsRowSpacing = 44f;
    public const float RoomsRowWidth = 560f;
    public const float RoomsRowHeight = 38f;

    // Estado ligado: jogadores, escolha de sala e acoes.
    public const float PlayersY = 172f;
    public const float PlayersHeight = 60f;
    public const float RoomTitleY = 100f;
    public const float RoomTitleHeight = 24f;
    public const float RoomButtonsX = 170f;
    public const float RoomButtonsY = 54f;
    public const float RoomButtonHeight = 56f;
    public const float ReadyY = -6f;
    public const float ReadyHeight = 56f;
    public const float StartY = -76f;
    public const float StartHeight = 56f;

    // Rodape.
    public const float NetStatusY = -224f;
    public const float NetStatusHeight = 40f;
    public const float BackY = -290f;
    public const float BackWidth = 270f;
    public const float BackHeight = 56f;

    public static readonly Color CardColor = new Color(0.05f, 0.12f, 0.13f, 0.6f);
}
