using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD uGUI da partida: barra de bateria do jogador local (com aviso quando
/// está baixa), contador de objetivos e indicador de voz. O desenho dos
/// widgets vive em <see cref="GameHudLayout"/> e reaproveita os painéis
/// HudP1/HudP2 da cena; este componente só alimenta os valores.
/// </summary>
public class GameHud : MonoBehaviour
{
    public Image cargaP1;
    public Image cargaP2;

    /// <summary>Carga a partir da qual a bateria é considerada baixa (15%).</summary>
    private const float LimiarBateriaBaixa = 0.15f;

    private Battery bateriaP1;
    private Battery bateriaP2;
    private LocalVoiceChat voz;

    // Jogador dono deste ecrã: sala 2 = P2; sala 1 e modo local (sala 0) = P1.
    private int jogadorLocal = 1;

    // Widgets do painel do jogador local, ligados depois do layout.
    private TMP_Text textoBateria;
    private GameObject avisoBateriaBaixa;
    private TMP_Text textoAviso;
    private GameObject indicadorVoz;

    private TMP_Text textoObjetivos;
    private int ultimoPercentual = -1;
    private bool ultimaBaixa;
    private int totalObjetivosVisto = -1;
    private string listaFeitosVista;
    private float temporizadorObjetivos;

    private void Awake()
    {
        jogadorLocal = GameSession.room == 2 ? 2 : 1;

        // Desenha (ou repõe) os widgets nos painéis que já estão na cena.
        GameHudLayout.Construir(this);

        foreach (Battery b in FindObjectsByType<Battery>(FindObjectsInactive.Include))
        {
            if (b.PlayerNumber == 1) bateriaP1 = b;
            else if (b.PlayerNumber == 2) bateriaP2 = b;
        }

        foreach (LocalVoiceChat v in FindObjectsByType<LocalVoiceChat>(FindObjectsInactive.Include))
        {
            voz = v;
            break;
        }

        // Em rede cada ecrã pertence a um jogador: mostra só o painel dele,
        // ao mesmo modo que a Hotbar esconde a barra alheia. No modo local
        // (sala 0) fica o P1, como o resto do jogo.
        EsconderPainel(jogadorLocal == 1 ? cargaP2 : cargaP1,
                       jogadorLocal == 1 ? "HudP2" : "HudP1");

        LigarWidgets();
    }

    /// <summary>Aponta os campos para os widgets do jogador local criados pelo layout.</summary>
    private void LigarWidgets()
    {
        Transform painel = transform.Find("HudP" + jogadorLocal);
        if (painel != null)
        {
            textoBateria = painel.Find("RotuloBateria")?.GetComponent<TMP_Text>();

            Transform aviso = painel.Find("AvisoBateriaBaixa");
            if (aviso != null)
            {
                avisoBateriaBaixa = aviso.gameObject;
                textoAviso = aviso.GetComponent<TMP_Text>();
            }

            Transform indicador = painel.Find("IndicadorVoz");
            if (indicador != null) indicadorVoz = indicador.gameObject;
        }

        Transform contador = transform.Find("ContadorObjetivos");
        if (contador != null)
            textoObjetivos = contador.Find("Texto")?.GetComponent<TMP_Text>();
    }

    /// <summary>Sobe da barra ate ao painel HudP1/HudP2 e desativa-o (inclui o fundo).</summary>
    private static void EsconderPainel(Image barra, string nomePainel)
    {
        if (barra == null) return;

        Transform painel = barra.transform;
        while (painel != null && painel.name != nomePainel)
            painel = painel.parent;

        if (painel != null) painel.gameObject.SetActive(false);
    }

    private void Update()
    {
        Atualizar(cargaP1, bateriaP1);
        Atualizar(cargaP2, bateriaP2);
        AtualizarPainelLocal();
        AtualizarObjetivos();
    }

    private static void Atualizar(Image barra, Battery bateria)
    {
        if (bateria == null || barra == null) return;
        float carga = Mathf.Clamp01(bateria.Charge);
        barra.fillAmount = carga;
        barra.color = carga <= LimiarBateriaBaixa
            ? new Color(1f, 0.25f, 0.25f)
            : new Color(0.9f, 0.6f, 0.25f);
    }

    /// <summary>Percentagem, aviso a pulsar e voz do jogador local.</summary>
    private void AtualizarPainelLocal()
    {
        Battery bateria = jogadorLocal == 1 ? bateriaP1 : bateriaP2;
        float carga = bateria != null ? Mathf.Clamp01(bateria.Charge) : 1f;
        bool baixa = bateria != null && carga <= LimiarBateriaBaixa;

        int percentual = Mathf.RoundToInt(carga * 100f);
        if (textoBateria != null && (percentual != ultimoPercentual || baixa != ultimaBaixa))
        {
            textoBateria.text = "Bateria  " + percentual + "%";
            textoBateria.color = baixa ? GameHudLayout.CorBateriaBaixa : GameHudLayout.CorTexto;
        }
        ultimoPercentual = percentual;
        ultimaBaixa = baixa;

        // Aviso de bateria baixa, com pulso suave no texto.
        if (avisoBateriaBaixa != null && avisoBateriaBaixa.activeSelf != baixa)
            avisoBateriaBaixa.SetActive(baixa);
        if (baixa && textoAviso != null)
        {
            float pulso = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 6f);
            Color cor = GameHudLayout.CorBateriaBaixa;
            cor.a = pulso;
            textoAviso.color = cor;
        }

        // Indicador de voz só enquanto o push-to-talk está premido.
        bool aFalar = voz != null && voz.TalkingPlayer == jogadorLocal;
        if (indicadorVoz != null && indicadorVoz.activeSelf != aFalar)
            indicadorVoz.SetActive(aFalar);
    }

    /// <summary>Contador X/Y de objetivos; revê a lista algumas vezes por segundo.</summary>
    private void AtualizarObjetivos()
    {
        if (textoObjetivos == null) return;

        temporizadorObjetivos -= Time.unscaledDeltaTime;
        if (temporizadorObjetivos > 0f) return;
        temporizadorObjetivos = 0.25f;

        int total = ObjetivosPartida.Total;
        string lista = ObjetivosPartida.ListaFeitos();
        if (total == totalObjetivosVisto && lista == listaFeitosVista) return;
        totalObjetivosVisto = total;
        listaFeitosVista = lista;

        if (total == 0)
        {
            textoObjetivos.text = "Objetivos —";
            return;
        }

        int feitos = 0;
        if (!string.IsNullOrEmpty(lista))
        {
            foreach (string id in lista.Split('|'))
                if (id.Length > 0 && ObjetivosPartida.Contem(id)) feitos++;
        }

        textoObjetivos.text = "Objetivos  " + feitos + "/" + total;
    }
}
