using StarterAssets;
using UnityEngine;

// Controla la última puerta y el spawn del enemigo final.
public class LastDoor : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject enemy;             // Enemigo final
    [SerializeField] private GameObject player;            // Jugador
    [SerializeField] private GameObject deadLastDoorCol;   // Collider que bloquea al jugador

    [Header("Configuración")]
    [SerializeField] private Vector3 spawnOffset = new Vector3(0.5f, 0f, 0f); // Offset de aparición

    private OpenDoorsystem openDoorSystem;
    private FirstPersonController playerController;
    public bool enemySpawned = false; // Evita que se ejecute más de una vez

    private void Awake()
    {
        // Cachear referencias para evitar llamadas repetidas a GetComponent
        openDoorSystem = GetComponent<OpenDoorsystem>();
        playerController = player.GetComponent<FirstPersonController>();

        if (!playerController)
            Debug.LogError("El jugador no tiene FirstPersonController asignado.");
    }

    private void Update()
    {
        // Solo ejecutar si:
        // 1. El enemigo no ha sido spawneado.
        // 2. El sistema de puertas existe y el jugador está cerca.
        // 3. El jugador presiona 'F'.
        if (!enemySpawned &&
            openDoorSystem != null &&
            openDoorSystem.isPlayerNearby &&
            Input.GetKeyDown(KeyCode.F))
        {
            SpawnEnemy();
        }
    }

    // Spawnea el enemigo final, bloquea al jugador y coloca el collider.
    private void SpawnEnemy()
    {
        // Bloquear movimiento del jugador
        if (playerController)
        {
            playerController.MoveSpeed = 0;
            playerController.SprintSpeed = 0;
        }

        // Activar y colocar el collider
        if (deadLastDoorCol)
        {
            deadLastDoorCol.SetActive(true);
        }

        // Posicionar y activar al enemigo
        if (enemy)
        {
            Debug.LogError("el enemigo a sido movido");
            enemy.transform.position = player.transform.position + spawnOffset;
            enemy.transform.LookAt(player.transform.position);
            enemy.SetActive(true);
        }

        // Marcar como spawneado para no repetir
        enemySpawned = true;
    }
}