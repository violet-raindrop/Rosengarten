using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class PinDisplay : MonoBehaviour
{
    [HideInInspector] public PinImplementation pinImpl;
    private Image icon;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        icon = GetComponent<Image>();
    }

    public void SetPin(PinImplementation newPin)
    {
        pinImpl = newPin;
    }

    // Update is called once per frame
    void Update()
    {
        if (icon == null)
        {
            icon = this.AddComponent<Image>();
            icon.sprite = pinImpl.pin.icon;
        }

        if (pinImpl.getUsagesLeft() < 0)
        {
            icon.color = new Vector4(0.1f, 0.1f, 0.1f, 0.5f);
        }
        else if (pinImpl.getUsagesLeft() < pinImpl.pin.usages) {

            icon.color = new Vector4(0.5f, 0.5f, 0.5f, 1f);
        }
        else
        {
            icon.color = Color.white;
        }
    }
}
