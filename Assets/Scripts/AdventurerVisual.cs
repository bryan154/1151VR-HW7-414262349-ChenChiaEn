using UnityEngine;

public class AdventurerVisual : MonoBehaviour
{
    [SerializeField] private Material surface;
    [SerializeField] private Renderer capsuleVisual;

    private void Awake()
    {
        GameObject model = Resources.Load<GameObject>("HW7/Adventurer");
        if (model == null)
            return;

        Transform visual = Instantiate(model, transform).transform;
        visual.localPosition = Vector3.down;
        visual.localRotation = Quaternion.Euler(0f, 180f, 0f);
        visual.localScale = Vector3.one * 1.15f;

        var properties = new MaterialPropertyBlock();
        foreach (Renderer part in visual.GetComponentsInChildren<Renderer>())
        {
            Material[] sources = part.sharedMaterials;
            var materials = new Material[sources.Length];
            System.Array.Fill(materials, surface);
            part.sharedMaterials = materials;

            for (int i = 0; i < sources.Length; i++)
            {
                Material source = sources[i];
                properties.SetColor("_BaseColor", source != null && source.HasProperty("_Color")
                    ? source.color
                    : Color.white);
                part.SetPropertyBlock(properties, i);
            }
        }

        capsuleVisual.enabled = false;
    }
}
