using UnityEngine;

public class Bird : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip flapSFX;       
    public AudioClip collideSFX;    
    private AudioSource audioSource;

    public float flapForce = 6f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogError("Bird is missing an AudioSource component!");
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * flapForce, ForceMode2D.Impulse);

            if (flapSFX != null && audioSource != null)
            {
                audioSource.PlayOneShot(flapSFX);
            }

        }
    }
    void OnCollisionEnter2D(Collision2D col)
    {
        if (collideSFX != null && audioSource != null)
        {
            audioSource.PlayOneShot(collideSFX);
        }

        GameManager.I.GameOver();
    }
}