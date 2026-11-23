using UnityEngine;

public enum InputStyle { Horizontal, Vertical, Clockwise, Counterclockwise, Scratch, Tap }
public enum TapDirection { Up, Down, Left, Right }

[CreateAssetMenu(fileName = "PinInput", menuName = "Scriptable Objects/PinInput")]
public class PinInput : ScriptableObject
{
    public new string name;
    public Sprite icon;
    public InputStyle style;
    public TapDirection tapDirection; // if in tap style, which direction to tap in

}
