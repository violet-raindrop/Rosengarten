using UnityEngine;

// pin that instantiates a hurtbox to hurt enemies
public class SingleAttack : PinBehaviour
{
    public MeleeAttack attack;
    public override void performPin(Pin pin, Vector2 position, Player player)
    {
        Instantiate(attack, position, Quaternion.identity);
        attack.SetDamage(pin.ATK + player.ATK);
    }
}