using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Desenha o menu de pausa por código. O builder do Editor usa o mesmo código, por isso
/// o menu fica igual mesmo quando a cena guardada tem a versão antiga do painel.
/// </summary>
public static class PauseMenuLayout
{
    // Muda quando o desenho muda, para o builder poder forçar a reconstrução.
    public const int Versao = 2;

    private static readonly Color Veu = new Color(0.015f, 0.04f, 0.055f, 0.98f);
    private static readonly Color CorCartao = new Color(0.03f, 0.075f, 0.095f, 0.95f);
    private static readonly Color CorTexto = new Color(0.87f, 0.94f, 0.91f);
    private static readonly Color CorApagada = new Color(0.62f, 0.72f, 0.7f);
    private static readonly Color CorTrilho = new Color(0.06f, 0.12f, 0.13f, 1f);
    private static readonly Color CorCheio = new Color(0.3f, 0.48f, 0.39f, 1f);
    private static readonly Color CorDestaque = new Color(0.9f, 0.6f, 0.25f, 1f);

    private const float Coluna = 440f;
    private const float Esquerda = -245f;
    private const float Direita = 245f;

    /// <summary>Reconstrói os dois painéis e volta a ligar as referências do componente.</summary>
    public static void Construir(PauseMenu menu, Transform canvas)
    {
        if (menu == null || canvas == null) return;

        // A fonte do menu vem dos textos que já existem na cena (Rajdhani).
        TMP_FontAsset fonte = FonteDe(menu.painelSettings) ?? FonteDe(menu.painelPausa) ?? TMP_Settings.defaultFontAsset;

        menu.painelPausa = GarantirPainel(menu.painelPausa, canvas, "PausePanel");
        menu.painelSettings = GarantirPainel(menu.painelSettings, canvas, "SettingsPanel");

        ConstruirPausa(menu, fonte, canvas.gameObject.layer);
        ConstruirDefinicoes(menu, fonte, canvas.gameObject.layer);

        menu.painelPausa.SetActive(false);
        menu.painelSettings.SetActive(false);
    }

    private static void ConstruirPausa(PauseMenu menu, TMP_FontAsset fonte, int camada)
    {
        Transform painel = menu.painelPausa.transform;
        Limpar(painel);
        CriarCartao(painel, new Vector2(460f, 420f));

        Texto(painel, "Title", MenuTextKey.PauseTitle, MenuLocalization.GetText(MenuTextKey.PauseTitle),
            new Vector2(0f, 140f), new Vector2(400f, 54f), 38, FontStyles.Bold, CorTexto,
            TextAlignmentOptions.Center, fonte);

        menu.botaoRetomar = Botao(painel, "ResumeButton", MenuTextKey.PauseResume, null,
            new Vector2(0f, 52f), new Vector2(300f, 56f), CoresNormais(), fonte);
        menu.botaoSettings = Botao(painel, "SettingsButton", MenuTextKey.PauseSettings, null,
            new Vector2(0f, -14f), new Vector2(300f, 56f), CoresNormais(), fonte);
        // Ação destrutiva separada das outras e com cor própria.
        menu.botaoSair = Botao(painel, "QuitButton", MenuTextKey.Quit, null,
            new Vector2(0f, -100f), new Vector2(300f, 56f), CoresPerigo(), fonte);

        Texto(painel, "Hint", MenuTextKey.PauseHint, MenuLocalization.GetText(MenuTextKey.PauseHint),
            new Vector2(0f, -170f), new Vector2(400f, 22f), 13, FontStyles.Normal, CorApagada,
            TextAlignmentOptions.Center, fonte);

        DefinirCamada(menu.painelPausa, camada);
    }

    private static void ConstruirDefinicoes(PauseMenu menu, TMP_FontAsset fonte, int camada)
    {
        Transform painel = menu.painelSettings.transform;
        Limpar(painel);
        CriarCartao(painel, new Vector2(1000f, 600f));

        Texto(painel, "Title", MenuTextKey.PauseSettings, MenuLocalization.GetText(MenuTextKey.PauseSettings),
            new Vector2(0f, 262f), new Vector2(900f, 44f), 34, FontStyles.Bold, CorTexto,
            TextAlignmentOptions.Center, fonte);

        // ---- Coluna esquerda: opções ----
        Texto(painel, "GameTitle", MenuTextKey.PauseGame, MenuLocalization.GetText(MenuTextKey.PauseGame),
            new Vector2(Esquerda, 212f), new Vector2(Coluna, 22f), 16, FontStyles.Bold, CorApagada,
            TextAlignmentOptions.Left, fonte);

        Texto(painel, "LanguageLabel", MenuTextKey.Language, MenuLocalization.GetText(MenuTextKey.Language),
            new Vector2(Esquerda, 176f), new Vector2(Coluna, 24f), 18, FontStyles.Normal, CorTexto,
            TextAlignmentOptions.Left, fonte);
        ConstruirIdiomas(menu, painel, fonte);

        Texto(painel, "SensitivityLabel", MenuTextKey.PauseSensitivity, MenuLocalization.GetText(MenuTextKey.PauseSensitivity),
            new Vector2(Esquerda, 92f), new Vector2(Coluna, 24f), 18, FontStyles.Normal, CorTexto,
            TextAlignmentOptions.Left, fonte);
        menu.textoSensibilidade = Texto(painel, "SensitivityValue", null, "0.80",
            new Vector2(Esquerda, 92f), new Vector2(Coluna, 24f), 18, FontStyles.Normal, CorApagada,
            TextAlignmentOptions.Right, fonte);
        menu.sliderSensibilidade = CriarSlider(painel, "SensitivitySlider",
            new Vector2(Esquerda, 64f), new Vector2(Coluna, 22f), 0.1f, 2f, 0.8f);

        Texto(painel, "SoundTitle", MenuTextKey.PauseSound, MenuLocalization.GetText(MenuTextKey.PauseSound),
            new Vector2(Esquerda, 16f), new Vector2(Coluna, 22f), 16, FontStyles.Bold, CorApagada,
            TextAlignmentOptions.Left, fonte);
        Texto(painel, "MasterVolumeLabel", MenuTextKey.MasterVolume, MenuLocalization.GetText(MenuTextKey.MasterVolume),
            new Vector2(Esquerda, -18f), new Vector2(Coluna, 24f), 18, FontStyles.Normal, CorTexto,
            TextAlignmentOptions.Left, fonte);
        menu.textoVolume = Texto(painel, "VolumeValue", null, "100%",
            new Vector2(Esquerda, -18f), new Vector2(Coluna, 24f), 18, FontStyles.Normal, CorApagada,
            TextAlignmentOptions.Right, fonte);
        menu.sliderVolume = CriarSlider(painel, "VolumeSlider",
            new Vector2(Esquerda, -46f), new Vector2(Coluna, 22f), 0f, 1f, 1f);
        menu.toggleSilenciar = CriarToggle(painel, "MuteToggle", MenuTextKey.MuteSound,
            new Vector2(Esquerda - Coluna * 0.5f + 13f, -88f), fonte);

        Texto(painel, "ScreenTitle", MenuTextKey.PauseScreen, MenuLocalization.GetText(MenuTextKey.PauseScreen),
            new Vector2(Esquerda, -128f), new Vector2(Coluna, 22f), 16, FontStyles.Bold, CorApagada,
            TextAlignmentOptions.Left, fonte);
        menu.toggleEcraInteiro = CriarToggle(painel, "FullscreenToggle", MenuTextKey.Fullscreen,
            new Vector2(Esquerda - Coluna * 0.5f + 13f, -166f), fonte);

        // ---- Coluna direita: controlos ----
        Texto(painel, "ControlsTitle", MenuTextKey.PauseControls, MenuLocalization.GetText(MenuTextKey.PauseControls),
            new Vector2(Direita, 212f), new Vector2(Coluna, 22f), 16, FontStyles.Bold, CorApagada,
            TextAlignmentOptions.Left, fonte);
        // Texto localizado para acompanhar a troca de idioma em tempo real.
        Texto(painel, "ControlsList", MenuTextKey.PauseControlsList, MenuLocalization.GetText(MenuTextKey.PauseControlsList),
            new Vector2(Direita, 124f), new Vector2(Coluna, 150f), 15, FontStyles.Normal, CorTexto,
            TextAlignmentOptions.Left, fonte);

        menu.botaoVoltar = Botao(painel, "BackButton", MenuTextKey.Back, null,
            new Vector2(0f, -262f), new Vector2(240f, 50f), CoresNormais(), fonte);

        DefinirCamada(menu.painelSettings, camada);
    }

    /// <summary>Segmento PT / EN em vez de dropdown: lê-se melhor e não precisa de sprites.</summary>
    private static void ConstruirIdiomas(PauseMenu menu, Transform painel, TMP_FontAsset fonte)
    {
        menu.botoesIdioma.Clear();
        menu.marcasIdioma.Clear();

        int total = Mathf.Max(1, MenuLocalization.LanguageCount);
        const float largura = 205f;
        const float espaco = 15f;

        for (int i = 0; i < total; i++)
        {
            float x = Esquerda + (i - (total - 1) * 0.5f) * (largura + espaco);
            Button botao = Botao(painel, "LanguageButton" + i, null, MenuLocalization.LanguageNames[i],
                new Vector2(x, 140f), new Vector2(largura, 34f), CoresNormais(), fonte, 17);

            var marca = new GameObject("Marca", typeof(RectTransform), typeof(Image));
            Colocar(marca.transform, botao.transform, new Vector2(0f, -15f), new Vector2(60f, 3f));
            var imagem = marca.GetComponent<Image>();
            imagem.color = CorDestaque;
            imagem.raycastTarget = false;

            menu.botoesIdioma.Add(botao);
            menu.marcasIdioma.Add(marca);
        }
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

    private static void CriarCartao(Transform pai, Vector2 tamanho)
    {
        var go = new GameObject("Card", typeof(RectTransform), typeof(Image));
        Colocar(go.transform, pai, Vector2.zero, tamanho);
        var imagem = go.GetComponent<Image>();
        imagem.color = CorCartao;
        imagem.raycastTarget = false;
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

    private static Slider CriarSlider(Transform pai, string nome, Vector2 posicao, Vector2 tamanho,
        float minimo, float maximo, float valor)
    {
        var go = new GameObject(nome, typeof(RectTransform), typeof(Image), typeof(Slider));
        Colocar(go.transform, pai, posicao, tamanho);
        go.GetComponent<Image>().color = CorTrilho;

        var area = new GameObject("Fill Area", typeof(RectTransform));
        var areaRt = area.GetComponent<RectTransform>();
        areaRt.SetParent(go.transform, false);
        areaRt.anchorMin = new Vector2(0f, 0.25f);
        areaRt.anchorMax = new Vector2(1f, 0.75f);
        areaRt.offsetMin = new Vector2(4f, 0f);
        areaRt.offsetMax = new Vector2(-4f, 0f);

        var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        var fillRt = fill.GetComponent<RectTransform>();
        fillRt.SetParent(areaRt, false);
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = fillRt.offsetMax = Vector2.zero;
        fill.GetComponent<Image>().color = CorCheio;

        var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        var handleAreaRt = handleArea.GetComponent<RectTransform>();
        handleAreaRt.SetParent(go.transform, false);
        handleAreaRt.anchorMin = Vector2.zero;
        handleAreaRt.anchorMax = Vector2.one;
        handleAreaRt.offsetMin = new Vector2(8f, 0f);
        handleAreaRt.offsetMax = new Vector2(-8f, 0f);

        var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        var handleRt = handle.GetComponent<RectTransform>();
        handleRt.SetParent(handleAreaRt, false);
        handleRt.anchorMin = new Vector2(0f, 0f);
        handleRt.anchorMax = new Vector2(0f, 1f);
        handleRt.sizeDelta = new Vector2(18f, 0f);
        handle.GetComponent<Image>().color = CorDestaque;

        var gradiente = go.GetComponent<Slider>();
        gradiente.fillRect = fillRt;
        gradiente.handleRect = handleRt;
        gradiente.targetGraphic = handle.GetComponent<Image>();
        gradiente.direction = Slider.Direction.LeftToRight;
        gradiente.minValue = minimo;
        gradiente.maxValue = maximo;
        gradiente.SetValueWithoutNotify(valor);
        return gradiente;
    }

    private static Toggle CriarToggle(Transform pai, string nome, MenuTextKey chave, Vector2 posicao, TMP_FontAsset fonte)
    {
        var go = new GameObject(nome, typeof(RectTransform), typeof(Image), typeof(Toggle));
        Colocar(go.transform, pai, posicao, new Vector2(26f, 26f));
        var fundo = go.GetComponent<Image>();
        fundo.color = CorTrilho;

        var check = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
        Colocar(check.transform, go.transform, Vector2.zero, new Vector2(18f, 18f));
        check.GetComponent<Image>().color = CorDestaque;

        var toggle = go.GetComponent<Toggle>();
        toggle.targetGraphic = fundo;
        toggle.graphic = check.GetComponent<Image>();
        toggle.SetIsOnWithoutNotify(false);

        Texto(pai, nome + "Label", chave, MenuLocalization.GetText(chave),
            new Vector2(posicao.x + 110f, posicao.y), new Vector2(220f, 34f), 18,
            FontStyles.Normal, CorTexto, TextAlignmentOptions.Left, fonte);

        return toggle;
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
