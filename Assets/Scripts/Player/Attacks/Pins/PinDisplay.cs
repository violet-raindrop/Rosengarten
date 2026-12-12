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
    public PinImplementation pinImpl;
    public UnityEngine.UI.Image icon;
    public TextMeshProUGUI usesLeft;

    public PinDisplay(PinImplementation pinImpl)
    {
        SetPin(pinImpl);
    }

    public void SetPin(PinImplementation newPin)
    {
        pinImpl = newPin;
        icon.sprite = pinImpl.pin.icon;
    }

    // Update is called once per frame
    void Update()
    {
        if (icon == null) icon = transform.Find("Pin Image").GetComponent<UnityEngine.UI.Image>();

        if (pinImpl != null) usesLeft.text = pinImpl.getUsagesLeft().ToString();
        else return;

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
