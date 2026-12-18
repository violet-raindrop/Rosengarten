using UnityEngine;
using UnityEngine.InputSystem.Processors;
using UnityEngine.Rendering;

public class Enemy : MonoBehaviour
{
    // Counter
    public EnemyCounter counter;
    bool countedDown;

    // Stats for combat
    public int maxHP = 30;
    public int HP;
    public int ATK = 1;
    public int DEF = 0;

    // Timer for getting hurt
    public int hurtAnimDuration = 5;
    private int hurtTimer;

    // animation flags
    private bool isHurt;
    private bool isDead;

    // Movement and AI
    public float moveScalar = 45.0f;
    public Animator anim;
    Rigidbody2D rigidbody;
    Vector2 moveDirection;
    Vector2 targetDistance;
    public PlayerController target;

    // dashing AI
    public float detectionRadius = 5.0f;
    bool dashReady;
    public int dashCooldown = 75;
    int dashTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // initializations
    void Start()
    {
        isHurt = false;
        isDead = false;
        countedDown = false;
        hurtTimer = hurtAnimDuration;
        dashTimer = dashCooldown;
        
        HP = maxHP;
        rigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // Getting velocity for animations
        moveDirection = new Vector2(rigidbody.linearVelocityX, rigidbody.linearVelocityY).normalized;

        // Animation
        anim.SetFloat("x", moveDirection.x);
        anim.SetFloat("y", moveDirection.y);
        anim.SetBool("isHurt", isHurt);
        anim.SetBool("isDead", isDead);
    }

    void FixedUpdate()
    {
        // timer for hurt animation
        if (isHurt)
        {
            if (HP <= 0) Die();
            if (hurtTimer <= 0)
            {
                hurtTimer = hurtAnimDuration;
                isHurt = false;
            }
            else
                --hurtTimer;
        }

        // distance to target (player)
        targetDistance = new Vector2(
            target.focusedPlayer.transform.position.x - transform.position.x,
            target.focusedPlayer.transform.position.y - transform.position.y
            );

        // if the target is within the detection radius, approach it
        if (targetDistance.magnitude <= detectionRadius && HP > 0)
            rigidbody.AddForce(moveScalar * (targetDistance.normalized));

        // dash timer
        if (!dashReady)
        {
            --dashTimer;
            if (dashTimer <= 0)
            {
                dashReady = true;
                dashTimer = dashCooldown;
            }
        }

        // if dash is ready and target is close enough, attack with a dash
        if (targetDistance.magnitude <= (detectionRadius / 2) && dashReady && HP > 0)
        {
            rigidbody.AddForce(900 * moveScalar * (targetDistance.normalized));
            dashReady = false;
        }
    }
    
    // function that calculates damange intake, then animates it as it sees fit
    public void TakeDamage(int ATK)
    {
        if (ATK > DEF)
            HP = HP - (ATK - DEF);

        isHurt = true;
        hurtTimer = hurtAnimDuration;
    }

    // hurt player if player enters this collision box
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            // do damage here
            collision.gameObject.GetComponent<Player>().SetHealth(-ATK);
        }
    }

    // call this function when hp == 0. dies and is destroyed
    //      plays sound clip and counts down on the enemy counter
    private void Die()
    {
        if (HP > 0) return;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        if (!countedDown)
        {
            if (counter != null) counter.decrementCounter();
            countedDown = true;
            SFXManager.Play("slimeDie", transform);
            Destroy(gameObject, 2);
        }
        isDead = true;
        isHurt = false;
    }
}
