using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public int coins;


    public int health = 100;

    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;


    private Rigidbody2D rb;
    private bool isGrounded;
    private Animator animator;

    //test
    private SpriteRenderer spriteRenderer;
    public int extraJumpsValue = 1;
    private int extraJumps;


    private AudioSource audioSource;
    public AudioClip jumpClip;
    public AudioClip damageClip;
    public AudioClip collectClip;




    public Image healthImage;    //       ---------------------image------


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();


        extraJumps = extraJumpsValue;
    }

    // Update is called once per frame
    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (isGrounded)
        {
            extraJumps = extraJumpsValue;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Dojump();
            PlaySFX(jumpClip);
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Dojump();
            PlaySFX(jumpClip);
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            Dojump();
            PlaySFX(jumpClip);
        }



        setAnimation(moveInput);

        healthImage.fillAmount = health / 100f;  //  ----------image?-----
    }
    void jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void setAnimation(float moveInput)
    {
        if (isGrounded)
        {
            if (moveInput == 0)
            {
                animator.Play("Player_idle");
            }
            else
            {
                animator.Play("Player_run");
            }
        }
        else
        {
            if (rb.linearVelocityY > 0)
            {
                animator.Play("Player_jump");
            }
            else
            {
                animator.Play("Player_fall");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Damage")
        {
            PlaySFX(damageClip);
            health -= 25;
            jump();
           StartCoroutine(BlinkRed());   //    ------do blink red-------
            Debug.Log("OWWWWIE :(");


            if (health <= 0)
            {
                Die();
                Debug.Log("DEAD");
            }
        }
        else if (collision.gameObject.tag == "Bounce")
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 1.5f);
        }
    }

    private IEnumerator BlinkRed()   // -------------------------blink red---void---------
    {
       spriteRenderer.color = Color.red;
       yield return new WaitForSeconds(0.1f);
      spriteRenderer.color = Color.white;
    }

    private void Dojump()
    {
        if (isGrounded)
        {
            jump();
            Debug.Log("You jumped, yay :D!");
        }
        else if (extraJumps > 0)
        {
            jump();
            extraJumps--;
            Debug.Log("Woah, you're so high :D!");
        }
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    private void selfNarration()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            Debug.Log("Going right!");
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            Debug.Log("Going right!");
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            Debug.Log("Going left!");
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            Debug.Log("Going left!");
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Q");
        }
    }

    public void PlaySFX(AudioClip audioClip, float volume = 1f)
    {
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();
    }
}
