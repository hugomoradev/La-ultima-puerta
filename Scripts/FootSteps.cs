using UnityEngine;

public class Footsteps : MonoBehaviour
{
    public AudioSource audioSource;      // El componente AudioSource en tu personaje
    public AudioClip[] footstepClips;    // Arrastra aquí tus sonidos de pasos
    public float stepInterval = 0.5f;    // Tiempo entre pasos
    public float initialDelay = 0.3f;    // Retraso antes del primer paso

    private float stepTimer;
    private bool wasMoving;

    void Update()
    {
        bool isMoving = Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0;

        if (isMoving)
        {
            // Si acaba de empezar a moverse -> aplicar retraso inicial
            if (!wasMoving)
            {
                stepTimer = initialDelay;
                wasMoving = true;
            }

            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                PlayFootstep();
                stepTimer = stepInterval; // después del primero, usar el intervalo normal
            }
        }
        else
        {
            // Si se detuvo -> resetear
            stepTimer = 0f;
            wasMoving = false;
        }
    }

    void PlayFootstep()
    {
        if (footstepClips.Length == 0) return;

        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        audioSource.PlayOneShot(clip);
    }
}