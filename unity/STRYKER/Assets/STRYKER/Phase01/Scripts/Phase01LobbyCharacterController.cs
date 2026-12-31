using UnityEngine;

/// <summary>Lobby-facing character selection and inspection commands.</summary>
public sealed class Phase01LobbyCharacterController : MonoBehaviour
{
    public Phase01CharacterPreviewController Preview { get; private set; }

    public void Initialize(Phase01CharacterPreviewController preview)
    {
        Preview = preview;
    }

    public void SetCharacter(CharacterDefinition definition)
    {
        if (Preview != null) Preview.SetCharacter(definition);
    }

    public void Rotate(float degrees)
    {
        if (Preview != null) Preview.Rotate(degrees);
    }

    public void ResetRotation()
    {
        if (Preview != null) Preview.SetRotation(0f);
    }
}
