using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Desenha o ecrã de vitória por código, com a mesma paleta do menu de pausa.
/// O builder do Editor usa este código, por isso a cena guardada e o jogo
/// ficam sempre com o mesmo desenho.
/// </summary>
public static class WinScreenLayout
{
    // Muda quando o desenho muda, para o builder poder forçar a reconstrução.
    public const int Versao = 1;

    private static readonly Color Veu = new Color(0.015f, 0.04f, 0.055f, 0.98f);
    private static readonly Color CorCartao = new Color(0.03f, 0.075f, 0.095f, 0.95f);
    private static readonly Color CorTexto = new Color(0.87f, 0.94f, 0.91f);
    private static readonly Color CorApagada = new Color(0.62f, 0.72f, 0.7f);
    private static readonly Color CorDestaque = new Color(0.9f, 0.6f, 0.25f, 1f);
    private static readonly Color CorDestaqueApagado = new Color(0.9f, 0.6f, 0.25f, 0.35f);

    /// <summary>Reconstrói o painel de vitória e volta a ligar as referências do componente.</summary>
    public static void Construir(WinScreen ecra, Transform canvas)
    {
        if (ecra == null || canvas == null) return;

        // A fonte vem dos textos que já existem na cena (Rajdhani).
        TMP_FontAsset fonte = FonteDe(ecra.painel) ?? TMP_Settings.defaultFontAsset;

        ecra.painel = GarantirPainel(ecra.painel, canvas, "WinPanel");
        Limpar(ecra.painel.transform);

        Transform cartao = CriarCartao(ecra, ecra.painel.transform);
        CriarConteudo(ecra, cartao, fonte);

        DefinirCamada(ecra.painel, canvas.gameObject.layer);
        ecra.painel.SetActive(false);
    }

    private static void CriarConteudo(WinScreen ecra, Transform cartao, TMP_FontAsset fonte)
    {
        // Traço âmbar por cima do título, como o destaque dos outros menus.
        var regra = new GameObject("Rule", typeof(RectTransform), typeof(Image));
        Colocar(regra.transform, cartao, new Vector2(0f, 190f), new Vector2(72f, 4f));
        regra.GetComponent<Image>().color = CorDestaque;
        regra.GetComponent<Image>().raycastTarget = false;

        Texto(cartao, "Title", "MISSÃO CUMPRIDA",
            new Vector2(0f, 140f), new Vector2(560f, 56f), 42, FontStyles.Bold, CorTexto,
            TextAlignmentOptions.Center, fonte);

        Texto(cartao, "Subtitle", "Desarmaram a estação a tempo. Boa jogada.",
            new Vector2(0f, 92f), new Vector2(520f, 32f), 20, FontStyles.Normal, CorApagada,
            TextAlignmentOptions.Center, fonte);

        // ---- Estatísticas da partida: tempo que sobrou e objetivos feitos ----
        var separador = new GameObject("StatsRule", typeof(RectTransform), typeof(Image));
        Colocar(separador.transform, cartao, new Vector2(0f, 28f), new Vector2(3f, 84f));
        separador.GetComponent<Image>().color = CorDestaqueApagado;
        separador.GetComponent<Image>().raycastTarget = false;

        Texto(cartao, "TempoRestanteLabel", "TEMPO RESTANTE",
            new Vector2(-165f, 52f), new Vector2(290f, 22f), 14, FontStyles.Bold, CorApagada,
            TextAlignmentOptions.Center, fonte);
        ecra.textoTempoRestante = Texto(cartao, "TempoRestanteValue", "00:00",
            new Vector2(-165f, 16f), new Vector2(290f, 44f), 34, FontStyles.Bold, CorTexto,
            TextAlignmentOptions.Center, fonte);

        Texto(cartao, "ObjetivosLabel", "OBJETIVOS CONCLUÍDOS",
            new Vector2(165f, 52f), new Vector2(290f, 22f), 14, FontStyles.Bold, CorApagada,
            TextAlignmentOptions.Center, fonte);
        ecra.textoObjetivos = Texto(cartao, "ObjetivosValue", "0/0",
            new Vector2(165f, 16f), new Vector2(290f, 44f), 34, FontStyles.Bold, CorTexto,
            TextAlignmentOptions.Center, fonte);

        // ---- Botões: repetir é a ação principal; voltar ao menu é secundária ----
        ecra.botaoRepetir = Botao(cartao, "PlayAgainButton", "Jogar de novo",
            new Vector2(0f, -84f), new Vector2(340f, 58f), CoresNormais(), fonte);
        ecra.botaoSair = Botao(cartao, "MenuButton", "Menu inicial",
            new Vector2(0f, -162f), new Vector2(340f, 58f), CoresSecundarias(), fonte);

        ConfigurarNavegacao(ecra.botaoRepetir, ecra.botaoSair);
    }

    private static Transform CriarCartao(WinScreen ecra, Transform pai)
    {
        var go = new GameObject("Card", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        Colocar(go.transform, pai, Vector2.zero, new Vector2(640f, 480f));
        var imagem = go.GetComponent<Image>();
        imagem.color = CorCartao;
        imagem.raycastTarget = false;

        // O grupo próprio permite animar só o cartão, sem mexer no véu.
        ecra.cartao = go.GetComponent<RectTransform>();
        ecra.grupoCartao = go.GetComponent<CanvasGroup>();
        ecra.grupoCartao.alpha = 1f;
        return go.transform;
    }

    private static GameObject GarantirPainel(GameObject painel, Transform canvas, string nome)
    {
        if (painel == null)
        {
            painel = new GameObject(nome, typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            painel.transform.SetParent(canvas, false);
            var rt = painel.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        var imagem = painel.GetComponent<Image>();
        if (imagem == null) imagem = painel.AddComponent<Image>();
        imagem.color = Veu;
        imagem.raycastTarget = true;

        if (painel.GetComponent<CanvasGroup>() == null) painel.AddComponent<CanvasGroup>();

        // A entrada é animada pelo WinScreen (véu + cartão); sem isto os dois
        // disputavam o mesmo alpha do grupo do painel.
        var transicao = painel.GetComponent<MenuPanelTransition>();
        if (transicao != null)
        {
            if (Application.isPlaying) Object.Destroy(transicao);
            else Object.DestroyImmediate(transicao);
        }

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

    private static TextMeshProUGUI Texto(Transform pai, string nome, string conteudo,
        Vector2 posicao, Vector2 tamanho, int fonteTam, FontStyles estilo, Color cor,
        TextAlignmentOptions alinhamento, TMP_FontAsset fonteAsset)
    {
        var go = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
        Colocar(go.transform, pai, posicao, tamanho);

        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (fonteAsset != null) tmp.font = fonteAsset;
        tmp.text = conteudo;
        tmp.fontSize = fonteTam;
        tmp.fontStyle = estilo;
        tmp.color = cor;
        tmp.alignment = alinhamento;
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.overflowMode = TextOverflowModes.Overflow;
        return tmp;
    }

    private static Button Botao(Transform pai, string nome, string conteudo,
        Vector2 posicao, Vector2 tamanho, ColorBlock cores, TMP_FontAsset fonte)
    {
        var go = new GameObject(nome, typeof(RectTransform), typeof(Image), typeof(Button));
        Colocar(go.transform, pai, posicao, tamanho);

        var imagem = go.GetComponent<Image>();
        imagem.color = Color.white;

        var botao = go.GetComponent<Button>();
        botao.targetGraphic = imagem;
        botao.colors = cores;

        Texto(go.transform, "Content", conteudo, Vector2.zero, tamanho, 22,
            FontStyles.Normal, CorTexto, TextAlignmentOptions.Center, fonte);

        return botao;
    }

    private static void ConfigurarNavegacao(Button primeiro, Button segundo)
    {
        if (primeiro != null) primeiro.navigation = new Navigation
        {
            mode = Navigation.Mode.Explicit,
            wrapAround = true,
            selectOnUp = segundo,
            selectOnDown = segundo
        };
        if (segundo != null) segundo.navigation = new Navigation
        {
            mode = Navigation.Mode.Explicit,
            wrapAround = true,
            selectOnUp = primeiro,
            selectOnDown = primeiro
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

    private static ColorBlock CoresSecundarias() => new ColorBlock
    {
        normalColor = new Color(0.05f, 0.11f, 0.12f, 1f),
        highlightedColor = new Color(0.16f, 0.28f, 0.27f, 1f),
        pressedColor = new Color(0.9f, 0.6f, 0.25f, 1f),
        selectedColor = new Color(0.3f, 0.3f, 0.22f, 1f),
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
