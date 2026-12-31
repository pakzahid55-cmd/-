using System.Collections.Generic;
using UnityEngine;

/// <summary>Builds a compact, walkable island with buildings, roads and trees.</summary>
public sealed class WorldBuilder : MonoBehaviour
{
    public readonly List<Bounds> Obstacles = new List<Bounds>();

    public void Build(Transform root)
    {
        Part(root, PrimitiveType.Plane, "Ocean", new Vector3(0f, -0.18f, 0f), new Vector3(22f, 1f, 22f), new Color(0.06f, 0.30f, 0.48f));
        Part(root, PrimitiveType.Plane, "Island ground", new Vector3(0f, -0.08f, 0f), new Vector3(12f, 1f, 12f), new Color(0.20f, 0.34f, 0.22f));

        Part(root, PrimitiveType.Cube, "Main road", new Vector3(0f, 0f, 0f), new Vector3(2.2f, 0.06f, 112f), new Color(0.20f, 0.20f, 0.22f));
        Part(root, PrimitiveType.Cube, "Cross road", new Vector3(0f, 0.01f, 0f), new Vector3(112f, 0.06f, 2.2f), new Color(0.20f, 0.20f, 0.22f));

        for (int i = -4; i <= 4; i++)
        {
            Part(root, PrimitiveType.Cube, "Lane mark", new Vector3(0f, 0.06f, i * 10f), new Vector3(0.12f, 0.025f, 3f), new Color(0.72f, 0.70f, 0.58f));
            Part(root, PrimitiveType.Cube, "Cross lane mark", new Vector3(i * 10f, 0.07f, 0f), new Vector3(3f, 0.025f, 0.12f), new Color(0.72f, 0.70f, 0.58f));
        }

        Vector3[] positions =
        {
            new Vector3(-28f, 0f, -24f), new Vector3(25f, 0f, -25f),
            new Vector3(-30f, 0f, 23f), new Vector3(28f, 0f, 25f),
            new Vector3(-12f, 0f, -35f), new Vector3(14f, 0f, 35f)
        };
        Vector3[] sizes =
        {
            new Vector3(10f, 5f, 8f), new Vector3(12f, 7f, 9f),
            new Vector3(9f, 4f, 10f), new Vector3(11f, 6f, 8f),
            new Vector3(8f, 4f, 7f), new Vector3(10f, 5f, 8f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            Vector3 p = positions[i];
            Vector3 size = sizes[i];
            Part(root, PrimitiveType.Cube, "Building " + i, new Vector3(p.x, size.y * 0.5f, p.z), size, new Color(0.30f, 0.32f, 0.31f));
            Part(root, PrimitiveType.Cube, "Roof " + i, new Vector3(p.x, size.y + 0.15f, p.z), new Vector3(size.x * 0.75f, 0.3f, size.z * 0.75f), new Color(0.12f, 0.14f, 0.16f));
            Color windowColor = i % 2 == 0 ? new Color(0.20f, 0.65f, 0.82f) : new Color(0.55f, 0.25f, 0.82f);
            for (int floor = 0; floor < 2; floor++)
            {
                float windowY = 1.2f + floor * 1.8f;
                if (windowY > size.y - 0.5f) continue;
                for (int column = -1; column <= 1; column++)
                {
                    Part(root, PrimitiveType.Cube, "Window", new Vector3(p.x + column * size.x * 0.24f, windowY, p.z + size.z * 0.5f + 0.03f), new Vector3(0.65f, 0.65f, 0.05f), windowColor);
                }
            }
            Part(root, PrimitiveType.Cube, "Roof light", new Vector3(p.x, size.y + 0.34f, p.z + size.z * 0.38f), new Vector3(size.x * 0.55f, 0.06f, 0.08f), windowColor);
            Obstacles.Add(new Bounds(new Vector3(p.x, 0f, p.z), new Vector3(size.x, 0.2f, size.z)));
        }

        Vector3[] trees =
        {
            new Vector3(-42f, 0f, -5f), new Vector3(42f, 0f, 5f),
            new Vector3(-5f, 0f, -43f), new Vector3(5f, 0f, 43f),
            new Vector3(-40f, 0f, 40f), new Vector3(40f, 0f, -40f)
        };
        foreach (Vector3 p in trees)
        {
            Part(root, PrimitiveType.Cylinder, "Tree trunk", new Vector3(p.x, 1.2f, p.z), new Vector3(0.35f, 2.4f, 0.35f), new Color(0.25f, 0.16f, 0.10f));
            Part(root, PrimitiveType.Sphere, "Tree leaves", new Vector3(p.x, 3.0f, p.z), new Vector3(1.5f, 1.5f, 1.5f), new Color(0.12f, 0.32f, 0.20f));
            Part(root, PrimitiveType.Sphere, "Tree crown", new Vector3(p.x + 0.35f, 3.45f, p.z), new Vector3(0.9f, 0.9f, 0.9f), new Color(0.18f, 0.42f, 0.24f));
        }

        Part(root, PrimitiveType.Cube, "STRYKER tower", new Vector3(0f, 9f, 48f), new Vector3(4f, 18f, 4f), new Color(0.10f, 0.08f, 0.16f));
        Part(root, PrimitiveType.Cube, "Tower core", new Vector3(0f, 10f, 50.05f), new Vector3(2.4f, 10f, 0.08f), new Color(0.58f, 0.25f, 0.82f));
        Part(root, PrimitiveType.Cylinder, "Tower crown", new Vector3(0f, 18.5f, 48f), new Vector3(2f, 2f, 2f), new Color(0.20f, 0.65f, 0.82f));
        Obstacles.Add(new Bounds(new Vector3(0f, 0f, 48f), new Vector3(5f, 0.2f, 5f)));
    }

    public bool IsBlocked(Vector3 position, float radius)
    {
        foreach (Bounds obstacle in Obstacles)
        {
            if (Mathf.Abs(position.x - obstacle.center.x) < obstacle.extents.x + radius &&
                Mathf.Abs(position.z - obstacle.center.z) < obstacle.extents.z + radius)
            {
                return true;
            }
        }
        return false;
    }

    private static void Part(Transform root, PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(root, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;

        Collider collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
            Object.Destroy(collider);
        }

        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = CharacterFactory.GetMaterial(color);
    }
}
