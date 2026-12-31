using UnityEngine;

/// <summary>Shared, deterministic spawn locations for the waiting area.</summary>
public sealed class Phase01PlayerSpawnManager : MonoBehaviour
{
    public static readonly Vector3[] SpawnPositions =
    {
        new Vector3(0f, 0.05f, 8f),
        new Vector3(-4f, 0.05f, 8f),
        new Vector3(4f, 0.05f, 8f),
        new Vector3(0f, 0.05f, 12f)
    };

    public int Count => SpawnPositions.Length;

    public Vector3 GetSpawnPosition(int index)
    {
        return SpawnPositions[Mathf.Clamp(index, 0, SpawnPositions.Length - 1)];
    }
}
