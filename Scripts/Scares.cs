using StarterAssets;
using UnityEngine;

public class Scares : MonoBehaviour
{
    [Header("Scare 1")]
    [SerializeField] private AudioSource stepSound;

    [Header("Scare 2")]
    [SerializeField] private GameObject firstCol;
    [SerializeField] private GameObject scareCollider;
    [SerializeField] private Animator animEnemy;
    [SerializeField] private AudioSource gameOverSound;
    [SerializeField] private float smoothSpeed = 2f;
    [SerializeField] private float rotationSpeed = 5f;

    [SerializeField] private GameObject tvSignal;

    private FirstPersonController firstPersonController;
    private PlayerCntrl playerCntrl;
    private bool gameOver;
    private int loopKeyscount;

    private void Awake()
    {
        firstPersonController = GetComponent<FirstPersonController>();
        playerCntrl = GetComponent<PlayerCntrl>();
    }

    private void Update()
    {
        if (gameOver)
            HandleGameOver();
        else
            CheckDisappearCondition();
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "Scare 1":
                stepSound.Play();
                DisableAndDestroy(other.gameObject);
                break;

            case "Scare 2":
                animEnemy.SetBool("GameOver", true);
                gameOverSound.Play();
                DisableAndDestroy(other.gameObject);
                gameOver = true;
                break;
        }
    }

    private void HandleGameOver()
    {
        firstPersonController.enabled = false;

        // Rotar hacia el enemigo
        Vector3 direction = animEnemy.transform.position - transform.position;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Movimiento según llaves
        Vector3 targetPosOffset = playerCntrl.keyscount > 2 ? -Vector3.forward : Vector3.forward;
        animEnemy.transform.position = Vector3.Lerp(
            animEnemy.transform.position,
            transform.position + targetPosOffset,
            smoothSpeed * Time.deltaTime
        );
    }

    private void CheckDisappearCondition()
    {
        if (playerCntrl.keyscount == 3 && loopKeyscount < 1)
        {
            animEnemy.gameObject.SetActive(false);
            firstCol.SetActive(false);
            tvSignal.SetActive(true);
            loopKeyscount++;
        }

        if (playerCntrl.keyscount == 5 && loopKeyscount < 2)
        {
            animEnemy.transform.position = new Vector3(-2.114f, 0.03f, 45f);
            scareCollider.transform.position = new Vector3(
                scareCollider.transform.position.x,
                scareCollider.transform.position.y,
                49f
            );
            loopKeyscount++;
        }
    }

    private void DisableAndDestroy(GameObject obj)
    {
        var collider = obj.GetComponent<Collider>();
        if (collider) collider.enabled = false;
        Destroy(obj, 8f);
    }
}