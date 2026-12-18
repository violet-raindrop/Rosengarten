using UnityEngine;

public abstract class PinBehaviour : MonoBehaviour
{
    // abstract base class to be overriden
    virtual public void performPin(Pin pin, Vector2 position, Player player)
    {
        Debug.Log("Pin named \"" + pin.name + "\" performed with no defined behaviour by player " + player.name);
    }
}