using UnityEngine;

/// <summary>Frame input shared by touch controls, keyboard and mouse.</summary>
public sealed class InputState
{
    public Vector2 Move;
    public Vector3 AimWorld;
    public bool Fire;
    public bool Sprint;
    public bool ReloadRequested;
    public bool HealRequested;
}
