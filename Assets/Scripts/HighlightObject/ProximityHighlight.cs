using System.Collections.Generic;
using UnityEngine;

public class ProximityHighlight : MonoBehaviour
{
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
    static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");
    static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    static readonly Color NearbyBase = new Color(1f, 0.75f, 0.3f, 1f);
    static readonly Color EmissionGold = new Color(2.6f, 2.1f, 0.55f, 1f);
    static readonly Color NearbyOutline = new Color(1f, 0.84f, 0.25f, 1f);

    const float WidthBoost = 1.4f;

    struct Slot
    {
        public Renderer renderer;
        public int materialIndex;
        public bool hasBase;
        public Color originalBase;
        public bool hasOutline;
        public Color originalOutline;
        public bool hasWidth;
        public float originalWidth;
        public bool hasEmission;
        public Color originalEmission;
        public bool emissionWasEnabled;
        public MaterialGlobalIlluminationFlags giFlags;
    }

    Slot[] slots = new Slot[0];

    void Awake()
    {
        if (GetComponent<StoryGlow>() != null)
            return;

        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        List<Slot> found = new List<Slot>();

        foreach (Renderer renderer in renderers)
        {
            Material[] shared = renderer.sharedMaterials;
            for (int i = 0; i < shared.Length; i++)
            {
                Material material = shared[i];
                if (material == null)
                    continue;

                bool hasBase = material.HasProperty(BaseColorId);
                bool hasOutline = material.HasProperty(OutlineColorId);
                bool hasWidth = material.HasProperty(OutlineWidthId);
                bool hasEmission = !hasOutline && material.HasProperty(EmissionColorId);
                if (!hasBase && !hasOutline && !hasWidth && !hasEmission)
                    continue;

                Slot slot = new Slot
                {
                    renderer = renderer,
                    materialIndex = i,
                    hasBase = hasBase,
                    hasOutline = hasOutline,
                    hasWidth = hasWidth,
                    hasEmission = hasEmission
                };

                if (hasBase)
                    slot.originalBase = material.GetColor(BaseColorId);
                if (hasOutline)
                    slot.originalOutline = material.GetColor(OutlineColorId);
                if (hasWidth)
                    slot.originalWidth = material.GetFloat(OutlineWidthId);
                if (hasEmission)
                {
                    slot.originalEmission = material.GetColor(EmissionColorId);
                    slot.emissionWasEnabled = material.IsKeywordEnabled("_EMISSION");
                    slot.giFlags = material.globalIlluminationFlags;
                }
                found.Add(slot);
        }

        slots = found.ToArray();
    }
    }

    public void Show()
    {
        Apply(true);
    }

    public void Restore()
    {
        Apply(false);
    }

    void Apply(bool nearby)
    {
        if (GetComponent<StoryGlow>() != null || slots == null)
            return;

        foreach (Slot slot in slots)
        {
            if (slot.renderer == null)
                continue;

            Material[] materials = slot.renderer.materials;
            if (slot.materialIndex >= materials.Length ||
                materials[slot.materialIndex] == null)
                continue;

            Material material = materials[slot.materialIndex];

            if (slot.hasBase)
            {
                material.SetColor(
                    BaseColorId,
                    nearby ? NearbyBase : slot.originalBase
                );
            }

            if (slot.hasOutline)
            {
                material.SetColor(
                    OutlineColorId,
                    nearby ? NearbyOutline : slot.originalOutline
                );
            }

            if (slot.hasWidth)
            {
                material.SetFloat(
                    OutlineWidthId,
                    nearby ? slot.originalWidth + WidthBoost : slot.originalWidth
                );
            }

            if (slot.hasEmission)
            {
                if (nearby)
                {
                    material.EnableKeyword("_EMISSION");
                    material.globalIlluminationFlags =
                    MaterialGlobalIlluminationFlags.RealtimeEmissive;
                    material.SetColor(EmissionColorId, EmissionGold);
                }
                else
                {
                    material.SetColor(EmissionColorId, slot.originalEmission);
                    material.globalIlluminationFlags = slot.giFlags;
                if (slot.emissionWasEnabled)
                    material.EnableKeyword("_EMISSION");
                else
                    material.DisableKeyword("_EMISSION");
                }
            }
        }
    }
}
