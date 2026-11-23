using UnityEngine;

public abstract class PinBehaviour : MonoBehaviour
{
    virtual public void performPin(Pin pin, Vector2 position, Player player)
    {
        Debug.Log("Pin named \"" + pin.name + "\" performed with no defined behaviour by player " + player.name);
    }
}