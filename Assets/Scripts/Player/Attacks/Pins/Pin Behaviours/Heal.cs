using UnityEngine;

// pin that heals once performed
public class PinHeal : PinBehaviour
{
    public override void performPin(Pin pin, Vector2 position, Player player)
    {
        player.SetHealth(pin.ATK);
        SFXManager.Play("bubble", player.transform);
    }
}