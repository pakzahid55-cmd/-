using UnityEngine;

/// <summary>Links a procedural visual to its gameplay definition and animates simple limbs.</summary>
public sealed class CharacterVisual : MonoBehaviour
{
    public CharacterDefinition Definition;
    public Transform Muzzle;
    public Transform LeftLeg;
    public Transform RightLeg;
    public Transform LeftArm;
    public Transform RightArm;
    public bool PreserveRootPosition;

    private float phase;

    public void Tick(float deltaTime, float movement, bool sprint)
    {
        if (LeftLeg == null || RightLeg == null || LeftArm == null || RightArm == null) return;

        float amount = Mathf.Clamp01(movement);
        phase += deltaTime * (sprint ? 13f : 9f) * Mathf.Max(0.15f, amount);
        float swing = Mathf.Sin(phase) * amount * (sprint ? 0.65f : 0.42f);
        LeftLeg.localRotation = Quaternion.Euler(swing * 45f, 0f, 0f);
        RightLeg.localRotation = Quaternion.Euler(-swing * 45f, 0f, 0f);
        LeftArm.localRotation = Quaternion.Euler(-swing * 35f, 0f, 0f);
        RightArm.localRotation = Quaternion.Euler(swing * 35f, 0f, 0f);
        if (!PreserveRootPosition)
        {
            transform.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(phase)) * 0.025f * amount, 0f);
        }
    }
}
