using UnityEngine;

/// <summary>A readable ground ring for the shrinking safe zone.</summary>
public sealed class SafeZoneVisual : MonoBehaviour
{
    private LineRenderer ring;
    private Material ringMaterial;

    public void Initialize()
    {
        ring = gameObject.AddComponent<LineRenderer>();
        ring.useWorldSpace = true;
        ring.positionCount = 65;
        ring.startWidth = 0.18f;
        ring.endWidth = 0.18f;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        ringMaterial = shader != null ? new Material(shader) : CharacterFactory.GetMaterial(new Color(0.65f, 0.25f, 0.95f, 0.9f));
        ringMaterial.color = new Color(0.65f, 0.25f, 0.95f, 0.9f);
        ring.sharedMaterial = ringMaterial;
        SetZone(Vector3.zero, 45f);
    }

    public void SetZone(Vector3 center, float radius)
    {
        if (ring == null) return;
        for (int i = 0; i < ring.positionCount; i++)
        {
            float angle = (float)i / (ring.positionCount - 1) * Mathf.PI * 2f;
            ring.SetPosition(i, center + new Vector3(Mathf.Cos(angle) * radius, 0.12f, Mathf.Sin(angle) * radius));
        }
    }

    private void OnDestroy()
    {
        if (ringMaterial != null) Destroy(ringMaterial);
    }
}
