using System.Collections;
using Unity.Scripting.LifecycleManagement;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class PinImplementation : MonoBehaviour
{
    // pin data
    public Pin pin;
    // player who owns the pin
    public Player player;
    // pin input data and related variables
    private PinInput pinInput;
    // time between attempts
    private float timeBetweenTries;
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

    // object with script that performs behavioru
    private PinBehaviour behaviour;

    // simple constructor
    public PinImplementation(Pin newPin)
    {
        pin = newPin;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // initializing to data
        cooldown = pin.cooldown;
        totalUsages = pin.usages;
        usagesLeft = totalUsages;
        pinInput = pin.input;
        timeBetweenTries = pin.timeBetweenUses;

        // flag initialization
        canPerformPin = true;
        canTry = true;

        // initializing total tries to input style of pin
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

        // tries initialization
        tries = totalTries;
        triedDirection1 = false;
        triedDirection2 = false;
        triedDirection3 = false;
        triedDirection4 = false;

        // object that has script of behaviour
        behaviour = Instantiate(pin.behaviour, transform);
    }

    public bool Try(Vector2 aim) // returns true if performing action, false otherwise
    {
        // if pin is on cooldown, instantly return
        if (!canPerformPin)
        {
            Debug.Log("Cannot try pin " + pin.name + ", because it is on cooldown");
            return false;
        }

        // if try is on cooldown, instantly return
        if (!canTry)
        {
            return false;
        }

        Debug.Log("Trying pin: " + pin.name);

        // angle of pin aim
        float angle = Mathf.Atan2(aim.y, aim.x);

        // direction as integer 0-3 (enum)
        TapDirection direct = directionOfAngle(angle);

        // if resetAlarm is true, it means the pin has been tried and will reset its tries back to its total
        // for it to not reset, the cursor must be aimed in the right direction (depends on input style)
        bool resetAlarm = false;

        // switch case!
        switch (pin.input.style)
        {
            // must input left and right for pin to activate
            case InputStyle.Horizontal:
                resetAlarm = tries == 1;

                if (!triedDirection1 && Mathf.Abs(angle) <= (Mathf.PI / 4f))
                {
                    resetAlarm = false;

                    triedDirection1 = true;
                    --tries;
                }
                
                if (!triedDirection2 && (Mathf.Abs(angle) >= (Mathf.PI * 3f / 4f)))
                {
                    resetAlarm = false;

                    triedDirection2 = true;
                    --tries;
                }

                if (resetAlarm)
                    ResetTries();
                else
                    StartCoroutine(TryCooldown());

                break;

            // must input up and down for pin to activate
            case InputStyle.Vertical:
                resetAlarm = tries == 1;

                if (!triedDirection1 && (angle >= (Mathf.PI / 4f) && angle <= (Mathf.PI * 3f / 4f)))
                {
                    resetAlarm = false;

                    triedDirection1 = true;
                    --tries;
                } 
                
                if (!triedDirection2 && (-angle >= (Mathf.PI / 4f) && -angle <= (Mathf.PI * 3f / 4f)))
                {
                    resetAlarm = false;


                    triedDirection2 = true;
                    --tries;
                }

                if (resetAlarm)
                    ResetTries();
                else
                    StartCoroutine(TryCooldown());

                break;

            // must input clockwise fasion (i.e., right -> down -> left -> up) for pin to activate
            case InputStyle.Clockwise:
                resetAlarm = tries <= totalTries - 1;

                // sets the original direction
                if (!triedDirection1)
                {
                    resetAlarm = false;
                    triedDirection1 = true;
                    tries = totalTries - 1;
                    originalAngle = directionOfAngle(angle);

                    Debug.Log("Tried direction 1: " + pin.name);
                }
                // iterates between directions
                else if (direct == (TapDirection)(((int) originalAngle - 1) % 4))
                {
                    // new direction that fits clockwise circle, and thus will not reset
                    resetAlarm = false;

                    originalAngle = direct;
                    --tries;
                }

                // only resets or tries if angle is a new angle
                if (directionOfAngle(angle) != originalAngle)
                {
                    if (resetAlarm)
                        ResetTries();
                    else
                        StartCoroutine(TryCooldown());
                }
                break;

            // must input counter-clockwise fasion (i.e., right -> up -> left -> down) for pin to activate
            case InputStyle.Counterclockwise:
                resetAlarm = tries <= totalTries - 1;

                // sets the original direction
                if (!triedDirection1)
                {
                    resetAlarm = false;
                    triedDirection1 = true;
                    tries = totalTries - 1;
                    originalAngle = directionOfAngle(angle);

                    Debug.Log("Tried direction 1: " + pin.name);
                }
                // iterates between directions
                else if (direct == (TapDirection)(((int)originalAngle + 1) % 4))
                {
                    // new direction that fits clockwise circle, and thus will not reset
                    resetAlarm = false;

                    originalAngle = direct;
                    --tries;
                }

                // only resets or tries if angle is a new angle
                if (directionOfAngle(angle) != originalAngle)
                {
                    if (resetAlarm)
                        ResetTries();
                    else
                        StartCoroutine(TryCooldown());
                }
                break;

            // scratch and tap unimplemented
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

        // if all tries are consumed, perform pin
        if (tries == 0)
        {
            ResetTries();
            PerformAction();
            return true;
        } else
        {
            // the pin did not necessarily fail to perform, it just means that this current try failed to perform an action
            Debug.Log("Pin failed: " + pin.name);
            return false;
        }
    }

    // converts angle (between -pi and pi) to a simple direction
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

    // reset all tries
    public void ResetTries()
    {
        tries = totalTries;
        triedDirection1 = false;
        triedDirection2 = false;
        triedDirection3 = false;
        triedDirection4 = false;

        Debug.Log("Pin reset: " + pin.name);
    }

    // perform action by calling behaviour object's performPin()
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

    // simple getters
    public int getUsagesLeft()
    {
        return usagesLeft;
    }

    public bool pinOffCooldown()
    {
        return canPerformPin;
    }

    // cooldown functions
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
