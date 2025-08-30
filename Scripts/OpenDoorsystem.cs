using UnityEngine;

/// <summary>
/// Sistema de apertura de puertas basado en llaves.
/// Permite abrir la puerta si el jugador tiene suficientes llaves.
/// </summary>
public class OpenDoorsystem : MonoBehaviour
{
    [Header("Configuración de la puerta")]
    [SerializeField] private float openAngle = 90f;                  // Ángulo de apertura de la puerta
    [SerializeField] private float speed = 2f;                       // Velocidad de apertura
    [SerializeField] private int needKeys = 1;                       // Llaves necesarias para abrir
    [SerializeField] public GameObject avisoLlaveInsuficientes;     // Aviso en UI cuando no hay llaves suficientes

    [Header("Audio")]
    [SerializeField] private AudioSource openSound;                  // Sonido al abrir
    [SerializeField] private AudioSource blockSound;                 // Sonido al intentar abrir sin llaves

    [Header("Estado")]
    [HideInInspector] public int keysCount;                          // Llaves que tiene el jugador
    [HideInInspector] public bool isPlayerNearby;                    // Indica si el jugador está cerca de la puerta

    private bool isOpening = false;      // Indica si la puerta está en proceso de apertura
    private bool hasPlayedSound = false; // Controla si el sonido de apertura ya se ha reproducido
    private Quaternion targetRotation;   // Rotación objetivo de la puerta

    private void Start()
    {
        // Calculamos la rotación objetivo desde el ángulo actual + ángulo de apertura
        targetRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0, openAngle, 0));
    }

    private void Update()
    {
        // Si el jugador está cerca, presiona F y la puerta no se está abriendo
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.F) && !isOpening)
        {
            TryOpenDoor();
        }

        // Si la puerta se está abriendo, rotarla hacia el ángulo objetivo
        if (isOpening)
        {
            RotateDoor();
        }
    }

    // Intenta abrir la puerta verificando si el jugador tiene suficientes llaves.
    private void TryOpenDoor()
    {
        if (keysCount >= needKeys)
        {
            isOpening = true;
        }
        else
        {
            // Mostrar aviso de llaves insuficientes y reproducir sonido de bloqueo
            if (avisoLlaveInsuficientes) avisoLlaveInsuficientes.SetActive(true);
            if (blockSound) blockSound.Play();
        }
    }

    // Realiza la animación de apertura de la puerta.
    private void RotateDoor()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * speed);

        // Reproducir sonido de apertura solo una vez
        if (!hasPlayedSound && openSound)
        {
            openSound.Play();
            hasPlayedSound = true;
        }
    }
}