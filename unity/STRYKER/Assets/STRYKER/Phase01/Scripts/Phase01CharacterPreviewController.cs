using UnityEngine;

/// <summary>Full-body character inspection with idle animation and manual rotation.</summary>
public sealed class Phase01CharacterPreviewController : MonoBehaviour
{
    public CharacterDefinition Definition { get; private set; }
    public GameObject Model { get; private set; }
    public Phase01CharacterPresentation Presentation { get; private set; }

    public void Initialize(CharacterDefinition definition)
    {
        SetCharacter(definition);
    }

    public void SetCharacter(CharacterDefinition definition)
    {
        if (definition == null) return;
        if (Model != null) Destroy(Model);
        Definition = definition;
        Model = CharacterFactory.Create(definition, Vector3.zero);
        Model.name = definition.displayName + " Phase 01 full body";
        Model.transform.SetParent(transform, false);
        Model.transform.localPosition = Vector3.zero;
        Model.transform.localRotation = Quaternion.identity;
        Presentation = Model.AddComponent<Phase01CharacterPresentation>();
        Presentation.Initialize();
    }

    public void Rotate(float degrees)
    {
        if (Model != null) Model.transform.Rotate(0f, degrees, 0f, Space.Self);
    }

    public void SetRotation(float degrees)
    {
        if (Model != null) Model.transform.localRotation = Quaternion.Euler(0f, degrees, 0f);
    }

    private void Update()
    {
        if (Presentation != null) Presentation.Tick(Time.deltaTime, 0f, false);
    }
}
