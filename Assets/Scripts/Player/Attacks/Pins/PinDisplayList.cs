using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UI;

// list that manages each pin display
public class PinDisplayList : MonoBehaviour
{
    public PinDisplay pinIcon;
    public GameObject EmptyCanvasObj;
    private PlayerController playerController;
    public GameObject player1PinDisplay;
    public GameObject player2PinDisplay;
    private bool started = false;

    [Range(0, 100)]
    public int spacingBetweenPins = 10;

    // controller sends pins to this script and this object creates pins
    public void SendPins(PlayerController controller)
    {
        Debug.Log("sent pins");

        playerController = controller;

        if (!started) Start();

        // main functions
        CreateListDisplay(playerController.player1Pins, player1PinDisplay.transform);
        CreateListDisplay(playerController.player2Pins, player2PinDisplay.transform);

        Debug.Log("Done processing pins");
    }

    // creating the displays for the pin lists
    void CreateListDisplay(List<GameObject> pins, Transform parentDisplay)
    {
        if (!started) Start();

        int i = 0; 
        foreach (GameObject pin in pins) {
            PinDisplay pinObj = Instantiate(pinIcon, Vector2.zero, Quaternion.identity, parentDisplay);

            pinObj.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);
            pinObj.transform.localPosition = Vector3.zero;

            pinObj.transform.position += new Vector3(i * 100, 0, 0);
            if (i > 0)
                pinObj.transform.position += new Vector3(i * spacingBetweenPins, 0, 0);


            pinObj.SetPin(pin.GetComponent<PinImplementation>());

            ++i;
        }
    }

    // create list parents
    void Start()
    {
        started = true;

        if (player1PinDisplay == null) player1PinDisplay = Instantiate(EmptyCanvasObj, Vector2.zero, Quaternion.identity, transform);
        player1PinDisplay.transform.localPosition = Vector3.zero;

        if (player2PinDisplay == null) player2PinDisplay = Instantiate(EmptyCanvasObj, Vector2.zero, Quaternion.identity, transform);
        player2PinDisplay.transform.localPosition = Vector3.zero;
    }

    // whichever list is shown is based off of the currently controlled player character
    void Update()
    {
        if (playerController.playerChar1 != null) player1PinDisplay.SetActive(playerController.focusedPlayer == playerController.playerChar1);
        if (playerController.playerChar2 != null) player2PinDisplay.SetActive(playerController.focusedPlayer == playerController.playerChar2);
    }
}
