using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Desenha o ecrã de derrota por código, no mesmo estilo do menu de pausa e do
/// ecrã de vitória: véu escuro, cartão central e destaque âmbar. A diferença é
/// o tom quente de falha (avermelhado), em vez do azul-petróleo da vitória.
/// O builder do Editor usa o mesmo código, por isso o ecrã fica igual mesmo
/// quando a cena guardada tem a versão antiga do painel.
/// </summary>
public static class GameOverLayout
{
    // Véu e cartão em tom de falha: escuros e quentes, nunca o azul da vitória.
    private static readonly Color Veu = new Color(0.05f, 0.018f, 0.014f, 0.96f);
    private static readonly Color CorCartao = new Color(0.09f, 0.04f, 0.033f, 0.95f);
    private static readonly Color CorTitulo = new Color(0.95f, 0.5f, 0.36f);
    private static readonly Color CorTexto = new Color(0.87f, 0.94f, 0.91f);
    private static readonly Color CorApagada = new Color(0.68f, 0.61f, 0.56f);
    private static readonly Color CorTrilho = new Color(0.18f, 0.11f, 0.09f, 1f);
    private static readonly Color CorDestaque = new Color(0.9f, 0.6f, 0.25f, 1f);

    /// <summary>Reconstrói o painel e volta a ligar as referências do componente.</summary>
    public static void Construir(GameOverManager dono, Transform canvas)
    {
        if (dono == null || canvas == null) return;

        // A fonte vem dos textos que já existem na cena (Rajdhani, via painel de pausa).
        PauseMenu pausa = canvas.GetComponent<PauseMenu>();
        TMP_FontAsset fonte = FonteDe(pausa != null ? pausa.painelPausa : null)
            ?? FonteDe(dono.GameOverUI)
            ?? TMP_Settings.defaultFontAsset;

        dono.GameOverUI = GarantirPainel(dono.GameOverUI, canvas, "GameOverPanel");

        Transform painel = dono.GameOverUI.transform;
        Limpar(painel);
        dono.cartao = CriarCartao(painel, new Vector2(620f, 470f));

        Texto(dono.cartao, "Title", MenuTextKey.GameOverTitle, MenuLocalization.GetText(MenuTextKey.GameOverTitle),
            new Vector2(0f, 152f), new Vector2(560f, 58f), 40, FontStyles.Bold, CorTitulo,
            TextAlignmentOptions.Center, fonte);

        // Barra âmbar por baixo do título: o mesmo destaque do menu de pausa.
        var barra = new GameObject("AccentBar", typeof(RectTransform), typeof(Image));
        Colocar(barra.transform, dono.cartao, new Vector2(0f, 112f), new Vector2(120f, 4f));
        var imagemBarra = barra.GetComponent<Image>();
        imagemBarra.color = CorDestaque;
        imagemBarra.raycastTarget = false;

        Texto(dono.cartao, "Subtitle", MenuTextKey.GameOverSubtitle, MenuLocalization.GetText(MenuTextKey.GameOverSubtitle),
            new Vector2(0f, 76f), new Vector2(520f, 36f), 19, FontStyles.Normal, CorApagada,
            TextAlignmentOptions.Center, fonte);

        // Estatísticas da partida: tempo restante (00:00 quando o tempo acaba)
        // e objetivos concluídos (preenchidos pelo GameOverManager ao apresentar).
        Texto(dono.cartao, "TimeLabel", MenuTextKey.GameOverTimeLabel, MenuLocalization.GetText(MenuTextKey.GameOverTimeLabel),
            new Vector2(-150f, 28f), new Vector2(260f, 22f), 14, FontStyles.Bold, CorApagada,
            TextAlignmentOptions.Center, fonte);
        dono.textoTempo = Texto(dono.cartao, "TimeValue", null, "00:00",
            new Vector2(-150f, -8f), new Vector2(260f, 40f), 30, FontStyles.Bold, CorTexto,
            TextAlignmentOptions.Center, fonte);

        Texto(dono.cartao, "ObjectivesLabel", MenuTextKey.GameOverObjectivesLabel, MenuLocalization.GetText(MenuTextKey.GameOverObjectivesLabel),
            new Vector2(150f, 28f), new Vector2(260f, 22f), 14, FontStyles.Bold, CorApagada,
            TextAlignmentOptions.Center, fonte);
        dono.textoObjetivos = Texto(dono.cartao, "ObjectivesValue", null, "0/0",
            new Vector2(150f, -8f), new Vector2(260f, 40f), 30, FontStyles.Bold, CorTexto,
            TextAlignmentOptions.Center, fonte);

        var divisor = new GameObject("Divider", typeof(RectTransform), typeof(Image));
        Colocar(divisor.transform, dono.cartao, new Vector2(0f, -44f), new Vector2(480f, 2f));
        var imagemDivisor = divisor.GetComponent<Image>();
        imagemDivisor.color = CorTrilho;
        imagemDivisor.raycastTarget = false;

        dono.botaoRepetir = Botao(dono.cartao, "PlayAgainButton", MenuTextKey.GameOverPlayAgain, null,
            new Vector2(0f, -92f), new Vector2(320f, 58f), CoresNormais(), fonte);
        dono.botaoSair = Botao(dono.cartao, "QuitButton", MenuTextKey.GameOverQuit, null,
            new Vector2(0f, -168f), new Vector2(320f, 58f), CoresPerigo(), fonte);

        DefinirNavegacao(dono.botaoRepetir, dono.botaoSair);
        DefinirCamada(dono.GameOverUI, canvas.gameObject.layer);

        dono.GameOverUI.SetActive(false);
    }

    private static GameObject GarantirPainel(GameObject painel, Transform canvas, string nome)
    {
        if (painel == null)
        {
            painel = new GameObject(nome, typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            painel.transform.SetParent(canvas, false);
        }

        // O painel antigo trazia um MainMenu com o botão que recarregava a cena
        // (RestartGame) e limpava a seleção ao abrir: fora com ele.
        MainMenu antigo = painel.GetComponent<MainMenu>();
        if (antigo != null)
        {
            if (Application.isPlaying) Object.Destroy(antigo);
            else Object.DestroyImmediate(antigo);
        }

        var rt = painel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;

        var imagem = painel.GetComponent<Image>();
        if (imagem == null) imagem = painel.AddComponent<Image>();
        imagem.sprite = null;
        imagem.color = Veu;
        imagem.raycastTarget = true;

        if (painel.GetComponent<CanvasGroup>() == null) painel.AddComponent<CanvasGroup>();
        if (painel.GetComponent<MenuPanelTransition>() == null) painel.AddComponent<MenuPanelTransition>();
        return painel;
    }

    private static void Limpar(Transform pai)
    {
        for (int i = pai.childCount - 1; i >= 0; i--)
        {
            GameObject filho = pai.GetChild(i).gameObject;
            // Desativar primeiro: Destroy só corre no fim do frame e os antigos apareciam por baixo.
            filho.SetActive(false);
            if (Application.isPlaying) Object.Destroy(filho);
            else Object.DestroyImmediate(filho);
        }
    }

    private static TMP_FontAsset FonteDe(GameObject painel)
    {
        if (painel == null) return null;
        var texto = painel.GetComponentInChildren<TMP_Text>(true);
        return texto != null ? texto.font : null;
    }

    private static RectTransform CriarCartao(Transform pai, Vector2 tamanho)
    {
        var go = new GameObject("Card", typeof(RectTransform), typeof(Image));
        Colocar(go.transform, pai, Vector2.zero, tamanho);
        var imagem = go.GetComponent<Image>();
        imagem.color = CorCartao;
        imagem.raycastTarget = false;
        return go.GetComponent<RectTransform>();
    }

    private static TextMeshProUGUI Texto(Transform pai, string nome, MenuTextKey? chave, string conteudo,
        Vector2 posicao, Vector2 tamanho, int fonte, FontStyles estilo, Color cor,
        TextAlignmentOptions alinhamento, TMP_FontAsset fonteAsset)
    {
        var go = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
        Colocar(go.transform, pai, posicao, tamanho);

        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (fonteAsset != null) tmp.font = fonteAsset;
        tmp.text = conteudo;
        tmp.fontSize = fonte;
        tmp.fontStyle = estilo;
        tmp.color = cor;
        tmp.alignment = alinhamento;
        tmp.raycastTarget = false;

        if (chave.HasValue) go.AddComponent<MenuLocalizedText>().SetKey(chave.Value);
        return tmp;
    }

    private static Button Botao(Transform pai, string nome, MenuTextKey? chave, string conteudo,
        Vector2 posicao, Vector2 tamanho, ColorBlock cores, TMP_FontAsset fonte, int tamanhoFonte = 22)
    {
        var go = new GameObject(nome, typeof(RectTransform), typeof(Image), typeof(Button));
        Colocar(go.transform, pai, posicao, tamanho);

        var imagem = go.GetComponent<Image>();
        imagem.color = Color.white;

        var botao = go.GetComponent<Button>();
        botao.targetGraphic = imagem;
        botao.colors = cores;

        string texto = conteudo ?? (chave.HasValue ? MenuLocalization.GetText(chave.Value) : string.Empty);
        Texto(go.transform, "Content", chave, texto, Vector2.zero, tamanho, tamanhoFonte,
            FontStyles.Normal, CorTexto, TextAlignmentOptions.Center, fonte);

        return botao;
    }

    // Só dois botões: qualquer direção vai para o outro (wrap explícito).
    private static void DefinirNavegacao(Button repetir, Button sair)
    {
        if (repetir == null || sair == null) return;

        repetir.navigation = new Navigation
        {
            mode = Navigation.Mode.Explicit,
            wrapAround = true,
            selectOnUp = sair,
            selectOnDown = sair,
            selectOnLeft = sair,
            selectOnRight = sair
        };
        sair.navigation = new Navigation
        {
            mode = Navigation.Mode.Explicit,
            wrapAround = true,
            selectOnUp = repetir,
            selectOnDown = repetir,
            selectOnLeft = repetir,
            selectOnRight = repetir
        };
    }

    private static ColorBlock CoresNormais() => new ColorBlock
    {
        normalColor = new Color(0.08f, 0.17f, 0.18f, 1f),
        highlightedColor = new Color(0.3f, 0.48f, 0.39f, 1f),
        pressedColor = new Color(0.9f, 0.6f, 0.25f, 1f),
        selectedColor = new Color(0.65f, 0.4f, 0.16f, 1f),
        disabledColor = new Color(0.15f, 0.18f, 0.18f, 0.65f),
        colorMultiplier = 1f,
        fadeDuration = 0.12f
    };

    private static ColorBlock CoresPerigo() => new ColorBlock
    {
        normalColor = new Color(0.2f, 0.09f, 0.09f, 1f),
        highlightedColor = new Color(0.52f, 0.2f, 0.18f, 1f),
        pressedColor = new Color(0.9f, 0.6f, 0.25f, 1f),
        selectedColor = new Color(0.65f, 0.4f, 0.16f, 1f),
        disabledColor = new Color(0.15f, 0.18f, 0.18f, 0.65f),
        colorMultiplier = 1f,
        fadeDuration = 0.12f
    };

    private static void Colocar(Transform filho, Transform pai, Vector2 posicao, Vector2 tamanho)
    {
        filho.SetParent(pai, false);
        var rt = filho.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.localScale = Vector3.one;
        rt.anchoredPosition = posicao;
        rt.sizeDelta = tamanho;
    }

    private static void DefinirCamada(GameObject raiz, int camada)
    {
        foreach (Transform filho in raiz.GetComponentsInChildren<Transform>(true))
            filho.gameObject.layer = camada;
    }
}
