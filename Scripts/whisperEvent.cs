using System.Collections;
using UnityEngine;

public class WhisperEvent : MonoBehaviour
{
    [SerializeField] private AudioSource doorSoundEvent;
    [SerializeField] private AudioSource whisperSound;

    private PlayerCntrl playerCntrl;
    private bool eventStarted = false;

    private void Awake()
    {
        playerCntrl = GetComponentInParent<PlayerCntrl>();
    }

    private void Update()
    {
        // Solo inicia el evento una vez cuando se cumpla la condición
        if (!eventStarted && playerCntrl.keyscount == 2)
        {
            eventStarted = true;
            StartCoroutine(StartEvent());
        }
    }

    private IEnumerator StartEvent()
    {
        // Espera 2 segundos antes de iniciar el susurro
        yield return new WaitForSeconds(2.5f);

        // Reproducir susurro
        whisperSound.Play();

        // Esperar hasta que termine el susurro
        yield return new WaitWhile(() => whisperSound.isPlaying);

        // Reproducir sonido de la puerta
        doorSoundEvent.Play();

        // Opcional: esperar a que termine el sonido de la puerta antes de destruir
        yield return new WaitWhile(() => doorSoundEvent.isPlaying);

        // Destruir este componente
        Destroy(this);
    }
}