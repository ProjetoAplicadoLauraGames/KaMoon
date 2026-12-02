using System.Collections;
using UnityEngine;

public class BotaoTerminalOxigenio : MonoBehaviour, IInteragivel
{
    [Header("Configuração do Terminal")]
    [Tooltip("1 = Terminal do Player 1 | 2 = Terminal do Player 2")]
    public int ladoJogador = 1;
    public EventoOxigenio gestorOxigenio;

    [Header("Feedback Visual (LED do Terminal)")]
    public Renderer indicadorVisual;
    public Color corNormal = Color.cyan;
    public Color corAlarme = Color.red;
    public Color corPulsoClique = Color.green;

    [Header("Luz Intermitente de Emergência")]
    [Tooltip("Arrasta para aqui a Point Light filha deste terminal")]
    public Light luzAlarmeTerminal;
    [Tooltip("Velocidade com que a luz vermelha pisca durante o alarme")]
    public float velocidadePiscar = 5f;
    [Tooltip("Intensidade máxima da luz vermelha")]
    public float intensidadeMaxima = 4f;

    private Coroutine pulsoCoroutine;
    private bool emPulsoVerde = false;

    void Start()
    {
        if (gestorOxigenio == null)
            gestorOxigenio = FindFirstObjectByType<EventoOxigenio>();

        AtualizarEstadoTerminal(false, false);
    }

    void Update()
    {
        if (luzAlarmeTerminal == null) return;

        // Se o alarme estiver ativo e o jogador não estiver no meio do pulso verde:
        if (gestorOxigenio != null && gestorOxigenio.AlarmeAtivo && !emPulsoVerde)
        {
            luzAlarmeTerminal.enabled = true;
            luzAlarmeTerminal.color = corAlarme;
            // Faz a intensidade oscilar entre 0 e intensidadeMaxima (efeito sirene/intermitente)
            luzAlarmeTerminal.intensity = Mathf.PingPong(Time.time * velocidadePiscar, 1f) * intensidadeMaxima;
        }
    }

    public void Interagir()
    {
        if (gestorOxigenio == null || !gestorOxigenio.AlarmeAtivo)
        {
            Debug.Log($"[Terminal Oxigénio P{ladoJogador}] Nenhum alarme ativo neste momento.");
            return;
        }

        gestorOxigenio.RegistarCliqueJogador(ladoJogador);

        if (pulsoCoroutine != null) StopCoroutine(pulsoCoroutine);
        pulsoCoroutine = StartCoroutine(PulsoFeedback());
    }

    private IEnumerator PulsoFeedback()
    {
        emPulsoVerde = true;
        AplicarCor(corPulsoClique);

        if (luzAlarmeTerminal != null)
        {
            luzAlarmeTerminal.enabled = true;
            luzAlarmeTerminal.color = corPulsoClique;
            luzAlarmeTerminal.intensity = intensidadeMaxima;
        }

        float espera = gestorOxigenio != null ? gestorOxigenio.toleranciaSincronizacao : 1.5f;
        yield return new WaitForSeconds(espera);

        emPulsoVerde = false;

        if (gestorOxigenio != null && gestorOxigenio.AlarmeAtivo)
        {
            AplicarCor(corAlarme);
        }
        else
        {
            AplicarCor(corNormal);
            if (luzAlarmeTerminal != null) luzAlarmeTerminal.enabled = false;
        }
    }

    public void AtualizarEstadoTerminal(bool emAlarme, bool estabilizado)
    {
        emPulsoVerde = false;

        if (pulsoCoroutine != null)
        {
            StopCoroutine(pulsoCoroutine);
            pulsoCoroutine = null;
        }

        AplicarCor(emAlarme ? corAlarme : corNormal);

        if (luzAlarmeTerminal != null)
        {
            luzAlarmeTerminal.enabled = emAlarme;
            luzAlarmeTerminal.color = corAlarme;
        }
    }

    private void AplicarCor(Color cor)
    {
        if (indicadorVisual == null) return;
        Material mat = indicadorVisual.material;
        mat.color = cor;
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", cor);

        mat.EnableKeyword("_EMISSION");
        if (mat.HasProperty("_EmissionColor"))
            mat.SetColor("_EmissionColor", cor * 2f);
    }
}