using UnityEngine;

public class YetiCollider : MonoBehaviour
{
    // Variables and Classes
    public Animator animator;
    public float speed = 8f;

    public GameObject skier;
    public Transform skierCamera;
    private PlayerControls playerControls;

    public AudioClip roar;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
        {
            // Detach camera from skier
            skierCamera.parent = null;
            
            // Rotate skier 90 degrees
            skier.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            // Reposition skier above the yeti
            skier.transform.position = new Vector2(this.transform.position.x, this.transform.position.y + 1);

            // Stop skier movement on collision
            playerControls.inputEnabled = false;

            // Play roar sound effect if it is not already currently playing
            if (audioSource.isPlaying == false)
            {
                audioSource.PlayOneShot(roar);
            }
        }
    }
}
