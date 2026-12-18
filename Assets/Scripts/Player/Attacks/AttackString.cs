using UnityEngine;

[CreateAssetMenu(fileName = "AttackString", menuName = "Scriptable Objects/AttackString")]
public class AttackString : ScriptableObject
{
    // prefab array
    public MeleeAttack[] attacks;
    public float timeBetweenAttacks = 0.05f;
    public bool jumpToFocused = false;
}
