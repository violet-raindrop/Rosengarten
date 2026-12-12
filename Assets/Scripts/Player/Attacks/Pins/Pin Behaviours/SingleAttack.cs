using UnityEngine;

public class SingleAttack : PinBehaviour
{
    public MeleeAttack attack;
    public override void performPin(Pin pin, Vector2 position, Player player)
    {
        Instantiate(attack, position, Quaternion.identity);
        attack.SetDamage(pin.ATK + player.ATK);
    }
}