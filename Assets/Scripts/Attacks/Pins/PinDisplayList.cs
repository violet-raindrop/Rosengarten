using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UI;

public class PinDisplayList : MonoBehaviour
{
    public Sprite mask;
    public Sprite shading;
    public Sprite lighting;
    PlayerController playerController;
    GameObject player1PinDisplay;
    GameObject player2PinDisplay;

    public void SendPins(PlayerController controller)
    {
        playerController = controller;

        CreateListDisplay(playerController.player1Pins, player1PinDisplay);
        CreateListDisplay(playerController.player2Pins, player1PinDisplay);
    }

    void CreatePinDisplay(PinImplementation pinImpl, GameObject parentObj)
    {
        PinDisplay pin = Instantiate(new PinDisplay(), Vector2.zero, Quaternion.identity, parentObj.transform);

        if (pin.GetComponent<RectTransform>() == null) pin.AddComponent<RectTransform>();
        if (pin.GetComponent<CanvasRenderer>() == null) pin.AddComponent<CanvasRenderer>();
        if (pin.GetComponent<Image>() == null) pin.AddComponent<Image>().sprite = pinImpl.pin.icon;
        pin.SetPin(pinImpl);
    }

    void CreateListDisplay(List<GameObject> pins, GameObject parentDisplay)
    {
        foreach (GameObject pin in pins) {
            GameObject maskObj = Instantiate(new GameObject(), Vector2.zero, Quaternion.identity, parentDisplay.transform);
            maskObj.AddComponent<CanvasRenderer>();
            maskObj.AddComponent<RectTransform>();
            maskObj.AddComponent<Image>().sprite = mask;
            maskObj.AddComponent<Mask>();

            CreatePinDisplay(pin.GetComponent<PinImplementation>(), maskObj);

            GameObject shadeObj = Instantiate(new GameObject(), Vector2.zero, Quaternion.identity, maskObj.transform);
            GameObject lightObj = Instantiate(new GameObject(), Vector2.zero, Quaternion.identity, maskObj.transform);
            shadeObj.AddComponent<CanvasRenderer>();
            shadeObj.AddComponent<Image>().sprite = shading;
            lightObj.AddComponent<CanvasRenderer>();
            lightObj.AddComponent<Image>().sprite = lighting;
        }   
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player1PinDisplay = Instantiate(new GameObject(), Vector2.zero, Quaternion.identity, transform);
        player2PinDisplay = Instantiate(new GameObject(), Vector2.zero, Quaternion.identity, transform);
    }

    // Update is called once per frame
    void Update()
    {
        //if (playerController.playerChar1 != null) player1PinDisplay.SetActive(playerController.focusedPlayer == playerController.playerChar1);
        //if (playerController.playerChar2 != null) player2PinDisplay.SetActive(playerController.focusedPlayer == playerController.playerChar2);
    }
}
