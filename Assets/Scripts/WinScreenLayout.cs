using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Desenha o ecrã de vitória por código, com a mesma paleta e tipografia dos outros
/// menus (veu escuro, cartão, título em Rajdhani e botões do ColorBlock habitual).
/// Como é código, o ecrã fica igual em qualquer cena, sem precisar de builders.
/// </summary>
public static class WinScreenLayout
{
    public const int Versao = 1;

    private static readonly Color Veu = new Color(0.015f, 0.04f, 0.055f, 0.98f);
    private static readonly Color CorCartao = new Color(0.03f, 0.075f, 0.095f, 0.95f);
    private static readonly Color CorTexto = new Color(0.87f, 0.94f, 0.91f);
    private static readonly Color CorApagada = new Color(0.62f, 0.72f, 0.7f);
    private static readonly Color CorDestaque = new Color(0.9f, 0.6f, 0.25f, 1f);

    /// <summary>Reconstrói o painel inteiro e devolve os botões que o WinScreen liga.</summary>
    public static GameObject Construir(Transform canvas, TMP_FontAsset fonte, out Button repetir, out Button sair)
    {
        var painel = new GameObject("WinPanel",
            typeof(RectTransform), typeof(Image), typeof(CanvasGroup), typeof(MenuPanelTransition));
        var painelRt = painel.GetComponent<RectTransform>();
        painelRt.SetParent(canvas, false);
        painelRt.anchorMin = Vector2.zero;
        painelRt.anchorMax = Vector2.one;
        painelRt.offsetMin = painelRt.offsetMax = Vector2.zero;

        var veu = painel.GetComponent<Image>();
        veu.color = Veu;
        veu.raycastTarget = true;

        CriarCartao(painel.transform, new Vector2(620f, 430f));

        // Traço de destaque por cima do título, como a marca dos idiomas na pausa.
        var regra = new GameObject("Rule", typeof(RectTransform), typeof(Image));
        Colocar(regra.transform, painel.transform, new Vector2(0f, 148f), new Vector2(72f, 3f));
        var regraImagem = regra.GetComponent<Image>();
        regraImagem.color = CorDestaque;
        regraImagem.raycastTarget = false;

        Texto(painel.transform, "Title", MenuTextKey.WinTitle,
            new Vector2(0f, 92f), new Vector2(760f, 64f), 42, FontStyles.Bold, CorTexto,
            TextAlignmentOptions.Center, fonte);

        Texto(painel.transform, "Subtitle", MenuTextKey.WinSubtitle,
            new Vector2(0f, 26f), new Vector2(520f, 68f), 20, FontStyles.Normal, CorApagada,
            TextAlignmentOptions.Center, fonte);

        repetir = Botao(painel.transform, "PlayAgainButton", MenuTextKey.WinPlayAgain,
            new Vector2(0f, -64f), new Vector2(320f, 58f), CoresNormais(), fonte);
        sair = Botao(painel.transform, "QuitButton", MenuTextKey.WinQuit,
            new Vector2(0f, -140f), new Vector2(320f, 58f), CoresPerigo(), fonte);

        DefinirCamada(painel, canvas.gameObject.layer);
        return painel;
    }

    private static void CriarCartao(Transform pai, Vector2 tamanho)
    {
        var go = new GameObject("Card", typeof(RectTransform), typeof(Image));
        Colocar(go.transform, pai, Vector2.zero, tamanho);
        var imagem = go.GetComponent<Image>();
        imagem.color = CorCartao;
        imagem.raycastTarget = false;
    }

    private static TextMeshProUGUI Texto(Transform pai, string nome, MenuTextKey chave,
        Vector2 posicao, Vector2 tamanho, int fonte, FontStyles estilo, Color cor,
        TextAlignmentOptions alinhamento, TMP_FontAsset fonteAsset)
    {
        var go = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
        Colocar(go.transform, pai, posicao, tamanho);

        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (fonteAsset != null) tmp.font = fonteAsset;
        tmp.text = MenuLocalization.GetText(chave);
        tmp.fontSize = fonte;
        tmp.fontStyle = estilo;
        tmp.color = cor;
        tmp.alignment = alinhamento;
        tmp.raycastTarget = false;
        go.AddComponent<MenuLocalizedText>().SetKey(chave);
        return tmp;
    }

    private static Button Botao(Transform pai, string nome, MenuTextKey chave,
        Vector2 posicao, Vector2 tamanho, ColorBlock cores, TMP_FontAsset fonte)
    {
        var go = new GameObject(nome, typeof(RectTransform), typeof(Image), typeof(Button));
        Colocar(go.transform, pai, posicao, tamanho);

        var imagem = go.GetComponent<Image>();
        imagem.color = Color.white;

        var botao = go.GetComponent<Button>();
        botao.targetGraphic = imagem;
        botao.colors = cores;

        var rotulo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        var rt = rotulo.GetComponent<RectTransform>();
        rt.SetParent(go.transform, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        var tmp = rotulo.GetComponent<TextMeshProUGUI>();
        if (fonte != null) tmp.font = fonte;
        tmp.text = MenuLocalization.GetText(chave);
        tmp.fontSize = 22;
        tmp.color = CorTexto;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        rotulo.AddComponent<MenuLocalizedText>().SetKey(chave);

        return botao;
    }

    /// <summary>As mesmas cores dos botões de todos os menus.</summary>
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

    /// <summary>Ação de saída com a cor de perigo usada no "Sair" da pausa.</summary>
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
