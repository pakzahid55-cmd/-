using UnityEngine;

/// <summary>
/// Creates the runtime game host. Keeping the scene minimal makes the prototype
/// easy to open and modify without a large serialized scene file.
/// </summary>
public sealed class GameBootstrap : MonoBehaviour
{
    private void Awake()
    {
        if (FindObjectOfType<GameController>() != null) return;

        GameObject host = new GameObject("STRYKER Game");
        host.AddComponent<GameController>();
    }
}
