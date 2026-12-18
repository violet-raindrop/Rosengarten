using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class PinImplementation : MonoBehaviour
{
    public Pin pin;
    public Player player;
    private float timeBetweenTries;
    private PinInput pinInput;
    [HideInInspector] public float cooldown;
    private int totalUsages;
    private int usagesLeft;
    private bool canPerformPin;
    private int totalTries;
    private int tries;
    private TapDirection originalAngle; // for clockwise and counterclockwise inputs
    [HideInInspector] public bool canTry = true;
    private bool triedDirection1;
    private bool triedDirection2;
    private bool triedDirection3;
    private bool triedDirection4;
    private PinBehaviour behaviour;

    public PinImplementation(Pin newPin)
    {
        pin = newPin;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cooldown = pin.cooldown;
        totalUsages = pin.usages;
        usagesLeft = totalUsages;
        pinInput = pin.input;
        timeBetweenTries = pin.timeBetweenUses;
        canPerformPin = true;
        canTry = true;

        switch (pin.input.style)
        {
            case InputStyle.Horizontal:
                totalTries = 2;
                break;
            case InputStyle.Vertical:
                totalTries = 2;
                break;
            case InputStyle.Clockwise:
                totalTries = 3;
                break;
            case InputStyle.Counterclockwise:
                totalTries = 3;
                break;
            case InputStyle.Scratch:
                totalTries = 3;
                break;
            case InputStyle.Tap:
                totalTries = 1;
                break;
            default:
                totalTries = -1;
                break;
        }

        tries = totalTries;

        triedDirection1 = false;
        triedDirection2 = false;
        triedDirection3 = false;
        triedDirection4 = false;

        behaviour = Instantiate(pin.behaviour, transform);
    }

    public bool Try(Vector2 aim) // returns true if performing action, false otherwise
    {
        if (!canPerformPin)
        {
            Debug.Log("Cannot try pin " + pin.name + ", because it is on cooldown");
            return false;
        }

        if (!canTry)
        {
            return false;
        }

        Debug.Log("Trying pin: " + pin.name);

        float angle = Mathf.Atan2(aim.y, aim.x);
        TapDirection direct = directionOfAngle(angle);
        bool resetAlarm = false;

        switch (pin.input.style)
        {
            case InputStyle.Horizontal:
                resetAlarm = tries == 1;

                if (Mathf.Abs(angle) <= (Mathf.PI / 4f))
                {
                    resetAlarm = false;

                    if (!triedDirection1)
                    {
                        triedDirection1 = true;
                        --tries;
                    }
                }
                else if (!triedDirection2 && (Mathf.Abs(angle) >= (Mathf.PI * 3f / 4f)))
                {
                    resetAlarm = false;

                    if (!triedDirection2)
                    {
                        triedDirection2 = true;
                        --tries;
                    }
                }

                if (resetAlarm)
                    ResetTries();
                else
                    StartCoroutine(TryCooldown());

                break;
            case InputStyle.Vertical:
                resetAlarm = tries == 1;

                if (!triedDirection1 && (angle >= (Mathf.PI / 4f) && angle <= (Mathf.PI * 3f / 4f)))
                {
                    resetAlarm = false;

                    if (!triedDirection1)
                    {
                        triedDirection1 = true;
                        --tries;
                    }
                } else if (!triedDirection2 && (-angle >= (Mathf.PI / 4f) && -angle <= (Mathf.PI * 3f / 4f)))
                {
                    resetAlarm = false;

                    if (!triedDirection2)
                    {
                        triedDirection2 = true;
                        --tries;
                    }
                }

                if (resetAlarm)
                    ResetTries();
                else
                    StartCoroutine(TryCooldown());

                break;
            case InputStyle.Clockwise:
                resetAlarm = tries <= totalTries - 1;

                if (!triedDirection1)
                {
                    resetAlarm = false;
                    triedDirection1 = true;
                    tries = totalTries - 1;
                    originalAngle = directionOfAngle(angle);

                    Debug.Log("Tried direction 1: " + pin.name);
                }
                else if (direct == (TapDirection)(((int) originalAngle - 1) % 4))
                {
                    resetAlarm = false;

                    originalAngle = direct;
                    --tries;
                }

                if (directionOfAngle(angle) != originalAngle)
                {
                    if (resetAlarm)
                        ResetTries();
                    else
                        StartCoroutine(TryCooldown());
                }
                break;
            case InputStyle.Counterclockwise:
                resetAlarm = tries <= totalTries - 1;

                if (!triedDirection1)
                {
                    resetAlarm = false;
                    triedDirection1 = true;
                    tries = totalTries - 1;
                    originalAngle = directionOfAngle(angle);

                    Debug.Log("Tried direction 1: " + pin.name);
                }
                else if (direct == (TapDirection)(((int)originalAngle + 1) % 4))
                {
                    resetAlarm = false;

                    originalAngle = direct;
                    --tries;
                }

                if (directionOfAngle(angle) != originalAngle)
                {
                    if (resetAlarm)
                        ResetTries();
                    else
                        StartCoroutine(TryCooldown());
                }
                break;
            case InputStyle.Scratch:
                /*
                if (!triedDirection1)
                {
                    triedDirection1 = true;

                    if (Mathf.Abs(angle) <= (Mathf.PI / 4f))
                        originalDirection = TapDirection.Right;
                    else if (Mathf.Abs(angle) >= (Mathf.PI * 3f / 4f))
                        originalDirection = TapDirection.Left;
                    else if (angle >= (Mathf.PI / 4f) && angle <= (Mathf.PI * 3f / 4f))
                        originalDirection = TapDirection.Up;
                    else 
                        originalDirection = TapDirection.Down;

                    --tries;
                } else if (!triedDirection2)
                {
                    switch (originalDirection)
                    {
                        case TapDirection.Left:
                            if (Mathf.Abs(angle) <= (Mathf.PI / 4f))
                            {
                                --tries;
                                triedDirection2 = true;
                            }
                            else
                            {
                                ResetTries();
                            }
                            break;
                        case TapDirection.Right:
                            if (Mathf.Abs(angle) >= (Mathf.PI * 3f / 4f))
                            {
                                --tries;
                                triedDirection2 = true;
                            }
                            else
                            {
                                ResetTries();
                            }
                            break;
                        case TapDirection.Down:
                            if (angle >= (Mathf.PI / 4f) && angle <= (Mathf.PI * 3f / 4f))
                            {
                                --tries;
                                triedDirection2 = true;
                            }
                            else
                            {
                                ResetTries();
                            }
                            break;
                        case TapDirection.Up:
                            if (-angle >= (Mathf.PI / 4f) && -angle <= (Mathf.PI * 3f / 4f))
                            {
                                --tries;
                                triedDirection2 = true;
                            }
                            else
                            {
                                ResetTries();
                            }
                            break;
                        default:
                            break;
                    }
                } else if (!triedDirection3)
                {
                    switch (originalDirection)
                    {
                        case TapDirection.Right:
                            if (Mathf.Abs(angle) <= (Mathf.PI / 4f))
                            {
                                --tries;
                                triedDirection3 = true;
                            }
                            else
                            {
                                ResetTries();
                            }
                            break;
                        case TapDirection.Left:
                            if (Mathf.Abs(angle) >= (Mathf.PI * 3f / 4f))
                            {
                                --tries;
                                triedDirection3 = true;
                            }
                            else
                            {
                                ResetTries();
                            }
                            break;
                        case TapDirection.Up:
                            if (angle >= (Mathf.PI / 4f) && angle <= (Mathf.PI * 3f / 4f))
                            {
                                --tries;
                                triedDirection3 = true;
                            }
                            else
                            {
                                ResetTries();
                            }
                            break;
                        case TapDirection.Down:
                            if (-angle >= (Mathf.PI / 4f) && -angle <= (Mathf.PI * 3f / 4f))
                            {
                                --tries;
                                triedDirection3 = true;
                            }
                            else
                            {
                                ResetTries();
                            }
                            break;
                        default:
                            break;
                    }
                } else
                {
                    tries = 0;
                }
                */
                break;
            case InputStyle.Tap:
                break;
            default: break;
        }

        if (tries == 0)
        {
            ResetTries();
            PerformAction();
            return true;
        } else
        {
            Debug.Log("Pin failed: " + pin.name);
            return false;
        }
    }

    private TapDirection directionOfAngle(float angle)
    {
        if (Mathf.Abs(angle) <= (Mathf.PI / 4f))
            return TapDirection.Right;
        else if (angle >= (Mathf.PI / 4f) && angle <= (Mathf.PI * 3f / 4f))
            return TapDirection.Up;
        else if (-angle >= (Mathf.PI / 4f) && -angle <= (Mathf.PI * 3f / 4f))
            return TapDirection.Down;
        else 
            return TapDirection.Left;
    }

    public void ResetTries()
    {
        tries = totalTries;
        triedDirection1 = false;
        triedDirection2 = false;
        triedDirection3 = false;
        triedDirection4 = false;

        Debug.Log("Pin reset: " + pin.name);
    }

    void PerformAction()
    {
        if (!canPerformPin) { 
            triedDirection1 = triedDirection2 = triedDirection3 = triedDirection4 = false;
            return;
        }

        behaviour.performPin(pin, transform.position, player);
        --usagesLeft;
        SFXManager.Play(pin.soundEffect, transform);

        Debug.Log("Pin performed: " + pin.name);

        if (usagesLeft <= 0)
        {
            StartCoroutine(StartCooldown());
        }
    }

    public int getUsagesLeft()
    {
        return usagesLeft;
    }

    public bool pinOffCooldown()
    {
        return canPerformPin;
    }
    public IEnumerator StartCooldown()
    {
        canPerformPin = false;

        yield return new WaitForSeconds(cooldown);

        canPerformPin = true;
        usagesLeft = totalUsages;
    }

    public IEnumerator TryCooldown()
    {
        canTry = false;

        yield return new WaitForSeconds(timeBetweenTries);

        canTry = true;
    }
}
