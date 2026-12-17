using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Desenha o HUD da partida por código, reutilizando os painéis HudP1/HudP2
/// que já estão na cena. O builder do Editor (Tools/KaMoon/Build HUD) usa o
/// mesmo código, por isso a cena guardada e o jogo nunca divergem.
/// Os widgets são criados uma só vez (procura pelo nome) e reconstruídos
/// por cima dos objetos existentes, sem duplicar painéis.
/// </summary>
public static class GameHudLayout
{
    // Muda quando o desenho muda, para o builder poder forçar a reconstrução.
    public const int Versao = 1;

    // Mesmas cores dos menus (PauseMenuLayout): véu/cartão/âmbar.
    private static readonly Color CorCartao = new Color(0.03f, 0.075f, 0.095f, 0.95f);
    private static readonly Color CorVeu = new Color(0.015f, 0.04f, 0.055f, 0.92f);
    private static readonly Color CorTrilho = new Color(0.06f, 0.12f, 0.13f, 0.95f);
    private static readonly Color CorAmbar = new Color(0.9f, 0.6f, 0.25f, 1f);

    /// <summary>Texto principal dos menus, com contraste sobre o véu/cartão.</summary>
    public static readonly Color CorTexto = new Color(0.87f, 0.94f, 0.91f);

    /// <summary>Mesmo vermelho já usado na barra quando a carga está baixa.</summary>
    public static readonly Color CorBateriaBaixa = new Color(1f, 0.25f, 0.25f, 1f);

    // Painel do jogador: rótulo + voz em cima, barra no meio, aviso em baixo.
    private const float LarguraPainel = 280f;
    private const float AlturaPainel = 96f;

    /// <summary>Mostra/repõe os widgets do HUD nos painéis existentes (idempotente).</summary>
    public static void Construir(GameHud hud)
    {
        if (hud == null) return;

        Transform raiz = hud.transform;
        ConfigurarEscala(hud.gameObject);

        TMP_FontAsset fonte = FonteDaCena();

        hud.cargaP1 = ConstruirPainelJogador(raiz, "HudP1", true, fonte);
        hud.cargaP2 = ConstruirPainelJogador(raiz, "HudP2", false, fonte);
        ConstruirContadorObjetivos(raiz, fonte);
    }

    /// <summary>Garante um painel HudPx e devolve a imagem de enchimento da sua barra.</summary>
    private static Image ConstruirPainelJogador(Transform raiz, string nome, bool ehP1, TMP_FontAsset fonte)
    {
        GameObject painel = GarantirPainel(raiz, nome, ehP1);
        Transform alvo = painel.transform;

        // A barra antiga (Bar/Fill) fica onde está na hierarquia; só muda a posição dela.
        Image fill = GarantirBarra(alvo);

        // Rótulo da bateria (o GameHud atualiza o valor e a cor).
        Texto(alvo, "RotuloBateria", "Bateria 100%",
            new Vector2(-52f, 32f), new Vector2(168f, 24f),
            18, FontStyles.Bold, CorTexto, TextAlignmentOptions.Left, fonte);

        // Indicador de voz: cápsula com LED âmbar e texto, escondida até alguém falar.
        GameObject voz = GarantirCaixa(alvo, "IndicadorVoz", new Vector2(90f, 32f), new Vector2(92f, 24f), CorCartao);
        ColocarCentro(GarantirObjeto(voz.transform, "Ponto", typeof(Image)).transform,
            new Vector2(-34f, 0f), new Vector2(10f, 10f));
        var ponto = voz.transform.Find("Ponto").GetComponent<Image>();
        ponto.color = CorAmbar;
        ponto.raycastTarget = false;
        Texto(voz.transform, "Texto", "A falar",
            new Vector2(10f, 0f), new Vector2(64f, 24f),
            15, FontStyles.Bold, CorTexto, TextAlignmentOptions.Center, fonte);
        voz.SetActive(false);

        // Aviso de bateria baixa (o GameHud liga/desliga e faz o pulso).
        var aviso = Texto(alvo, "AvisoBateriaBaixa", "Bateria baixa!",
            new Vector2(0f, -26f), new Vector2(264f, 22f),
            16, FontStyles.Bold, CorBateriaBaixa, TextAlignmentOptions.Center, fonte);
        aviso.gameObject.SetActive(false);

        DefinirCamada(painel, raiz.gameObject.layer);
        return fill;
    }

    /// <summary>Contador único de objetivos, centrado no topo do canvas do HUD.</summary>
    private static void ConstruirContadorObjetivos(Transform raiz, TMP_FontAsset fonte)
    {
        GameObject contador = GarantirObjeto(raiz, "ContadorObjetivos", typeof(Image)).gameObject;
        var imagem = contador.GetComponent<Image>();
        imagem.color = CorCartao;
        imagem.raycastTarget = false;

        // Ancorado ao centro-topo: com Expand mantém-se centrado em 16:9 e 16:10.
        var rt = contador.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -20f);
        rt.sizeDelta = new Vector2(252f, 38f);

        var texto = GarantirTexto(contador.transform, "Texto");
        texto.text = "Objetivos 0/0";
        texto.fontSize = 18;
        texto.fontStyle = FontStyles.Bold;
        texto.color = CorTexto;
        texto.alignment = TextAlignmentOptions.Center;
        texto.rectTransform.anchorMin = Vector2.zero;
        texto.rectTransform.anchorMax = Vector2.one;
        texto.rectTransform.offsetMin = new Vector2(10f, 3f);
        texto.rectTransform.offsetMax = new Vector2(-10f, -3f);

        if (fonte != null) texto.font = fonte;
        DefinirCamada(contador, raiz.gameObject.layer);
    }

    /// <summary>Canvas 1280x720 com Expand: cantos fixos, centro sempre centrado.</summary>
    private static void ConfigurarEscala(GameObject canvas)
    {
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvas.GetComponentInChildren<CanvasScaler>(true);
        if (scaler == null) return;

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
    }

    private static GameObject GarantirPainel(Transform raiz, string nome, bool ehP1)
    {
        Transform existente = raiz.Find(nome);
        GameObject painel;
        if (existente != null)
        {
            painel = existente.gameObject;
        }
        else
        {
            painel = new GameObject(nome, typeof(RectTransform), typeof(Image));
            painel.transform.SetParent(raiz, false);
        }

        var imagem = painel.GetComponent<Image>();
        if (imagem == null) imagem = painel.AddComponent<Image>();
        imagem.color = CorVeu;
        imagem.raycastTarget = false;

        var rt = painel.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(ehP1 ? 0f : 1f, 1f);
        rt.pivot = new Vector2(ehP1 ? 0f : 1f, 1f);
        rt.anchoredPosition = new Vector2(ehP1 ? 24f : -24f, -22f);
        rt.sizeDelta = new Vector2(LarguraPainel, AlturaPainel);
        return painel;
    }

    /// <summary>Reposiciona a barra existente (Bar/Fill) e devolve o seu enchimento.</summary>
    private static Image GarantirBarra(Transform painel)
    {
        Transform barra = painel.Find("Bar");
        if (barra == null)
        {
            barra = GarantirObjeto(painel, "Bar", typeof(Image));
            GarantirObjeto(barra, "Fill", typeof(Image));
        }

        var fundo = barra.GetComponent<Image>();
        if (fundo == null) fundo = barra.gameObject.AddComponent<Image>();
        fundo.color = CorTrilho;
        fundo.raycastTarget = false;

        ColocarCentro(barra, new Vector2(0f, 2f), new Vector2(LarguraPainel - 16f, 18f));

        var fill = barra.Find("Fill")?.GetComponent<Image>();
        if (fill == null)
        {
            // Cena antiga sem o nome esperado: usa o primeiro Image filho da barra.
            fill = barra.GetComponentInChildren<Image>(false);
        }
        if (fill == null) return null;

        fill.raycastTarget = false;
        var rtFill = fill.rectTransform;
        rtFill.anchorMin = Vector2.zero;
        rtFill.anchorMax = Vector2.one;
        rtFill.offsetMin = rtFill.offsetMax = Vector2.zero;
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        return fill;
    }

    private static GameObject GarantirCaixa(Transform pai, string nome, Vector2 posicao, Vector2 tamanho, Color cor)
    {
        var go = GarantirObjeto(pai, nome, typeof(Image)).gameObject;
        ColocarCentro(go.transform, posicao, tamanho);
        var imagem = go.GetComponent<Image>();
        imagem.color = cor;
        imagem.raycastTarget = false;
        return go;
    }

    private static TextMeshProUGUI GarantirTexto(Transform pai, string nome)
    {
        var go = GarantirObjeto(pai, nome, typeof(TextMeshProUGUI)).gameObject;
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        return tmp;
    }

    private static TextMeshProUGUI Texto(Transform pai, string nome, string conteudo,
        Vector2 posicao, Vector2 tamanho, int tamanhoFonte, FontStyles estilo, Color cor,
        TextAlignmentOptions alinhamento, TMP_FontAsset fonte)
    {
        var tmp = GarantirTexto(pai, nome);
        ColocarCentro(tmp.transform, posicao, tamanho);
        if (fonte != null) tmp.font = fonte;
        tmp.text = conteudo;
        tmp.fontSize = tamanhoFonte;
        tmp.fontStyle = estilo;
        tmp.color = cor;
        tmp.alignment = alinhamento;
        return tmp;
    }

    /// <summary>Obter ou criar um filho direto pelo nome, sem nunca duplicar.</summary>
    private static Transform GarantirObjeto(Transform pai, string nome, Type componente)
    {
        Transform filho = pai.Find(nome);
        if (filho != null)
        {
            if (filho.GetComponent(componente) == null)
                filho.gameObject.AddComponent(componente);
            return filho;
        }

        var go = new GameObject(nome, typeof(RectTransform), componente);
        go.transform.SetParent(pai, false);
        return go.transform;
    }

    private static void ColocarCentro(Transform filho, Vector2 posicao, Vector2 tamanho)
    {
        filho.SetParent(filho.parent, false);
        var rt = filho.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.localScale = Vector3.one;
        rt.anchoredPosition = posicao;
        rt.sizeDelta = tamanho;
    }

    /// <summary>A fonte do HUD vem dos textos que já estão na cena (a do menu é a Rajdhani).</summary>
    private static TMP_FontAsset FonteDaCena()
    {
        TMP_FontAsset encontrada = null;
        foreach (GameObject raiz in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            foreach (var texto in raiz.GetComponentsInChildren<TMP_Text>(true))
            {
                if (texto.font == null) continue;
                if (texto.font.name.IndexOf("Rajdhani", StringComparison.OrdinalIgnoreCase) >= 0)
                    return texto.font;
                if (encontrada == null) encontrada = texto.font;
            }
        }
        return encontrada ?? TMP_Settings.defaultFontAsset;
    }

    private static void DefinirCamada(GameObject raiz, int camada)
    {
        foreach (Transform filho in raiz.GetComponentsInChildren<Transform>(true))
            filho.gameObject.layer = camada;
    }
}
