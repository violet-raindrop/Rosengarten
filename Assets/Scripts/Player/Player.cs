using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{

    public bool isControlled = false;
    public bool isDead = false;
    public PlayerController controller;

    // Player stats
    public int maxHP = 3;
    public Health healthBar;
    public int HP;
    public int ATK = 5;
    public int DEF = 0;
    public int magazine = 12;
    public int ammo;

    // Sounds
    public AudioClip dashSound;
    public AudioClip meleeSound;
    public AudioClip hurtSound;
    public AudioClip swapSound;

    // Slash stuff
    public int slashCooldown = 30;
    int slashTimer;
    bool canSlash;
    public GameObject meleeSlashOne;

    // Movement (magnitude of forces)
    public float moveScalar = 45.0f;
    public float dashScalar = 3500.0f;
    public float maxSpeed = 10f;
    public float deceleration = 0.3f;
    private Vector2 moveDirection;
    private Vector2 meleeDirection;
    public Rigidbody2D rigidbody;


    // Animator
    public Animator anim;

    // Pins
    public Pin[] pins;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isControlled = controller.getFocusedPlayer() == this;
        meleeDirection = moveDirection = controller.getMoveDirection();

        canSlash = true;
        slashTimer = slashCooldown;

        HP = maxHP;
        healthBar.SetMaxHealth(maxHP);
        healthBar.SetHealth(HP);

        rigidbody = GetComponent<Rigidbody2D>();

        ammo = magazine;
    }

    // Update is called once per frame
    void Update()
    {
        isControlled = controller.getFocusedPlayer() == this;
        if (isControlled) moveDirection = controller.getMoveDirection();
            else moveDirection = rigidbody.linearVelocity;

        isDead = HP <= 0;
    }

    void FixedUpdate ()
    {
        // slash timer
        if (slashTimer <= 0)
        {
            slashTimer = slashCooldown;
            canSlash = true;
        } else if (slashTimer < slashCooldown)
        {
            --slashTimer;
        }

        Move();
        Animate();
    }

    public void Move()
    {
        // Movement
        if (moveDirection.x != 0 || moveDirection.y != 0 && isControlled)
        {
            meleeDirection = moveDirection;

            // Physics-based movement where player accelerates to a max speed.
            // You might be able to tell I might enjoy Valve games
            if (rigidbody.linearVelocity.magnitude < maxSpeed)
                rigidbody.AddForce(moveDirection * moveScalar);

        } else
        {
            rigidbody.linearVelocity.Set(rigidbody.linearVelocityX * deceleration, rigidbody.linearVelocityY * deceleration);
        }
    }

    public void Dash()
    {
        rigidbody.AddForce(new Vector2(
            moveDirection.x * dashScalar,
            moveDirection.y * dashScalar)
        );
        SFXManager.instance.PlaySFXClip(dashSound, transform, 1f);
    }

    // For animation
    void Animate()
    {
        if (isControlled)
        {
            anim.SetFloat("x", moveDirection.x);
            anim.SetFloat("y", moveDirection.y);
            anim.SetBool("isMoving", (moveDirection.x != 0) || (moveDirection.y != 0));
        } else
        {
            if (rigidbody.linearVelocity.magnitude > 1f)
            {
                anim.SetFloat("x", moveDirection.x);
                anim.SetFloat("y", moveDirection.y);
                anim.SetBool("isMoving", true);
            } else
            {
                anim.SetFloat("x", 0);
                anim.SetFloat("y", 0);
                anim.SetBool("isMoving", false);
            }
        }
        anim.SetBool("isDead", isDead);
    }


    // heal and damage
    public void SetHealth(int healthChange)
    {
        if (healthChange < 0)
        {
            if (controller.hpLossFrames != controller.hpLossTimer || !isControlled || isDead)
            {
                return;
            }
            else
            {
                --controller.hpLossTimer;
                SFXManager.instance.PlaySFXClip(hurtSound, transform, 1f);

                if (DEF >= healthChange)
                    HP += -1;
                else 
                    HP += (healthChange + DEF);

                if (HP <= 0)
                {
                    Die();
                }
            }
        }
        else {
            HP += healthChange;
        }

        HP = Mathf.Clamp(HP, 0, maxHP);
        healthBar.SetHealth(HP);
        isDead = !(HP > 0);
    }

    public void Heal(int healAmount)
    {
        if (healAmount > 0) SetHealth(healAmount);
    }

    public void TakeDamage(int dmg)
    {
        if (dmg < 0) SetHealth(dmg);
    }

    // keep players close to each other
    public void Follow(Player targetChar)
    {
        if (isControlled || isDead || !canSlash) return;

        Vector2 distance = targetChar.transform.position - transform.position;

        if (distance.magnitude >= controller.maxPlayerDistance)
        {
            if (rigidbody.linearVelocity.magnitude < maxSpeed)
            {
                rigidbody.linearVelocity = distance.normalized * 2 * (distance.magnitude / controller.maxPlayerDistance);
            }
        } else
        {
            rigidbody.linearVelocity *= Mathf.Clamp(deceleration - 0.25f, 0, deceleration);
        }
    }


    // instantiating a hurtbox (melee slash)
    public void meleeOneSlash()
    {
        if (!canSlash) return;
        if (slashTimer >= slashCooldown)
            --slashTimer;
        else
            return;

        SFXManager.instance.PlaySFXClip(meleeSound, transform, 1f);

        float angle = Vector2.SignedAngle(new Vector2(1, 0), meleeDirection.normalized);
        GameObject v = Instantiate(meleeSlashOne, transform.position, transform.rotation, transform);
        v.GetComponent<MeleeAttack>().SetDamage(ATK * 3);
        v.transform.Rotate(0, 0, angle);
        rigidbody.linearVelocity *= 0.5f;
    }

    public void meleeTwoSlash()
    {
        if (!canSlash || isDead || controller.getFocusedEnemy() == null) return;
        if (slashTimer >= slashCooldown)
            --slashTimer;
        else
            return;

        SFXManager.instance.PlaySFXClip(meleeSound, transform, 1f);

        Vector2 distance = controller.getFocusedEnemy().transform.position - transform.position;
        if (distance.magnitude > controller.maxEnemyRadius)
            transform.Translate((distance.magnitude - controller.maxEnemyRadius) * distance.normalized);
        float angle = Vector2.SignedAngle(new Vector2(1, 0), distance);
        GameObject v = Instantiate(meleeSlashOne, transform.position, transform.rotation, transform);
        v.transform.Rotate(0, 0, angle);
        v.GetComponent<MeleeAttack>().SetDamage((ATK * 3) / 2);
        rigidbody.AddForce(distance.normalized * dashScalar);
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        rigidbody.linearVelocity = Vector2.zero;
    }
}
