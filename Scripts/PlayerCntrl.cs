using UnityEngine;

public class PlayerCntrl : MonoBehaviour
{
    [Header("Objetos de juego")]
    [SerializeField] private GameObject flashlight;       // Linterna del jugador
    [SerializeField] private GameObject cameraObj;         // Cámara usada para el raycast
    [SerializeField] private GameObject enemy;            // Enemigo principal
    [SerializeField] private GameObject scareCollider;    // Collider para sustos
    [SerializeField] private GameObject BackgroundSoundGO;    // Musica de fondo

    [Header("Raycast")]
    [SerializeField] private float rayDistance = 5f;      // Alcance de interacción
    [SerializeField] private Vector3 offset;              // Offset desde el jugador para lanzar el rayo

    [Header("Progreso del jugador")]
    public int keyscount;                                 // Número de llaves recolectadas

    [Header("UI")]
    [SerializeField] private GameObject avisoPuerta;
    [SerializeField] private GameObject avisoLinterna;
    [SerializeField] private GameObject avisoLlaves;
    [SerializeField] private GameObject avisoMusica;
    [SerializeField] private GameObject avisoTv;
    [SerializeField] private GameObject avisoLlaveInsuficientes;

    [Header("Audio")]
    [SerializeField] private AudioSource lightOnSound;

    // Colores de la iluminación de las llaves
    private readonly Color keySelectColor = new Color(60f / 255f, 60f / 255f, 60f / 255f);
    private readonly Color keyUnselectColor = Color.black;

    // Referencias internas
    private GameObject currentKey;
    private Renderer currentKeyRenderer;
    private AudioSource currentKeySound;

    private GameObject currentDoor;
    private OpenDoorsystem currentDoorSystem;

    private void Update()
    {
        HandleFlashlight(); // Manejo de la linterna
        DetectObjects();    // Detectar objetos con raycast
    }

    // Detecta los objetos frente al jugador y delega en el manejador correspondiente.
    private void DetectObjects()
    {
        Ray ray = new Ray(transform.position + offset, cameraObj.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            GameObject detected = hit.collider.gameObject;

            if (detected.CompareTag("Key"))
            {
                HandleKeyDetection(detected);
                return;
            }

            if (detected.CompareTag("Door"))
            {
                HandleDoorDetection(detected);
                return;
            }

            if (detected.CompareTag("DeadLastDoor"))
            {
                HandleEnemyDetection();
                return;
            }

            if (detected.name == "gramophone (1)")
            {
                HandleGramophoneDetection(detected);
                return;
            }

            if (detected.name == "tv no signal")
            {
                HandleTvDetection(detected);
                return;
            }
        }

        // Si no se detecta nada, restaurar estados
        RestoreKeyEmission();
        RestoreDoorValues();
        avisoMusica.SetActive(false);
    }

    // Maneja la detección e interacción con una llave.
    private void HandleKeyDetection(GameObject key)
    {
        if (currentKey != key)
        {
            RestoreKeyEmission();

            currentKey = key;
            currentKeyRenderer = key.GetComponent<Renderer>();
            currentKeySound = key.GetComponentInParent<AudioSource>();

            if (currentKeyRenderer)
            {
                avisoLlaves.SetActive(true);
                Material mat = currentKeyRenderer.material;
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", keySelectColor);
            }
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            keyscount++;
            currentKeySound?.Play();
            RestoreKeyEmission();
            Destroy(key);
        }
    }

    //Maneja la detección e interacción con una puerta.
    private void HandleDoorDetection(GameObject door)
    {
        if (currentDoor != door)
        {
            RestoreDoorValues();

            currentDoor = door;
            currentDoorSystem = door.GetComponent<OpenDoorsystem>();

            if (currentDoorSystem)
            {
                currentDoorSystem.keysCount = keyscount;
                currentDoorSystem.avisoLlaveInsuficientes = avisoLlaveInsuficientes;
                currentDoorSystem.isPlayerNearby = true;
                avisoPuerta.SetActive(true);
            }
        }
    }

    // Maneja la detección e interacción con el gramófono.
    private void HandleGramophoneDetection(GameObject gramophone)
    {
        var audio = gramophone.GetComponent<AudioSource>();

        if (audio.isPlaying)
            avisoMusica.SetActive(true);

        if (Input.GetKeyDown(KeyCode.F))
        {
            audio.Stop();
            avisoMusica.SetActive(false);

            // Coloca y activa al enemigo
            enemy.transform.position = new Vector3(-2.114f, 0.03f, 34.718f);
            enemy.transform.LookAt(transform.position);
            enemy.SetActive(true);

            scareCollider.SetActive(true);
        }
    }

    // Maneja la detección e interacción con el gramófono.
    private void HandleTvDetection(GameObject tv)
    {
        avisoTv.SetActive(true);

        if (Input.GetKeyDown(KeyCode.F))
        {
            tv.SetActive(false);
            avisoTv.SetActive(false);
            BackgroundSoundGO.SetActive(false);
        }
    }

    // Maneja la detección e interacción con el último enemigo.
    private void HandleEnemyDetection()
    {
        if (enemy.TryGetComponent(out Animator animator))
        {
            animator.SetBool("Attack", true);   //activa la animacion de atacar
        }
    }

    // Restaura la emisión de la última llave detectada.
    private void RestoreKeyEmission()
    {
        if (currentKeyRenderer)
        {
            avisoLlaves.SetActive(false);
            currentKeyRenderer.material.SetColor("_EmissionColor", keyUnselectColor);
        }
        currentKey = null;
        currentKeyRenderer = null;
        currentKeySound = null;
    }

    // Restaura los valores de la última puerta detectada.
    private void RestoreDoorValues()
    {
        if (currentDoorSystem)
        {
            currentDoorSystem.isPlayerNearby = false;
            avisoPuerta.SetActive(false);
            avisoLlaveInsuficientes.SetActive(false);
        }
        currentDoor = null;
        currentDoorSystem = null;
    }

    // Maneja el encendido/apagado de la linterna.
    private void HandleFlashlight()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            lightOnSound?.Play();
            flashlight.SetActive(!flashlight.activeSelf);

            if (avisoLinterna)
            {
                avisoLinterna.SetActive(false);
                Destroy(avisoLinterna);
            }
        }
    }
}