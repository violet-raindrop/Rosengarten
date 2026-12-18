using UnityEngine;

[CreateAssetMenu(fileName = "Pin", menuName = "Scriptable Objects/Pin")]
public class Pin : ScriptableObject
{
    // visual stuff
    public new string name; // name
    public string desc;     // describes behaviour
    public Sprite icon;     // image in top left of screen

    // implementation details
    public int ATK;
    public float cooldown;
    public int usages;
    public float timeBetweenUses = 0.15f;
    // prefab that will be instantiated
    public PinBehaviour behaviour;
    // another scriptable object
    public PinInput input;
    // key to string
    public string soundEffect;
}
