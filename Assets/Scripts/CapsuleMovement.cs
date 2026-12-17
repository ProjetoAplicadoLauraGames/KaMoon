using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Move a cápsula com WASD (ou setas) e impede que ela atravesse / caia
/// por baixo do terreno plano. Inclui mouse look (FPS) com a câmara filha do Player.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class CapsuleMovement : MonoBehaviour
{
    [Header("Movimento")]
    [Tooltip("Se ativo, usa as setas do teclado em vez de WASD.")]
    [SerializeField] private bool useArrowKeys = false;
    [SerializeField] private float moveSpeed = 6f;

    [Header("Comando")]
    [Tooltip("Se ativo, usa o gamepad (leftStick para mover). Em rede o jogador local usa sempre teclado e comando em simultâneo; fora de rede mantém-se o esquema do prefab. Faz fallback para teclado se não houver comando.")]
    [SerializeField] private bool useGamepad = false;
    [SerializeField] private float gamepadSensitivity = 2.2f;
    [SerializeField] private float stickDeadzone = 0.15f;

    [Header("Mouse Look")]
    [Tooltip("Desativar na cápsula que é movida apenas pelas setas.")]
    [SerializeField] private bool mouseLook = true;
    [SerializeField] private float mouseSensitivity = 0.8f;
    [SerializeField] private float minPitch = -85f;
    [SerializeField] private float maxPitch = 85f;
    [SerializeField] private bool lockCursor = true;

    [Header("Chão")]
    [Tooltip("Transform do terreno plano. Se vazio, é procurado automaticamente um objeto chamado \"Ground\".")]
    [SerializeField] private Transform ground;
    [Tooltip("Distância extra que a cápsula pode descer antes de ser corrigida (evita atravessar o chão).")]
    [SerializeField] private float groundTolerance = 0.35f;
    [SerializeField] private bool preventFallingThrough = true;

    [Header("Animação")]
    [Tooltip("Animator no modelo. Se vazio, procura nos filhos.")]
    [SerializeField] private Animator animator;
    [Tooltip("Nome do parâmetro float de velocidade no Animator.")]
    [SerializeField] private string speedParam = "Speed";
    
    [Header("Sound]")]
    [SerializeField] private AudioSource audioSource;

    private Rigidbody rb;
    private Collider bodyCollider;
    private Collider groundCollider;
    private Vector3 moveInput;

    private Camera playerCamera;
    private float pitch = 0f;

    public float MouseSensitivity
    {
        get => mouseSensitivity;
        set => mouseSensitivity = value;
    }

    public float GamepadSensitivity
    {
        get => gamepadSensitivity;
        set => gamepadSensitivity = value;
    }

    // Em rede o jogador local (sala 1 ou 2) aceita teclado e comando em
    // simultaneo; o avatar remoto e desligado pelo NetMatch. Fora de rede
    // mantem-se o esquema de cada prefab (P1 teclado, P2 comando/setas).
    private bool EmPartida => NetMatch.EmPartida;
    private bool AceitaComando => useGamepad || EmPartida;
    private bool AceitaRato => mouseLook || EmPartida;

    private void Awake()
    {
        mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", mouseSensitivity);
        gamepadSensitivity = PlayerPrefs.GetFloat("GamepadSensitivity", gamepadSensitivity);

        rb = GetComponent<Rigidbody>();
        bodyCollider = GetComponent<Collider>();

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        if (ground == null)
        {
            GameObject found = GameObject.Find("Ground");
            if (found != null)
                ground = found.transform;
        }

        // Câmara é filha do Player
        playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera == null)
            playerCamera = Camera.main;

        // Animator está no modelo (filho do Player)
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        AplicarCursor();
    }

    public void AplicarCursor()
    {
        // Em jogo o cursor fica bloqueado tambem para quem joga so com comando;
        // a pausa e os menus libertam-no (PauseMenu).
        if (lockCursor && (AceitaRato || EmPartida))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void Update()
    {
        ReadInput();
        if (!PauseMenu.EmPausa && !PauseMenu.HaModalAberto)
            HandleMouseLook();
    }

    private void FixedUpdate()
    {
        Vector3 direction = CameraRelativeDirection(moveInput);

        Vector3 velocity = rb.linearVelocity;
        velocity.x = direction.x * moveSpeed;
        velocity.z = direction.z * moveSpeed;
        rb.linearVelocity = velocity;

        if (animator != null)
            animator.SetFloat(speedParam, new Vector2(velocity.x, velocity.z).magnitude);

        if (preventFallingThrough)
            KeepAboveGround();
    }

    private void ReadInput()
    {
        moveInput = Vector3.zero;

        // Comando primeiro, mas so conta acima da deadzone; sem input do
        // stick, o teclado continua a funcionar (permite testar sem comando).
        if (AceitaComando)
        {
            Gamepad gamepad = Gamepad.current;
            if (gamepad != null)
            {
                Vector2 stick = gamepad.leftStick.ReadValue();
                if (stick.magnitude > stickDeadzone)
                {
                    moveInput = new Vector3(stick.x, 0f, stick.y);
                    moveInput = Vector3.ClampMagnitude(moveInput, 1f);
                    return;
                }
            }
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        // Em rede o fallback de teclado e o WASD nas duas salas; as setas
        // so se mantem no esquema local do P2.
        if (useArrowKeys && !EmPartida)
        {
            moveInput.z = (keyboard.upArrowKey.isPressed ? 1f : 0f) + (keyboard.downArrowKey.isPressed ? -1f : 0f);
            moveInput.x = (keyboard.rightArrowKey.isPressed ? 1f : 0f) + (keyboard.leftArrowKey.isPressed ? -1f : 0f);
        }
        else
        {
            moveInput.z = (keyboard.wKey.isPressed ? 1f : 0f) + (keyboard.sKey.isPressed ? -1f : 0f);
            moveInput.x = (keyboard.dKey.isPressed ? 1f : 0f) + (keyboard.aKey.isPressed ? -1f : 0f);
        }

        moveInput = Vector3.ClampMagnitude(moveInput, 1f);
    }

    private void HandleMouseLook()
    {
        if (playerCamera == null)
            return;

        // Comando: rightStick controla yaw/pitch e tem prioridade sobre o rato.
        if (AceitaComando)
        {
            Gamepad gamepad = Gamepad.current;
            if (gamepad != null)
            {
                Vector2 look = gamepad.rightStick.ReadValue();
                if (look.magnitude > stickDeadzone)
                {
                    float yawPad = look.x * gamepadSensitivity;
                    transform.Rotate(0f, yawPad, 0f);

                    pitch -= look.y * gamepadSensitivity;
                    pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
                    playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
                    return;
                }
            }

            // Sem input do stick, cai para o rato de quem tem rato ativo.
            if (!AceitaRato)
                return;
        }

        if (!AceitaRato)
            return;

        Mouse mouse = Mouse.current;
        // Com o cursor desbloqueado (pausa/menus) o rato nao pode rodar a camara.
        if (mouse == null || Cursor.lockState != CursorLockMode.Locked)
            return;

        Vector2 mouseDelta = mouse.delta.ReadValue();

        // Yaw: roda o Player (e a câmara junto) no eixo Y
        float yaw = mouseDelta.x * mouseSensitivity;
        transform.Rotate(0f, yaw, 0f);

        // Pitch: roda apenas a câmara localmente no eixo X
        pitch -= mouseDelta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    /// <summary>Moves relative to camera forward/right axes.</summary>
    private Vector3 CameraRelativeDirection(Vector3 input)
    {
        if (input.sqrMagnitude < 0.0001f)
            return Vector3.zero;

        Camera cam = playerCamera != null ? playerCamera : Camera.main;
        if (cam == null)
            return input;

        Vector3 forward = cam.transform.forward;
        Vector3 right = cam.transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        return Vector3.ClampMagnitude(forward * input.z + right * input.x, 1f);
    }

    /// <summary>
    /// Rede de segurança: se a cápsula chegar a entrar por baixo do topo do
    /// terreno (túnel de colisão a alta velocidade), é empurrada de volta
    /// para cima e a velocidade descendente é anulada.
    /// </summary>
    private void KeepAboveGround()
    {
        float halfHeight = bodyCollider != null ? bodyCollider.bounds.extents.y : 1f;

        float? floorY = FloorHeightBelow(halfHeight);
        if (!floorY.HasValue)
            return;

        float feetY = transform.position.y - halfHeight;
        float floor = floorY.Value;

        if (feetY >= floor - 0.001f)
            return;

        Vector3 position = transform.position;
        position.y = floor + halfHeight;
        transform.position = position;

        Vector3 velocity = rb.linearVelocity;
        if (velocity.y < 0f)
            velocity.y = 0f;
        rb.linearVelocity = velocity;
    }

    private float? FloorHeightBelow(float halfHeight)
    {
        float probeDistance = halfHeight + groundTolerance;

        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit,
                            probeDistance, ~0, QueryTriggerInteraction.Ignore))
            return hit.point.y;

        if (ground == null)
            return null;

        if (groundCollider == null)
            groundCollider = ground.GetComponent<Collider>();

        if (groundCollider == null)
            return ground.position.y;

        Bounds bounds = groundCollider.bounds;
        Vector3 pos = transform.position;
        Vector3 flatPosition = new Vector3(pos.x, bounds.center.y, pos.z);

        return bounds.Contains(flatPosition) ? bounds.max.y : (float?)null;
    }
}
