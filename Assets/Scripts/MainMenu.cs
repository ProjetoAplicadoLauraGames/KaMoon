using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MainMenu : MonoBehaviour
{
    [Header("Menus")]
    [Tooltip("Painel do menu de opcoes (Criado por Tools/KaMoon/Build Options Menu)")]
    public GameObject optionsMenuPanel;
    public Button firstSelectedButton;
    public GameObject briefingPanel;
    public Button briefingFirstButton;
    public GameObject modePanel;
    public Button modeFirstButton;

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        CorrigirRealces();
        LimparSelecao();
    }

    private void Start()
    {
        // O EventSystem pode inicializar depois do OnEnable do menu.
        LimparSelecao();
    }

    // A selecao so aparece quando o jogador navega com teclado/comando. Com o
    // rato, o botao apontado e o unico que fica aceso (o Jogar ficava sempre
    // destacado enquanto o rato passava nos outros botoes).
    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        if (EventSystem.current == null) return;

        bool navegou = false;

        Keyboard teclado = Keyboard.current;
        if (teclado != null)
        {
            navegou |= teclado.upArrowKey.wasPressedThisFrame || teclado.downArrowKey.wasPressedThisFrame
                    || teclado.leftArrowKey.wasPressedThisFrame || teclado.rightArrowKey.wasPressedThisFrame
                    || teclado.wKey.wasPressedThisFrame || teclado.sKey.wasPressedThisFrame;
        }

        Gamepad comando = Gamepad.current;
        if (comando != null)
        {
            navegou |= comando.dpad.up.wasPressedThisFrame || comando.dpad.down.wasPressedThisFrame
                    || comando.dpad.left.wasPressedThisFrame || comando.dpad.right.wasPressedThisFrame
                    || comando.leftStick.up.wasPressedThisFrame || comando.leftStick.down.wasPressedThisFrame
                    || comando.leftStick.left.wasPressedThisFrame || comando.leftStick.right.wasPressedThisFrame;
        }

        if (navegou)
        {
            if (EventSystem.current.currentSelectedGameObject == null && firstSelectedButton != null)
                firstSelectedButton.Select();
            return;
        }

        Mouse rato = Mouse.current;
        if (rato == null) return;

        bool ratoAtivo = rato.delta.ReadValue().sqrMagnitude > 0.01f || rato.leftButton.wasPressedThisFrame;
        if (ratoAtivo)
            LimparSelecao();
#endif
    }

    private void LimparSelecao()
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    // Cada botao tem de pintar a sua propria imagem; se a cena vier com um alvo
    // trocado (aconteceu ao OptionsButton), o realce aparece noutro botao.
    private void CorrigirRealces()
    {
        Button[] botoes = GetComponentsInChildren<Button>(true);
        foreach (Button botao in botoes)
        {
            if (botao.targetGraphic != null && botao.targetGraphic.gameObject == botao.gameObject)
                continue;

            Graphic propria = botao.GetComponent<Graphic>();
            if (propria != null)
                botao.targetGraphic = propria;
        }
    }

    public void ChangeScene()
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void OpenOptions()
    {
        if (optionsMenuPanel == null) return;

        optionsMenuPanel.SetActive(true);
        gameObject.SetActive(false);
    }

    public void OpenBriefing()
    {
        if (briefingPanel == null) return;
        gameObject.SetActive(false);
        briefingPanel.SetActive(true);
        if (briefingFirstButton != null && EventSystem.current != null)
            briefingFirstButton.Select();
    }

    public void OpenMode()
    {
        if (modePanel == null)
        {
            OpenBriefing();
            return;
        }

        gameObject.SetActive(false);
        modePanel.SetActive(true);
        if (modeFirstButton != null && EventSystem.current != null)
            modeFirstButton.Select();
    }

    public void CloseBriefing()
    {
        if (briefingPanel == null) return;
        briefingPanel.SetActive(false);
        gameObject.SetActive(true);
        // Sem isto regressa-se ao menu sem foco: com comando nao ha navegacao.
        if (firstSelectedButton != null && EventSystem.current != null)
            firstSelectedButton.Select();
    }

    public void QuitApplication()
    {
        PlayerPrefs.Save();
        Debug.Log("Quit");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        // Em rede recarregar a cena deixava a ligação e o NetworkManager pendurados.
        if (NetMatch.Ligado)
        {
            RetornoAoMenu.Iniciar("StartMenu");
            return;
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
