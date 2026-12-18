using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.UIElements;
using System.Collections;
using static UnityEngine.EventSystems.EventTrigger;

public class PinDisplay : MonoBehaviour
{
    // pin data
    public PinImplementation pinImpl;

    // ui elements
    public UnityEngine.UI.Image icon;
    public TextMeshProUGUI usesLeft;

    // constructor tha calls SetPin
    public PinDisplay(PinImplementation pinImpl)
    {
        SetPin(pinImpl);
    }

    // sets icon and data
    public void SetPin(PinImplementation newPin)
    {
        pinImpl = newPin;
        icon.sprite = pinImpl.pin.icon;
    }

    // Update is called once per frame
    void Update()
    {
        // gets icon from object
        if (icon == null) icon = transform.Find("Pin Image").GetComponent<UnityEngine.UI.Image>();

        // number of usages left appears with icon
        if (pinImpl != null) usesLeft.text = pinImpl.getUsagesLeft().ToString();
        else return; // returning from update() if pinImpl is null

        //  appear dulled when on cooldown, normal otherwise
        if (!pinImpl.pinOffCooldown())
        {
            icon.color = Vector4.one * 0.67f; 
        }
        else
        {
            icon.color = Color.white;
        }
    }
}
