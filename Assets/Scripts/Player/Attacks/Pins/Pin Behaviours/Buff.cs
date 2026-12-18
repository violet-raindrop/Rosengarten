using UnityEngine;
using System.Collections;

public enum BuffedStat { ATK, HP, DEF }
public class Buff : PinBehaviour
{
    public BuffedStat type;
    [Range(0f, 1f)]
    public float BuffPercent = 0.05f;
    public float durationInSeconds = 10;
    private int oldStat;
    public override void performPin(Pin pin, Vector2 position, Player player)
    {
        StartCoroutine(BuffDuration(player));

        switch (type)
        {
            case BuffedStat.ATK:
                oldStat = player.ATK;
                player.ATK = (int)(player.ATK * (1 + BuffPercent));
                break;

            case BuffedStat.DEF:
                oldStat = player.DEF;
                player.DEF = (int)(player.DEF * (1 + BuffPercent));
                break;

            case BuffedStat.HP:
                oldStat = player.maxHP;
                player.maxHP = (int) (player.maxHP * (1 + BuffPercent));
                int newCurrentHP = (player.HP / oldStat) * player.maxHP;
                player.HP = newCurrentHP;
                break;
        }
    }

    private IEnumerator BuffDuration(Player player)
    {
        yield return new WaitForSeconds(durationInSeconds);

        switch (type)
        {
            case BuffedStat.ATK:
                player.ATK = oldStat;
                break;

            case BuffedStat.DEF:
                player.DEF = oldStat;
                break;

            case BuffedStat.HP:
                player.HP = (player.HP / player.maxHP) * oldStat;
                player.maxHP = oldStat;
                break;
        }
    }
}