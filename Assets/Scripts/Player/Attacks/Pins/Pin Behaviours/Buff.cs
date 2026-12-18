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
    private Player player;
    public bool  buffIsActive;

    public override void performPin(Pin pin, Vector2 position, Player buffedPlayer)
    {
        player = buffedPlayer;
        StartCoroutine(BuffDuration());
    }

    private IEnumerator BuffDuration()
    {
        buffIsActive = true;
        switch (type)
        {
            case BuffedStat.ATK:
                oldStat = player.ATK;
                player.ATK = (int)(player.ATK * (1 + BuffPercent));

                yield return new WaitForSeconds(durationInSeconds);

                player.ATK = oldStat;
                break;

            case BuffedStat.DEF:
                oldStat = player.DEF;
                player.DEF = (int)(player.DEF * (1 + BuffPercent));

                yield return new WaitForSeconds(durationInSeconds);

                player.DEF = oldStat;
                break;

            case BuffedStat.HP:
                oldStat = player.maxHP;
                player.maxHP = (int)(player.maxHP * (1 + BuffPercent));
                int newCurrentHP = (player.HP / oldStat) * player.maxHP;
                player.HP = newCurrentHP;

                yield return new WaitForSeconds(durationInSeconds);

                player.HP = (player.HP / player.maxHP) * oldStat;
                player.maxHP = oldStat;
                break;
        }
        buffIsActive = false;
    }
}