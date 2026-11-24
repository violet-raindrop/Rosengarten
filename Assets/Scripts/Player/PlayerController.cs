using NUnit.Framework;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using UnityEngine.Assertions;
using Unity.Mathematics;
using System.Security.Cryptography;
using NUnit.Framework.Internal;

public class PlayerController : MonoBehaviour
{
    // Players
    public Player playerChar1;
    public Player playerChar2;
    [HideInInspector] public bool onFirstPlayer = true;
    [HideInInspector] public bool canSwap = true;
    public Player focusedPlayer;
    public Camera camera;
    private CameraFollow cameraFollow;
    public float maxPlayerDistance = 3f;
    public float maxEnemyRadius = 4f;
    [HideInInspector] public List<GameObject> player1Pins;
    [HideInInspector] public List<GameObject> player2Pins;

    // Inputs
    public InputAction swapAction;
    public InputAction moveAction;
    public InputAction aimGunAction;
    public InputAction scratchAction;
    public InputAction pinAction;

    // Cooldown for dash
    public float dashTimer = 45f / 60f;
    private bool canDash;

    // movement vector
    Vector2 moveDirection;

    // Focusing
    List<GameObject> focusedEnemies;
    GameObject focused = null;
    private GameObject focusIndicator;
    public GameObject focusIndicatorObj;
    private PinCursor pinCursor;
    public PinCursor pinCursorPrefab;
    public float deadzoneRadius = 0.25f;
    int focusIndex = 0;
    public float maxFocusRadius = 20;

    // Invincibility frames stuff
    public float invincibilityPeriod = 1f;
    public float hpLossGrace = 1.5f; // how many frames hp loss gives i-frames for
    private bool inGracePeriod;
    private bool inIFrames;

    // Gun reloading
    public float reloadDuration = 0.75f; // frames
    private bool reloading;

    // Gun bullet
    public GameObject bulletChar1;
    public GameObject bulletChar2;
    public float bulletSpeed = 4.0f;
    public float timeBetweenBullets = 0.25f;
    private bool canShoot;
    public float shootXMagnitude;
    public float shootYMagnitude;
    public AudioClip shootSound;
    public AudioClip reloadSound;
    public AudioClip emptyMagSound;

    // pin stuff
    public PinDisplayList pinDisplay;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (focusedPlayer == null)
            focusedPlayer = playerChar1;

        cameraFollow = camera.GetComponent<CameraFollow>();
        cameraFocus();
        DetectForFocus();

        // cooldown booleans
        canDash = true;
        canShoot = true;
        reloading = false;
        inIFrames = false;
        inGracePeriod = false;

        moveAction.Enable();
        swapAction.Enable();
        aimGunAction.Enable();
        scratchAction.Enable();
        pinAction.Enable();

        if (pinCursorPrefab != null) pinCursor = Instantiate(pinCursorPrefab, transform);

        CreatePinList(playerChar1);
        CreatePinList(playerChar2);

        if (pinDisplay != null) pinDisplay.SendPins(this);

        Debug.Log("Done appending pins");
    }

    void CreatePinList(Player player)
    {
        List<GameObject> pinsList = null;

        if (playerChar1 == player)
        {
            player1Pins = new List<GameObject>();
            pinsList = player1Pins;
        }
        else if (playerChar2 == player)
        {
            player2Pins = new List<GameObject>();
            pinsList = player2Pins;
        } else
        {
            Debug.Break();
        }

        foreach (Pin p in player.pins)
        {
            var go = Instantiate(new GameObject(), Vector2.zero, Quaternion.identity, player.transform);
            go.name = p.name;
            PinImplementation pinImpl = go.AddComponent<PinImplementation>();
            pinImpl.pin = p;
            pinImpl.player = player;

            pinsList.Add(go);

            //pinsList.Add(new GameObject());
            //pinsList.Last<GameObject>().AddComponent<PinImplementation>().pin = p;
            //pinsList.Last<GameObject>().name = p.name;

            if (pinsList.Count != 0) Debug.Log(pinsList.Last<GameObject>().GetComponent<PinImplementation>().name + " appened to list");
        }
    }


    // Update is called once per frame
    void Update()
    {
        transform.position = focusedPlayer.transform.position;

        // gameover if dead
        if (playerChar1.HP <= 0 && playerChar2.HP <= 0) SceneManager.LoadScene("GameOver");
        if (playerChar1.HP <= 0)
        {
            if (playerChar1 == focusedPlayer) Swap();
            canSwap = false;
            playerChar1.isDead = true;
        }
        if (playerChar2.HP <= 0)
        {
            if (playerChar2 == focusedPlayer) Swap();
            canSwap = false;
            playerChar2.isDead = true;
        }

        if (!canSwap) { 
            if (playerChar1 == focusedPlayer && playerChar2.HP > 0)
            {
                playerChar2.isDead = false;
                canSwap = true;
            } else if (playerChar2 == focusedPlayer && playerChar1.HP > 0)
            {
                playerChar1.isDead = false;
                canSwap = true;
            }
        }

        ProcessInput();

        // focus indicator follows focused enemy
        focusIndicator.SetActive(focusedEnemies != null && focusedEnemies.Count > 0);
        if (focused != null && focusIndicator)
        {
            focusIndicator.transform.position = focused.transform.position + (focused.transform.localScale * 0.66f);
            pinCursor.focusedEnemy = focused;
        }
        else {
            if (focusedEnemies != null)
            {
                DetectForFocus();
                if (focusedEnemies.Count == 0) focusIndicator.SetActive(false);
            } else
            {
                pinCursor.focusedEnemy = null;
            }
        }

        if (playerChar1.transform.position.y < playerChar2.transform.position.y) {
            playerChar1.GetComponent<SpriteRenderer>().sortingOrder = 1;
            playerChar2.GetComponent<SpriteRenderer>().sortingOrder = 0;
        } else
        {
            playerChar1.GetComponent<SpriteRenderer>().sortingOrder = 0;
            playerChar2.GetComponent<SpriteRenderer>().sortingOrder = 1;
        }
    }

    void FixedUpdate()
    {
        if (playerChar2 == focusedPlayer) 
            playerChar1.Follow(playerChar2);
        else 
            playerChar2.Follow(playerChar1);

        if (focusedEnemies.Count < 0)
        {
            DetectForFocus();
        }
    }

    // Processing input
    void ProcessInput()
    {
        // assignments
        moveDirection = moveAction.ReadValue<Vector2>().normalized;

        // aiming gun & pin
        if (aimGunAction.ReadValue<Vector2>().normalized.x != 0 || aimGunAction.ReadValue<Vector2>().normalized.y != 0)
        {
            if (!aimGunAction.WasPerformedThisDynamicUpdate()) return;
            if (aimGunAction.ReadValue<Vector2>().magnitude >= deadzoneRadius)
            {
                shootXMagnitude = aimGunAction.ReadValue<Vector2>().x;
                shootYMagnitude = aimGunAction.ReadValue<Vector2>().y;

            } else
            {
                //Vector2 newAim = (aimGunAction.ReadValue<Vector2>().normalized - (Vector2.one * 0.5f)).normalized;
                //shootXMagnitude = newAim.x;
                //shootYMagnitude = newAim.y;
            }

            //pinCursor.ReadInput(new Vector2(shootXMagnitude, shootYMagnitude));
        }
        pinCursor.ReadInput(scratchAction);
        pinCursor.ActivateCursor(pinAction.IsPressed());

        if (pinAction.IsPressed() && scratchAction.ReadValue<Vector2>().magnitude >= 0.75f)
        {
            if (focusedPlayer == playerChar1)
            {
                foreach (GameObject p in player1Pins)
                {
                    p.transform.position = focused.transform.position;
                    PinImplementation pinImpl = p.GetComponent<PinImplementation>();
                    Debug.Log("Trying " + p.name);
                    if (pinImpl.pinOffCooldown() && pinImpl.Try(pinCursor.ReadCursor()))
                    {
                        foreach(GameObject q in player1Pins)
                        {
                            q.GetComponent<PinImplementation>().ResetTries();
                        }
                        break;
                    }
                }
            }

            if (focusedPlayer == playerChar2)
            {
                foreach (var p in player2Pins)
                {
                    p.transform.position = focused.transform.position;
                    Debug.Log("Trying " + p.name);
                    if (p.GetComponent<PinImplementation>().Try(pinCursor.ReadCursor().normalized))
                    {
                        foreach (GameObject q in player2Pins)
                        {
                            q.GetComponent<PinImplementation>().ResetTries();
                        }
                        break;
                    }
                }
            }
        } else if (pinAction.WasReleasedThisDynamicUpdate())
        {
            if (focusedPlayer == playerChar1)
                foreach (GameObject p in player1Pins)
                    p.GetComponent<PinImplementation>().ResetTries();

            if (focusedPlayer == playerChar2)
                foreach (GameObject p in player2Pins)
                    p.GetComponent<PinImplementation>().ResetTries();
        }

    }

    // based off of https://docs.unity3d.com/ScriptReference/GameObject.FindGameObjectsWithTag.html
    //      (unity website)
    public void DetectForFocus()
    {
        if (focusIndicator == null)
            focusIndicator = Instantiate(focusIndicatorObj, transform);

        // if calling this function, assuming focus hasn't been called before
        // so there will be no focused enemies
        // ensures that we have no focused enemies
        if (focusedEnemies != null) focusedEnemies.Clear();

        // preparing for loop
        //     list of all enemies (unsorted)
        List<GameObject> gos = GameObject.FindGameObjectsWithTag("Enemy").ToList<GameObject>();
        while (gos.Count > 0)
        {
            GameObject closest = gos[0];
            float distance = Mathf.Infinity;
            Vector2 position = transform.position;
            foreach (GameObject go in gos)
            {
                // calculating distance
                Vector2 diff = new Vector2(go.transform.position.x, go.transform.position.y) - position;
                float curDistance = diff.sqrMagnitude;
                // if current distance larger than or equal to the closest distance, we ignore
                if (curDistance < distance)
                {
                    closest = go;
                    distance = curDistance;
                }
            }

            // add closest enemy to list, remove from being searched for by loop
            if (focusedEnemies == null) focusedEnemies = new List<GameObject>();
            if (distance <= maxFocusRadius) focusedEnemies.Add(closest);
            gos.Remove(closest);
        }
        focusIndex = 0;
        if (focusedEnemies.Count > 0) focused = focusedEnemies[focusIndex];
    }

    // instantiating a hurtbox (projectile)
    public void Shoot()
    {
        if (reloading || !canShoot) return;

        if (shootXMagnitude == 0 && shootYMagnitude == 0) shootXMagnitude = 1;

        if (focusedPlayer.ammo > 0) {

            StartCoroutine(BulletCooldown());

            --focusedPlayer.ammo;
            focusedPlayer.ammo = Mathf.Clamp(focusedPlayer.ammo, 0, focusedPlayer.magazine);

            // instantiating bullet
            GameObject b;
            if (focusedPlayer == playerChar1)
                b = Instantiate(bulletChar1, transform.position, transform.rotation);
            else if (focusedPlayer == playerChar2)
                b = Instantiate(bulletChar2, transform.position, transform.rotation);
            else
                b = null;

            // setting damage and velocity
            if (b != null)
            {
                b.GetComponent<PlayerBullet>().SetDamage(focusedPlayer.ATK);
                b.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(shootXMagnitude, shootYMagnitude) * bulletSpeed;
            }

            SFXManager.instance.PlaySFXClip(shootSound, transform, 1f);
        } else
        {
            StartCoroutine(StartReload());
            focusedPlayer.ammo = focusedPlayer.magazine;
            SFXManager.instance.PlaySFXClip(emptyMagSound, transform, 1f);
        }
    }

    // character swapping
    public void Swap()
    {
        bool recolour = false;

        if (!canSwap) return;

        if (focusedPlayer == null)
        {
            focusedPlayer = playerChar1;
        }

        var color = focusedPlayer.GetComponent<SpriteRenderer>().color;

        if (color != Color.white)
        {

            color = Color.white;
        }


        if (playerChar2 != null && focusedPlayer == playerChar1)
        {
            focusedPlayer = playerChar2;
        } else if (playerChar1 != null && focusedPlayer == playerChar2)
        {
            focusedPlayer = playerChar1;
        }

        if (recolour) focusedPlayer.GetComponent<SpriteRenderer>().color = color;
        focusedPlayer.rigidbody.linearVelocity = Vector2.zero;
        SFXManager.instance.PlaySFXClip(getFocusedPlayer().swapSound, transform, 1f);
        cameraFocus();
    }

    // camera management
    private void cameraFocus()
    {
        if (cameraFollow != null) cameraFollow.pov = focusedPlayer;
    }

    // #######
    // GETTERS
    // #######

    public bool dashReady()
    {
        return canDash;
    }

    public bool gunReady()
    {
        return !reloading;
    }

    public bool canTakeDamage()
    {
        return ((!inGracePeriod) && (!inIFrames));
    }

    public ref Player getFocusedPlayer()
    {
        return ref focusedPlayer;
    }

    public ref GameObject getFocusedEnemy()
    {
        return ref focused;
    }

    public Vector2 getMoveDirection() 
    {
        return moveDirection;
    }

    // #########
    // COOLDOWNS
    // #########

    private IEnumerator StartReload()
    {
        reloading = true;

        yield return new WaitForSeconds(reloadDuration);

        SFXManager.instance.PlaySFXClip(reloadSound, transform, 1f);
        reloading = false;
    }
    private IEnumerator BulletCooldown()
    {
        canShoot = false;

        yield return new WaitForSeconds(timeBetweenBullets);

        canShoot = true;
    }

    private IEnumerator StartDashCooldown()
    {
        canDash = false;

        StartCoroutine(StartInvincibility());

        yield return new WaitForSeconds(dashTimer);

        canDash = true;
    }

    public IEnumerator StartGracePeriod()
    {
        inGracePeriod = true;
        focusedPlayer.GetComponent<SpriteRenderer>().color = Color.darkRed;

        yield return new WaitForSeconds(hpLossGrace);

        focusedPlayer.GetComponent<SpriteRenderer>().color = Color.white;
        inGracePeriod = false;
    }

    private IEnumerator StartInvincibility()
    {
        if (canTakeDamage()) focusedPlayer.GetComponent<SpriteRenderer>().color = new Color(0.4f, 1f, 1f);
        inIFrames = true;

        yield return new WaitForSeconds(invincibilityPeriod);

        inIFrames = false;
        if (canTakeDamage()) focusedPlayer.GetComponent<SpriteRenderer>().color = Color.white;
    }
    
    // #########################
    // PLAYER INPUT METHODS
    // #########################

    public void InputSwap(InputAction.CallbackContext context)
    {
        if (context.performed)
        {

            //bool recolour = false;

            if (!canSwap) return;

            /*var color = focusedPlayer.GetComponent<SpriteRenderer>().color;

            if (color != Color.white)
            {
                focusedPlayer.GetComponent<SpriteRenderer>().color = Color.white;
            }*/


            if (playerChar2 != null && focusedPlayer == playerChar1)
            {
                focusedPlayer = playerChar2;
            }
            else if (playerChar1 != null && focusedPlayer == playerChar2)
            {
                focusedPlayer = playerChar1;
            }

            //if (recolour) focusedPlayer.GetComponent<SpriteRenderer>().color = color;
            //focusedPlayer.rigidbody.linearVelocity = Vector2.zero;
            //SFXManager.instance.PlaySFXClip(getFocusedPlayer().swapSound, transform, 1f);
            cameraFocus();
        }
    }

    public void InputMeleeOne(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            getFocusedPlayer().meleeOneSlash();
        }
    }

    public void InputMeleeTwo(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (getFocusedPlayer() == playerChar1)
            {
                playerChar2.meleeTwoSlash();
            } else
            {
                playerChar1.meleeTwoSlash();
            }
        }
    }

    public void InputFocus(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            DetectForFocus();
        }
    }

    public void InputFocusIncrement(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (focusedEnemies != null && focusedEnemies.Count > 0)
            {
                ++focusIndex;
                if (focusIndex >= focusedEnemies.Count) focusIndex = 0;
                focused = focusedEnemies[focusIndex];
            }
        }
    }

    public void InputFocusDecrement(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (focusedEnemies != null && focusedEnemies.Count > 0)
            {
                --focusIndex;
                if (focusIndex < 0) focusIndex = focusedEnemies.Count - 1;
                focused = focusedEnemies[focusIndex];
            }
        }
    }

    public void InputDash(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (dashReady())
            {
                focusedPlayer.Dash();
                StartCoroutine(StartDashCooldown());
            }
        }
    }

    public void InputPin(InputAction.CallbackContext context)
    {

    }

    public void InputQuit (InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            SceneManager.LoadScene("TitleScreen");
        }
    }
}
