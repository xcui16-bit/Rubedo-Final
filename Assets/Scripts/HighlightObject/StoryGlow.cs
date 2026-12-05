using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Yarn.Unity;

public class StoryGlow : MonoBehaviour
{
    public string id;

    static readonly Dictionary<string, StoryGlow> registry =
        new Dictionary<string, StoryGlow>();

    static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
    static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");
    static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    static readonly Color Gold = new Color(1f, 0.84f, 0.25f, 1f);
    static readonly Color EmissionGold = new Color(2.6f, 2.1f, 0.55f, 1f);

    const float WidthBoost = 1.4f;
    const float PulseDuration = 0.7f;

    enum GlowMode
    {
        Outline,
        Emission
    }

    struct GlowSlot
    {
        public Material material;
        public GlowMode mode;
        public Color originalOutline;
        public float originalWidth;
        public bool hasWidth;
        public Color originalEmission;
        public bool emissionWasEnabled;
        public MaterialGlobalIlluminationFlags giFlags;
    }

    GlowSlot[] slots;
    Sequence pulse;
    bool pulsing;

    void OnEnable()
    {
        if (!isActiveAndEnabled || string.IsNullOrEmpty(id))
            return;

        if (registry.TryGetValue(id, out StoryGlow existing) &&
            existing != null &&
            existing != this)
        {
            Debug.LogWarning("Duplicate StoryGlow id: " + id, this);
        }

        registry[id] = this;
    }

    void OnDisable()
    {
        StopPulse();

        if (!string.IsNullOrEmpty(id) &&
            registry.TryGetValue(id, out StoryGlow existing) &&
            existing == this)
        {
            registry.Remove(id);
        }
    }

    [YarnCommand("highlight")]
    public static void Highlight(string targetId)
    {
        if (!TryGet(targetId, out StoryGlow glow))
            return;

        glow.Play();
    }

    [YarnCommand("unhighlight")]
    public static void Unhighlight(string targetId)
    {
        if (!TryGet(targetId, out StoryGlow glow))
            return;

        glow.StopPulse();
    }

    static bool TryGet(string targetId, out StoryGlow glow)
    {
        glow = null;

        if (string.IsNullOrEmpty(targetId))
        {
            Debug.LogWarning("StoryGlow command is missing an id.");
            return false;
        }

        if (!registry.TryGetValue(targetId, out glow) || glow == null)
        {
            Debug.LogWarning("StoryGlow is not active: " + targetId);
            return false;
        }

        return true;
    }

    void Play()
    {
        StopPulse();
        EnsureSlots();

        if (slots == null || slots.Length == 0)
        {
            Debug.LogWarning(
                "StoryGlow has no outline or emission material: " + id,
                this
            );
            return;
        }

        Sequence sequence = DOTween.Sequence();
        int joins = 0;

        foreach (GlowSlot slot in slots)
        {
            if (slot.material == null)
                continue;

            if (slot.mode == GlowMode.Outline)
            {
                sequence.Join(
                    slot.material
                        .DOColor(Gold, OutlineColorId, PulseDuration)
                        .SetEase(Ease.InOutSine)
                );

                if (slot.hasWidth)
                {
                    sequence.Join(
                        slot.material
                            .DOFloat(
                                slot.originalWidth + WidthBoost,
                                OutlineWidthId,
                                PulseDuration
                            )
                            .SetEase(Ease.InOutSine)
                    );
                }

                joins++;
            }
            else if (slot.mode == GlowMode.Emission)
            {
                slot.material.EnableKeyword("_EMISSION");
                slot.material.globalIlluminationFlags =
                    MaterialGlobalIlluminationFlags.RealtimeEmissive;

                sequence.Join(
                    slot.material
                        .DOColor(EmissionGold, EmissionColorId, PulseDuration)
                        .SetEase(Ease.InOutSine)
                );

                joins++;
            }
        }

        if (joins == 0)
        {
            sequence.Kill();
            return;
        }

        sequence.SetLoops(-1, LoopType.Yoyo);
        pulse = sequence;
        pulsing = true;
    }

    void StopPulse()
    {
        if (pulse != null)
        {
            pulse.Kill();
            pulse = null;
        }

        if (!pulsing || slots == null)
            return;

        pulsing = false;

        foreach (GlowSlot slot in slots)
        {
            if (slot.material == null)
                continue;

            if (slot.mode == GlowMode.Outline)
            {
                slot.material.SetColor(OutlineColorId, slot.originalOutline);
                if (slot.hasWidth)
                    slot.material.SetFloat(OutlineWidthId, slot.originalWidth);
            }
            else if (slot.mode == GlowMode.Emission)
            {
                slot.material.SetColor(EmissionColorId, slot.originalEmission);
                slot.material.globalIlluminationFlags = slot.giFlags;

                if (slot.emissionWasEnabled)
                    slot.material.EnableKeyword("_EMISSION");
                else
                    slot.material.DisableKeyword("_EMISSION");
            }
        }
    }

    void EnsureSlots()
    {
        if (slots != null)
            return;

        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        List<GlowSlot> found = new List<GlowSlot>();
        HashSet<int> seen = new HashSet<int>();

        foreach (Renderer renderer in renderers)
        {
            if (renderer is ParticleSystemRenderer ||
                renderer is TrailRenderer ||
                renderer is LineRenderer)
                continue;

            StoryGlow owner = renderer.GetComponentInParent<StoryGlow>();
            if (owner != null && owner != this)
                continue;

            Material[] shared = renderer.sharedMaterials;
            Material[] instanced = renderer.materials;

            int count = Mathf.Min(shared.Length, instanced.Length);
            for (int i = 0; i < count; i++)
            {
                Material source = shared[i];
                Material material = instanced[i];
                if (source == null || material == null)
                    continue;

                if (!seen.Add(material.GetInstanceID()))
                    continue;

                GlowSlot slot = new GlowSlot { material = material };

                if (source.HasProperty(OutlineColorId))
                {
                    slot.mode = GlowMode.Outline;
                    slot.originalOutline = source.GetColor(OutlineColorId);
                    slot.hasWidth = source.HasProperty(OutlineWidthId);
                    if (slot.hasWidth)
                        slot.originalWidth = source.GetFloat(OutlineWidthId);
                }
                else if (source.HasProperty(EmissionColorId))
                {
                    slot.mode = GlowMode.Emission;
                    slot.originalEmission = source.GetColor(EmissionColorId);
                    slot.emissionWasEnabled =
                        material.IsKeywordEnabled("_EMISSION");
                    slot.giFlags = material.globalIlluminationFlags;
                }
                else
                {
                    continue;
                }

                found.Add(slot);
            }
        }

        slots = found.ToArray();
    }
}
