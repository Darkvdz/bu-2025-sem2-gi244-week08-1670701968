using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Jump Settings")]
    public int countjump = 0;
    public float jumpForce = 10f;
    public float gravityMultiplier = 1f;
    
    public bool gameOver = false;

    public ParticleSystem fxDirt;
    public GameObject fxExplosionPrefab;
    
    public Animator animator;
    
    private Rigidbody rb;
    private InputAction jumpAction;
    
    // 5.8 add audio source variable to play crash sound
    private AudioSource audioSource;
    public AudioClip sfxClash;
    public AudioClip sfxJump;

    private bool isOnGround = true;
    
    void Awake()
    {
        animator = GetComponent<Animator>();
        
        rb = GetComponent<Rigidbody>();
        jumpAction = InputSystem.actions.FindAction("Jump");
        
        // 5.8 get audio source component, if not exist, add one
        audioSource = GetComponent<AudioSource>();//pull ma if already have audiosource
        if (audioSource == null)//if not have we will force pull
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics.gravity *= gravityMultiplier;

        animator.SetFloat("Speed_f", 1.0f);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver)
        {
            return;
        }

        if (jumpAction.triggered && countjump < 2)
        {
            rb.AddForce(jumpForce * Vector3.up, ForceMode.Impulse);
            countjump++;
        }
        
        // if (jumpAction.triggered && isOnGround)
        // {
        //     rb.AddForce(jumpForce * Vector3.up, ForceMode.Impulse);
        //     isOnGround = false;
        //     
        //     animator.SetTrigger("Jump_trig");
        //     fxDirt.Stop();
        //     audioSource.PlayOneShot(sfxJump);
        // }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;// jump1
            countjump = 0;// jump2
            fxDirt.Play();
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over!");
            gameOver = true;

            //Animation && Sound
            animator.SetBool("Death_b", true);
            animator.SetInteger("DeathType_int", 1);

            GameObject explosionFx = Instantiate(fxExplosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosionFx, 1.0f);// Destroy fx
            
            audioSource.PlayOneShot(sfxClash);
        }
    }
}
