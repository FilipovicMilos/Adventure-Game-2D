using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    public float speed = 2.0f;
    Rigidbody2D rigidbody2D;
    public bool vertical;
    public float changeTime = 3.0f;
    float timer;
    int direction = 1;

    Animator animator;

    bool broken = true;

    public bool isBroken 
    { 
        get 
        { 
            return broken; 
        } 
    }

    public ParticleSystem smoke;

    public AudioSource audioWalkSource;
    public AudioSource audioFixSource;
    public AudioClip damageClip;
    public AudioClip fixClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        timer = changeTime;
        //audioWalkSource = GetComponent<AudioSource>();
        //audioFixSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        

        timer -= Time.deltaTime;

        if(timer < 0)
        {
            direction = -direction;
            timer = changeTime;
        }
    }

    void FixedUpdate()
    {
        if (!broken)
        {
            return;
        }

        Vector2 position = rigidbody2D.position;

        if (vertical) {
            position.y += speed * Time.fixedDeltaTime * direction;

            animator.SetFloat("Move X", 0f);
            animator.SetFloat("Move Y", direction);
        }
        else {
            position.x += speed * Time.fixedDeltaTime * direction;

            animator.SetFloat("Move X", direction);
            animator.SetFloat("Move Y", 0f);
        }

        rigidbody2D.MovePosition(position);

    }

    void OnTriggerEnter2D(Collider2D objekat)
    {
        PlayerController player = objekat.gameObject.GetComponent<PlayerController>();

        if(player != null)
        {
            player.ChangeHealth(-1, damageClip);
        }

    }

    public void Fix() {

        broken = false;
        rigidbody2D.simulated = false;
        animator.SetTrigger("Fixed");
        audioFixSource.PlayOneShot(fixClip);
        audioWalkSource.mute = true;
        smoke.Stop();
    }


}
