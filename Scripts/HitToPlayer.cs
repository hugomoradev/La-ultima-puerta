using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class HitToPlayer : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject gameOverScreen; // Pantalla de Game Over normal
    [SerializeField] private GameObject finalUI;        // Pantalla final si es el último enemigo

    [Header("Referencias")]
    [SerializeField] private LastDoor lastDoor;         // Para saber si es el enemigo final
    [SerializeField] private Animator animEnemy;        // Animator del enemigo
    [SerializeField] private AudioSource hitSound;      // Sonido de golpe
    [SerializeField] private GameObject finalSong;      // Sonido de golpe

    [Header("Tiempos")]
    [SerializeField] private float restartDelay = 1f;   // Tiempo antes de reiniciar la partida
    [SerializeField] private float finalUIDelay = 4f;   // Tiempo que se muestra la pantalla final

    private Collider triggerCollider;

    private void Awake()
    {
        // Cachear el collider para no llamar GetComponent en cada trigger
        triggerCollider = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Mostrar pantalla de Game Over
        gameOverScreen.SetActive(true);

        // Reproducir sonido de golpe
        if (hitSound) hitSound.Play();

        // Cambiar estado de animación del enemigo
        if (animEnemy) animEnemy.SetBool("GameOver", false);

        // Desactivar el collider para que no se vuelva a activar
        if (triggerCollider) triggerCollider.enabled = false;

        // Iniciar secuencia de finalización
        StartCoroutine(RestartAfterDelay());
    }

    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(restartDelay);

        // Si el enemigo que nos golpeó es el del último evento
        if (lastDoor != null && lastDoor.enemySpawned)
        {
            // Mostrar pantalla final, poner musica y salir del juego
            finalSong.SetActive(true);
            finalUI.SetActive(true);
            yield return new WaitForSeconds(finalUIDelay);
            Application.Quit();
        }
        else
        {
            // Reiniciar la escena actual
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}