using UnityEngine;

[CreateAssetMenu(fileName = "Pin", menuName = "Scriptable Objects/Pin")]
public class Pin : ScriptableObject
{
    public new string name;
    public string desc;

    public Sprite icon;

    public int ATK;
    public float cooldown;
    public int usages;
    public PinBehaviour behaviour;
    public PinInput input;
    public string soundEffect;
    public float timeBetweenUses = 0.15f;
}
