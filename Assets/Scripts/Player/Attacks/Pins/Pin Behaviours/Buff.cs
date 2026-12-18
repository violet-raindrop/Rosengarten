using UnityEngine;
using System.Collections;

// pin that creates a temporary buff for the current character
public enum BuffedStat { ATK, HP, DEF }
public class Buff : PinBehaviour
{
    public BuffedStat type; // which stat is it buffing?
    [Range(0f, 1f)]
    public float BuffPercent = 0.05f; // how much it's buffed
    public float durationInSeconds = 10;
    private int oldStat;
    private Player player;

    // performing pin creates coroutine
    public override void performPin(Pin pin, Vector2 position, Player buffedPlayer)
    {
        player = buffedPlayer;
        StartCoroutine(BuffDuration());
    }

    // function that buffs player
    private IEnumerator BuffDuration()
    {
        switch (type)
        {
            // FORMAT FOR EACH SWITCH-CASE:
            //     1. APPLY BUFF AND SAVE OLD STAT
            //     2. WAIT FOR A TIME == DURATION IN SECODS
            //     3. RETURN STAT TO ORIGINAL STATE
            //     4. BREAK FROM SWITCH CASE (and reaches end of function)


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
    }
}