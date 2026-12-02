using TMPro;
using UnityEngine;

/// <summary>
/// Relogio de parede no vidro divisor: duas caras orientadas para a camara
/// local em LateUpdate, para o texto nunca aparecer ao contrario.
/// No ultimo minuto faz um pulso suave a vermelho.
/// </summary>
public class WallTimer : MonoBehaviour
{
    public TMP_Text[] displays;

    [Header("Camara (opcional - detetada pelo nome se vazia)")]
    [SerializeField] private Camera cameraP1;

    private Camera cameraLocal;

    private Color[] coresNormais;
    private Vector3[] escalasNormais;

    private void Start()
    {
        int total = displays != null ? displays.Length : 0;
        coresNormais = new Color[total];
        escalasNormais = new Vector3[total];

        for (int i = 0; i < total; i++)
        {
            if (displays[i] == null) continue;
            coresNormais[i] = displays[i].color;
            escalasNormais[i] = displays[i].rectTransform.localScale;
        }

        if (cameraP1 == null) cameraP1 = CamaraDe("Player", "Main Camera");
        cameraLocal = GameSession.room == 2 ? CamaraDe("Player2", "CameraP2") : cameraP1;
    }

    private static Camera CamaraDe(params string[] nomes)
    {
        foreach (string nome in nomes)
        {
            GameObject obj = GameObject.Find(nome);
            if (obj == null) continue;

            Camera cam = obj.GetComponent<Camera>();
            if (cam == null) cam = obj.GetComponentInChildren<Camera>(true);
            if (cam != null) return cam;
        }
        return null;
    }

    private void Update()
    {
        if (displays == null) return;

        if (GameTimer.EmCurtoCircuito)
        {
            for (int i = 0; i < displays.Length; i++)
            {
                if (displays[i] != null) displays[i].text = "";
            }
            return;
        }

        string texto = GameTimer.Formatar(GameTimer.TempoRestante);

        for (int i = 0; i < displays.Length; i++)
        {
            if (displays[i] == null) continue;
            displays[i].text = texto;
            GameTimer.AplicarAlerta(displays[i], coresNormais[i], escalasNormais[i]);
        }
    }

    private void LateUpdate()
    {
        if (displays == null) return;

        // Ambas as caras viradas para a camara do jogador desta maquina.
        if (displays.Length > 0) VirarPara(displays[0], cameraLocal);
        if (displays.Length > 1) VirarPara(displays[1], cameraLocal);
    }

    private static void VirarPara(TMP_Text texto, Camera camara)
    {
        if (texto == null || camara == null) return;

        Canvas canvas = texto.canvas;
        if (canvas == null) return;

        Vector3 alvo = camara.transform.position - canvas.transform.position;
        alvo.y = 0f;
        if (alvo.sqrMagnitude < 0.0001f) return;

        canvas.transform.rotation = Quaternion.LookRotation(alvo.normalized, Vector3.up);
    }
}
