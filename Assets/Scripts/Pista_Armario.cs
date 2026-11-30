using UnityEngine;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class LeitorPistaArmario : MonoBehaviour, IInteragivel
{
    [Header("Interface da Pista")]
    public GameObject painelNota; // O Painel_NotaArmario
    [SerializeField] private TextMeshProUGUI textoNota; // O Texto_NotaArmario
    public PuzzleEstante3D livroCerto; // Referência ao script PuzzleLivro

    private GameObject portaArmario;
    [HideInInspector] public bool isOpen = false;

    private bool notaAberta = false;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip[] abrirSom;

    private Collider lockerCollider;
    private Collider doorCollider;

    void Start()
    {
        if (painelNota != null) {
            painelNota.SetActive(false);
            textoNota.text = "MANUAL DE PROTOCOLO DE EMERGÊNCIA\n\nEm caso de sobrecarga do reator, levantar imediatamente o " + (livroCerto.indiceLivroCorreto + 1) + "º livro da segunda linha.\n\nPS: Boa sorte, contamos em si.";
            
        }
        
        portaArmario = transform.GetChild(0).gameObject;
        lockerCollider = GetComponent<Collider>();
        doorCollider = transform.GetChild(0).GetComponent<Collider>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        #if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                FecharNota();

            if (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)
                FecharNota();
        #endif
    }

    public void Interagir()
    {
        if (portaArmario != null)
        {
            if (isOpen) {
                AbrirNota();
            }
        }
    }

    public void AbrirNota()
    {
        PauseMenu.NotificarModal(true);
        notaAberta = true;
        if (painelNota != null)
            painelNota.SetActive(true);

        Debug.Log("<color=cyan>[ARMARIO]</color> Player 1 abriu a nota com a pista!");
    }

    public void FecharNota()
    {
        if (!notaAberta) return;
        PauseMenu.NotificarModal(false);
        notaAberta = false;
        if (painelNota != null)
            painelNota.SetActive(false);
    }
}