using System.Collections.Generic;
using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public IngredientSO itemData;
    public GameObject promptUI;
    public bool persistentGlow;
    public Color nearbyColor = new Color(1f, 0.75f, 0.3f, 1f);

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    struct Tint
    {
        public Renderer renderer;
        public int materialIndex;
        public Color original;
    }

    Tint[] tints = new Tint[0];

    void Awake()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        List<Tint> found = new List<Tint>();

        foreach (Renderer renderer in renderers)
        {
            Material[] shared = renderer.sharedMaterials;
            for (int i = 0; i < shared.Length; i++)
            {
                Material material = shared[i];
                if (material == null || !material.HasProperty(BaseColorId))
                    continue;

                found.Add(new Tint
                {
                    renderer = renderer,
                    materialIndex = i,
                    original = material.GetColor(BaseColorId)
                });
            }
        }

        tints = found.ToArray();
    }

    public void PickUp()
    {
        Debug.Log("PickUp called on: " + gameObject.name);

        if (IngredientBarUI.Instance != null)
        {
            bool added = IngredientBarUI.Instance.AddItem(itemData);

            if (added)
            {
                ShowPrompt(false);
                if (IngredientGoal.Instance != null)
                    IngredientGoal.Instance.NotifyPickup();
                Destroy(gameObject);
            }
        }
        else
        {
            Debug.LogWarning("IngredientBarUI.Instance is null");
        }
    }

    public void ShowPrompt(bool show)
    {
        if (promptUI != null)
        {
            promptUI.SetActive(show);
        }
    }

    public void SetNearby(bool nearby)
    {
        if (persistentGlow || tints == null)
            return;

        foreach (Tint tint in tints)
        {
            if (tint.renderer == null)
                continue;

            Material[] materials = tint.renderer.materials;
            if (tint.materialIndex >= materials.Length ||
                materials[tint.materialIndex] == null)
                continue;

            materials[tint.materialIndex].SetColor(
                BaseColorId,
                nearby ? nearbyColor : tint.original
            );
        }
    }
}
