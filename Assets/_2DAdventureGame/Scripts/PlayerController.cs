using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.SpriteMask;


public class PlayerController : MonoBehaviour
{
    public InputAction moveAction;
    Rigidbody2D rigidbody2D;
    Vector2 move;
    public int maxHealth = 10;

    public int health
    {
        get
        {
            return currentHealth;
        }
    }

    int currentHealth;
    public float speed = 3.0f;

    public float timeInvincible = 2.0f;

    bool isInvincible;
    float damageCooldown;

    bool isHealInvincible;
    float healCooldown;

    Animator animator;
    Vector2 moveDirection = new Vector2(1,0);

    public GameObject projectilePrefab;
    public InputAction launchAction;

    public InputAction talkAction;

    private NonPlayerCharacter lastNonPlayerCharacter;

    public event Action onTalkedToNPC;

    public AudioSource audioSource;
    public AudioClip shootClip;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()

    {
        //QualitySettings.vSyncCount = 0;
        //Application.targetFrameRate = 10;
        currentHealth = maxHealth;
        
        isInvincible = false;
        isHealInvincible = false;

        
        rigidbody2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        //audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        moveAction.Enable();
        launchAction.Enable();
        talkAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        move = moveAction.ReadValue<Vector2>();

        bool isMoving = move.sqrMagnitude > 0.01f;
        if (isMoving) {

            if (!audioSource.isPlaying) {
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        else
        {
            audioSource.Stop();
        }

        if (!Mathf.Approximately(move.x, 0.0f) || !Mathf.Approximately(move.y, 0.0f))
        {
            moveDirection.Set(move.x, move.y);
            moveDirection.Normalize();

        }

        animator.SetFloat("Look X", moveDirection.x);
        animator.SetFloat("Look Y", moveDirection.y);
        animator.SetFloat("Speed", move.magnitude);

        RaycastHit2D hit = Physics2D.Raycast(rigidbody2D.position + Vector2.up * 0.2f, moveDirection, 1.5f, LayerMask.GetMask("NPC"));
        if (hit.collider != null)
        {
            NonPlayerCharacter npc = hit.collider.GetComponent<NonPlayerCharacter>();
            npc.dialogueBubble.SetActive(true);
            lastNonPlayerCharacter = npc;
            FindFriend();
        }
        else
        {
            if (lastNonPlayerCharacter != null)
            {
                lastNonPlayerCharacter.dialogueBubble.SetActive(false);
                lastNonPlayerCharacter = null;
            }
        }

        if (isInvincible)
            {
                damageCooldown -= Time.deltaTime;

                if (damageCooldown <= 0) isInvincible = false;

        }

        if (isHealInvincible)
            {
                healCooldown -= Time.deltaTime;

                if (healCooldown <= 0) isHealInvincible = false;

        }

        if (launchAction.WasPressedThisFrame())
            {
                Launch();
        }

        
    }

    private void FindFriend()
    {
        if (talkAction.WasPressedThisFrame())
        {
            //UIHandler.instance.DisplayDialogue();
            onTalkedToNPC?.Invoke();
        }
    }

    void FixedUpdate()
    {
            Vector2 position = (Vector2)rigidbody2D.position + move * speed * Time.fixedDeltaTime;

            rigidbody2D.MovePosition(position);
    }

    public void ChangeHealth(int amount, AudioClip soundClip)
    {
        if(amount < 0)
        {
            if (isInvincible)
            {
                return;
            }
            isInvincible = true;
            damageCooldown = timeInvincible;

            PlaySound(soundClip);

            animator.SetTrigger("Hit");
        }
        else{

            if (isHealInvincible)
            {
                return;
            }
            isHealInvincible = true;
            healCooldown = timeInvincible;

            PlaySound(soundClip);
        }

       
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);



        Debug.Log("Trenunti hp: " + currentHealth + "/" + maxHealth);
        UIHandler.instance.SetHealthValue(currentHealth / (float) maxHealth);
    }

    void Launch()
    {
        GameObject projectileObject = Instantiate(projectilePrefab, rigidbody2D.position + Vector2.up * 0.5f, Quaternion.identity);
        ProjectileScript projectile = projectileObject.GetComponent<ProjectileScript>();

        projectile.Launch(moveDirection, 300);

        PlaySound(shootClip);

        animator.SetTrigger("Launch");
    }

    public void PlaySound(AudioClip soundClip)
    {
        audioSource.PlayOneShot(soundClip);
    }
}
