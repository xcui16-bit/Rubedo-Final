using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

[InitializeOnLoad]
public static class AlchemyWheelPrototypeSceneBuilder
{
    const string ScenePath = "Assets/Scenes/AlchemyWheelPrototype.unity";
    const string SampleScenePath = "Assets/Scenes/SampleScene.unity";
    const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
    const string ImportFlag = "AlchemyWheel_ImportingTMP";

    static AlchemyWheelPrototypeSceneBuilder()
    {
        EditorApplication.delayCall += TryAutoSetup;
    }

    [MenuItem("Rubedo/Setup Alchemy Wheel Prototype Scene")]
    public static void SetupFromMenu()
    {
        EnsureTmpThenBuild(forceRebuild: true);
    }

    static void TryAutoSetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;
        if (EditorApplication.isCompiling)
        {
            EditorApplication.delayCall += TryAutoSetup;
            return;
        }

        if (File.Exists(ScenePath))
        {
            // EnsureStartupScene();
            return;
        }

        EnsureTmpThenBuild(forceRebuild: false);
    }

    static void EnsureTmpThenBuild(bool forceRebuild)
    {
        if (!File.Exists(TmpSettingsPath))
        {
            if (SessionState.GetBool(ImportFlag, false))
                return;

            SessionState.SetBool(ImportFlag, true);
            SessionState.SetBool("AlchemyWheel_ForceRebuild", forceRebuild);
            AssetDatabase.importPackageCompleted += OnTmpImported;
            TMP_PackageResourceImporter.ImportResources(true, false, false);
            return;
        }

        BuildScene(forceRebuild);
    }

    static void OnTmpImported(string packageName)
    {
        AssetDatabase.importPackageCompleted -= OnTmpImported;
        SessionState.SetBool(ImportFlag, false);
        bool force = SessionState.GetBool("AlchemyWheel_ForceRebuild", false);
        EditorApplication.delayCall += () => BuildScene(force);
    }

    static void BuildScene(bool forceRebuild)
    {
        if (!forceRebuild && File.Exists(ScenePath))
            return;

        if (!File.Exists(SampleScenePath))
        {
            //Debug.LogError("SampleScene is missing; cannot create Alchemy Wheel prototype scene.");
            return;
        }

        if (File.Exists(ScenePath))
            AssetDatabase.DeleteAsset(ScenePath);

        if (!AssetDatabase.CopyAsset(SampleScenePath, ScenePath))
        {
            //Debug.LogError("Failed to copy SampleScene into AlchemyWheelPrototype.");
            return;
        }

        AssetDatabase.Refresh();
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        var canvas = CreateCanvas();
        CreateEventSystem();
        var prototype = CreateAlchemyManager();
        BuildUi(canvas, prototype);
        WireButtons(canvas, prototype);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        // EnsureStartupScene();
        Debug.Log("Alchemy Wheel Prototype scene created at " + ScenePath);
    }

    // static void EnsureStartupScene()
    // {
    //     var scenes = new List<EditorBuildSettingsScene>();
    //     var listed = false;
    //     foreach (var existing in EditorBuildSettings.scenes)
    //     {
    //         if (existing.path == ScenePath)
    //         {
    //             listed = true;
    //             continue;
    //         }

    //         scenes.Add(existing);
    //     }

    //     scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
    //     bool alreadyFirst = listed
    //         && EditorBuildSettings.scenes.Length > 0
    //         && EditorBuildSettings.scenes[0].enabled
    //         && EditorBuildSettings.scenes[0].path == ScenePath;

    //     if (!alreadyFirst)
    //         EditorBuildSettings.scenes = scenes.ToArray();

    //     var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
    //     if (sceneAsset != null && EditorSceneManager.playModeStartScene != sceneAsset)
    //         EditorSceneManager.playModeStartScene = sceneAsset;
    // }

    static Canvas CreateCanvas()
    {
        var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.layer = 5;
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    static void CreateEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null)
            return;

        var eventSystemGo = new GameObject("EventSystem");
        eventSystemGo.AddComponent<EventSystem>();
        eventSystemGo.AddComponent<InputSystemUIInputModule>();
    }

    static AlchemyWheelPrototype CreateAlchemyManager()
    {
        var manager = new GameObject("AlchemyManager");
        return manager.AddComponent<AlchemyWheelPrototype>();
    }

    static void BuildUi(Canvas canvas, AlchemyWheelPrototype prototype)
    {
        
var root = canvas.transform;

var sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>(
    "UI/Skin/UISprite.psd"
);

var resources = new TMP_DefaultControls.Resources
{
    standard = sprite
};

// =============================
// ALCHEMY WHEEL
// =============================

var wheel = CreateImage(
    "WheelImage",
    root,
    new Color(0.28f, 0.18f, 0.10f, 1f),
    sprite
);

wheel.raycastTarget = false;

SetRect(
    wheel.rectTransform,
    Vector2.zero,
    new Vector2(560f, 560f)
);


// =============================
// FOUR ELEMENT SLOTS
// =============================

// Fire - Top
CreatePositionButton(
    "FireButton",
    "Fire",
    root,
    resources,
    new Vector2(0f, 180f),
    new Vector2(180f, 72f)
);

// Air - Left
CreatePositionButton(
    "AirButton",
    "Air",
    root,
    resources,
    new Vector2(-180f, 0f),
    new Vector2(180f, 72f)
);

// Water - Bottom
CreatePositionButton(
    "WaterButton",
    "Water",
    root,
    resources,
    new Vector2(0f, -180f),
    new Vector2(180f, 72f)
);

// Earth - Right
CreatePositionButton(
    "EarthButton",
    "Earth",
    root,
    resources,
    new Vector2(180f, 0f),
    new Vector2(180f, 72f)
);


// =============================
// INGREDIENT PANEL
// =============================

var ingredientPanel = CreatePanel(
    "IngredientPanel",
    root,
    new Vector2(-500f, 40f),
    new Vector2(260f, 250f)
);

CreateLabeledButton(
    "HerbButton",
    "Herb",
    ingredientPanel.transform,
    resources,
    new Vector2(0f, 80f)
);

CreateLabeledButton(
    "WaterIngredientButton",
    "Water",
    ingredientPanel.transform,
    resources,
    new Vector2(0f, 0f)
);

CreateLabeledButton(
    "SaltButton",
    "Salt",
    ingredientPanel.transform,
    resources,
    new Vector2(0f, -80f)
);


// =============================
// REACTION BUTTONS
// =============================

CreateLabeledButton(
    "HeatButton",
    "Heat",
    root,
    resources,
    new Vector2(500f, 110f),
    new Vector2(220f, 56f)
);

CreateLabeledButton(
    "DistillButton",
    "Distill",
    root,
    resources,
    new Vector2(500f, 40f),
    new Vector2(220f, 56f)
);

CreateLabeledButton(
    "GrindButton",
    "Grind",
    root,
    resources,
    new Vector2(500f, -30f),
    new Vector2(220f, 56f)
);

CreateLabeledButton(
    "CombineButton",
    "Combine",
    root,
    resources,
    new Vector2(500f, -110f),
    new Vector2(220f, 56f)
);

CreateLabeledButton(
    "ResetButton",
    "Reset",
    root,
    resources,
    new Vector2(500f, -180f),
    new Vector2(220f, 56f)
);


// =============================
// STATUS PANEL
// =============================

var statusPanel = CreatePanel(
    "StatusPanel",
    root,
    new Vector2(0f, -420f),
    new Vector2(1400f, 180f)
);

var fireText = CreateStatusText(
    "FireText",
    statusPanel.transform,
    new Vector2(-450f, 50f)
);

var airText = CreateStatusText(
    "AirText",
    statusPanel.transform,
    new Vector2(-150f, 50f)
);

var waterText = CreateStatusText(
    "WaterText",
    statusPanel.transform,
    new Vector2(150f, 50f)
);

var earthText = CreateStatusText(
    "EarthText",
    statusPanel.transform,
    new Vector2(450f, 50f)
);

var selectedText = CreateStatusText(
    "SelectedText",
    statusPanel.transform,
    new Vector2(-200f, 0f)
);

var reactionText = CreateStatusText(
    "ReactionText",
    statusPanel.transform,
    new Vector2(200f, 0f)
);

var resultText = CreateStatusText(
    "ResultText",
    statusPanel.transform,
    new Vector2(0f, -50f),
    28f,
    1100f
);

resultText.textWrappingMode = TextWrappingModes.NoWrap;



// BIND ALCHEMY WHEEL UI

var wheelUI = prototype.GetComponent<AlchemyWheelUI>();

if (wheelUI == null)
{
    Debug.LogError(
        "AlchemyWheelUI component not found!"
    );
    return;
}

var serialized = new SerializedObject(wheelUI);

serialized.FindProperty("fireText").objectReferenceValue =
    fireText;

serialized.FindProperty("airText").objectReferenceValue =
    airText;

serialized.FindProperty("waterText").objectReferenceValue =
    waterText;

serialized.FindProperty("earthText").objectReferenceValue =
    earthText;

serialized.FindProperty("selectedText").objectReferenceValue =
    selectedText;

serialized.FindProperty("reactionText").objectReferenceValue =
    reactionText;

serialized.FindProperty("resultText").objectReferenceValue =
    resultText;

serialized.FindProperty("wheelImage").objectReferenceValue =
    wheel;

serialized.ApplyModifiedPropertiesWithoutUndo();

    }

    static void WireButtons(Canvas canvas, AlchemyWheelPrototype prototype)
    {
     
        // Ingredient Selection
        Bind(canvas, "HerbButton", prototype.SelectHerb);
        Bind(canvas, "WaterIngredientButton", prototype.SelectWater);
        Bind(canvas, "SaltButton", prototype.SelectSalt);

        // Four Element Slots
        Bind(canvas, "FireButton", prototype.PlaceFire);
        Bind(canvas, "AirButton", prototype.PlaceAir);
        Bind(canvas, "WaterButton", prototype.PlaceWater);
        Bind(canvas, "EarthButton", prototype.PlaceEarth);

        // Reactions
        Bind(canvas, "HeatButton", prototype.SelectHeat);

        // Combine & Reset
        Bind(canvas, "CombineButton", prototype.Combine);
        Bind(canvas, "ResetButton", prototype.ResetWheel);

    }

    static void Bind(Canvas canvas, string name, UnityEngine.Events.UnityAction action)
    {
        var transform = canvas.transform.Find(name) ?? FindDeep(canvas.transform, name);
        var button = transform.GetComponent<Button>();
        while (button.onClick.GetPersistentEventCount() > 0)
            UnityEventTools.RemovePersistentListener(button.onClick, 0);
        UnityEventTools.AddVoidPersistentListener(button.onClick, action);
        EditorUtility.SetDirty(button);
    }

    static Transform FindDeep(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
                return child;
            var nested = FindDeep(child, name);
            if (nested != null)
                return nested;
        }

        return null;
    }

    static GameObject CreatePanel(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var go = CreateUiObject(name, parent);
        var image = go.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.35f);
        image.raycastTarget = false;
        SetRect(go.GetComponent<RectTransform>(), position, size);
        return go;
    }

    static Image CreateImage(string name, Transform parent, Color color, Sprite sprite)
    {
        var go = CreateUiObject(name, parent);
        var image = go.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.type = Image.Type.Sliced;
        return image;
    }

    static void CreatePositionButton(string name, string label, Transform parent, TMP_DefaultControls.Resources resources, Vector2 position, Vector2 size)
    {
        var buttonGo = TMP_DefaultControls.CreateButton(resources);
        buttonGo.name = name;
        buttonGo.layer = 5;
        buttonGo.transform.SetParent(parent, false);
        SetRect(buttonGo.GetComponent<RectTransform>(), position, size);

        var image = buttonGo.GetComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.22f);
        image.raycastTarget = true;

        var tmp = buttonGo.GetComponentInChildren<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 24;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
    }

    static void CreateLabeledButton(string name, string label, Transform parent, TMP_DefaultControls.Resources resources, Vector2 position, Vector2 size = default)
    {
        if (size == default)
            size = new Vector2(220f, 56f);

        var buttonGo = TMP_DefaultControls.CreateButton(resources);
        buttonGo.name = name;
        buttonGo.layer = 5;
        buttonGo.transform.SetParent(parent, false);
        SetRect(buttonGo.GetComponent<RectTransform>(), position, size);

        var tmp = buttonGo.GetComponentInChildren<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 24;
        tmp.color = Color.white;
        tmp.raycastTarget = false;

        var image = buttonGo.GetComponent<Image>();
        image.color = new Color(0.45f, 0.32f, 0.18f, 1f);
    }

    static TextMeshProUGUI CreateStatusText(string name, Transform parent, Vector2 position, float fontSize = 22f, float width = 420f)
    {
        var go = TMP_DefaultControls.CreateText(new TMP_DefaultControls.Resources());
        go.name = name;
        go.layer = 5;
        go.transform.SetParent(parent, false);
        SetRect(go.GetComponent<RectTransform>(), position, new Vector2(width, 40f));

        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.fontSize = fontSize;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        tmp.text = name;
        return tmp;
    }

    static GameObject CreateUiObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        return go;
    }

    static void SetRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;
    }
}
