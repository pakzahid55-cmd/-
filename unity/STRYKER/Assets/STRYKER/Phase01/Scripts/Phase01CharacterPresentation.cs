using UnityEngine;

/// <summary>Adds a hand-attached weapon, face details and restrained idle breathing to the approved character rig.</summary>
public sealed class Phase01CharacterPresentation : MonoBehaviour
{
    public CharacterVisual Visual { get; private set; }
    public Transform WeaponAnchor { get; private set; }

    private Transform torso;
    private Transform head;
    private Vector3 torsoOrigin;
    private Vector3 headOrigin;
    private float breathTime;

    public void Initialize()
    {
        Visual = GetComponent<CharacterVisual>();
        if (Visual == null) return;

        torso = transform.Find("Torso");
        head = transform.Find("Head");
        if (torso != null) torsoOrigin = torso.localPosition;
        if (head != null) headOrigin = head.localPosition;

        AttachWeaponToRightHand();
        AddFaceDetails();
        Tick(0f, 0f, false);
    }

    public void Tick(float deltaTime, float movement, bool sprint)
    {
        if (Visual == null) return;
        Visual.Tick(deltaTime, movement, sprint);

        if (movement > 0.05f) return;
        breathTime += deltaTime * 1.7f;
        float breath = Mathf.Sin(breathTime) * 0.008f;
        if (torso != null) torso.localPosition = torsoOrigin + Vector3.up * breath;
        if (head != null) head.localPosition = headOrigin + Vector3.up * breath * 0.65f;
        if (Visual.LeftArm != null) Visual.LeftArm.localRotation = Quaternion.Euler(0f, 0f, -7f);
        if (Visual.RightArm != null) Visual.RightArm.localRotation = Quaternion.Euler(0f, 0f, 7f);
    }

    private void AttachWeaponToRightHand()
    {
        string[] oldParts = { "Tactical rifle", "Rifle accent", "Rifle barrel", "Rifle magazine", "Muzzle" };
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            for (int part = 0; part < oldParts.Length; part++)
            {
                if (child.name == oldParts[part])
                {
                    Destroy(child.gameObject);
                    break;
                }
            }
        }

        if (Visual.RightArm == null) return;
        GameObject anchor = new GameObject("Right hand weapon anchor");
        anchor.transform.SetParent(Visual.RightArm, false);
        anchor.transform.localPosition = new Vector3(0f, -0.62f, 0.12f);
        anchor.transform.localRotation = Quaternion.identity;
        WeaponAnchor = anchor.transform;

        Material dark = Phase01MaterialLibrary.Get(new Color(0.025f, 0.025f, 0.035f), null, 0.35f, 0.25f);
        Material accent = Phase01MaterialLibrary.Get(Visual.Definition.accentColor, null, 0.2f, 0.25f, true);
        CreateWeaponPart("Rifle receiver", new Vector3(0f, 0f, 0.28f), new Vector3(0.13f, 0.13f, 0.72f), dark);
        CreateWeaponPart("Rifle accent", new Vector3(0f, 0.02f, 0.30f), new Vector3(0.15f, 0.04f, 0.30f), accent);
        CreateWeaponPart("Rifle barrel", new Vector3(0f, 0f, 0.78f), new Vector3(0.07f, 0.07f, 0.28f), dark);
        CreateWeaponPart("Rifle magazine", new Vector3(0f, -0.18f, 0.25f), new Vector3(0.10f, 0.22f, 0.12f), accent);

        GameObject muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(WeaponAnchor, false);
        muzzle.transform.localPosition = new Vector3(0f, 0f, 0.94f);
        Visual.Muzzle = muzzle.transform;
    }

    private void CreateWeaponPart(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(WeaponAnchor, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
    }

    private void AddFaceDetails()
    {
        if (Visual.Definition == null) return;
        Material skin = Phase01MaterialLibrary.Get(Visual.Definition.skinColor, null, 0f, 0.58f);
        Material dark = Phase01MaterialLibrary.Get(new Color(0.035f, 0.025f, 0.045f), null, 0f, 0.5f);
        CreateDetail(PrimitiveType.Sphere, "Nose", new Vector3(0f, 1.79f, 0.225f), new Vector3(0.055f, 0.075f, 0.045f), skin);
        CreateDetail(PrimitiveType.Cube, "Mouth", new Vector3(0f, 1.69f, 0.218f), new Vector3(0.11f, 0.018f, 0.018f), dark);
        CreateDetail(PrimitiveType.Cube, "Left brow", new Vector3(-0.11f, 1.94f, 0.213f), new Vector3(0.10f, 0.018f, 0.018f), dark);
        CreateDetail(PrimitiveType.Cube, "Right brow", new Vector3(0.11f, 1.94f, 0.213f), new Vector3(0.10f, 0.018f, 0.018f), dark);
    }

    private void CreateDetail(PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject detail = GameObject.CreatePrimitive(type);
        detail.name = name;
        detail.transform.SetParent(transform, false);
        detail.transform.localPosition = position;
        detail.transform.localScale = scale;
        Collider collider = detail.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        Renderer renderer = detail.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
    }
}
