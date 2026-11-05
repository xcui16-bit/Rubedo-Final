// using System;
// using System.Diagnostics;
// using System.IO;
// using System.Reflection;
// using System.Text;
// using Invector.vCharacterController;
// using TMPro;
// using UnityEditor;
// using UnityEditor.SceneManagement;
// using UnityEngine;
// using UnityEngine.EventSystems;
// using UnityEngine.InputSystem;
// using UnityEngine.InputSystem.LowLevel;
// using UnityEngine.SceneManagement;
// using UnityEngine.UI;

// [InitializeOnLoad]
// public static class RecipeBookUISceneSetup
// {
//     const string ScenePath = "Assets/Scenes/AlchemyWheelPrototype.unity";
//     const string PhaseKey = "RecipeBookUI_Phase_v2";
//     const string EventCountKey = "RecipeBookUI_EventCount_v2";

//     static int frame;
//     static int step;
//     static bool playHooked;
//     static Check check;
//     static RecipeBookUI book;
//     static TableInteract table;
//     static vThirdPersonInput input;

//     static RecipeBookUISceneSetup()
//     {
//         EditorApplication.delayCall += Tick;
//     }

//     static void Tick()
//     {
//         if (EditorApplication.isCompiling)
//         {
//             EditorApplication.delayCall += Tick;
//             return;
//         }

//         var phase = SessionState.GetString(PhaseKey, "");
//         if (phase == "done" || phase == "failed")
//             return;

//         if (phase == "verifying")
//         {
//             if (EditorApplication.isPlaying)
//             {
//                 if (!playHooked)
//                 {
//                     playHooked = true;
//                     frame = 0;
//                     step = 0;
//                     check = new Check();
//                     EditorApplication.update += PlayUpdate;
//                 }
//                 return;
//             }

//             if (!EditorApplication.isPlayingOrWillChangePlaymode)
//             {
//                 int attempts = SessionState.GetInt(PhaseKey + "_attempts", 0) + 1;
//                 SessionState.SetInt(PhaseKey + "_attempts", attempts);
//                 if (attempts > 2)
//                 {
//                     SessionState.SetString(PhaseKey, "failed");
//                     //Debug.LogError("RecipeBookUI verification aborted after repeated play-mode attempts.");
//                     return;
//                 }

//                 EditorApplication.EnterPlaymode();
//             }

//             EditorApplication.delayCall += Tick;
//             return;
//         }

//         if (EditorApplication.isPlayingOrWillChangePlaymode)
//         {
//             EditorApplication.delayCall += Tick;
//             return;
//         }

//         try
//         {
//             BuildIfNeeded();
//             SessionState.SetInt(EventCountKey, UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length);
//             SessionState.SetString(PhaseKey, "verifying");
//             EditorApplication.delayCall += Tick;
//         }
//         catch (Exception ex)
//         {
//             SessionState.SetString(PhaseKey, "failed");
//             //Debug.LogError("RecipeBookUI setup failed: " + ex);
//         }
//     }

//     static void BuildIfNeeded()
//     {
//         if (PrefabStageUtility.GetCurrentPrefabStage() != null)
//             throw new InvalidOperationException("Close the prefab stage before adding RecipeBookUI.");

//         var previous = EditorSceneManager.GetActiveScene();
//         var scene = EditorSceneManager.GetSceneByPath(ScenePath);
//         if (!scene.IsValid() || !scene.isLoaded)
//             scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);

//         EditorSceneManager.SetActiveScene(scene);

//         if (GameObject.Find("RecipeBookUI") != null)
//         {
//             if (previous.IsValid() && previous.isLoaded && previous != scene)
//                 EditorSceneManager.SetActiveScene(previous);
//             return;
//         }

//         var player = GameObject.FindGameObjectWithTag("Player");
//         if (player == null)
//             throw new InvalidOperationException("Player was not found in AlchemyWheelPrototype.");

//         var playerInput = player.GetComponent<vThirdPersonInput>();
//         if (playerInput == null)
//             throw new InvalidOperationException("vThirdPersonInput was not found on the player.");

//         var sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
//         var resources = new TMP_DefaultControls.Resources { standard = sprite };

//         var canvasGo = new GameObject("RecipeBookUI", typeof(RectTransform));
//         canvasGo.layer = 5;
//         var canvas = canvasGo.AddComponent<Canvas>();
//         canvas.renderMode = RenderMode.ScreenSpaceOverlay;
//         canvas.sortingOrder = 1;
//         canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1
//             | AdditionalCanvasShaderChannels.Normal
//             | AdditionalCanvasShaderChannels.Tangent;

//         var scaler = canvasGo.AddComponent<CanvasScaler>();
//         scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
//         scaler.referenceResolution = new Vector2(1920f, 1080f);
//         scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
//         scaler.matchWidthOrHeight = 0.5f;
//         canvasGo.AddComponent<GraphicRaycaster>();

//         var canvasRect = canvasGo.GetComponent<RectTransform>();
//         canvasRect.anchorMin = Vector2.zero;
//         canvasRect.anchorMax = Vector2.one;
//         canvasRect.offsetMin = Vector2.zero;
//         canvasRect.offsetMax = Vector2.zero;
//         canvasRect.pivot = new Vector2(0.5f, 0.5f);
//         canvasRect.localScale = Vector3.one;

//         var bookButton = CreateButton(
//             "BookIcon",
//             "Book",
//             canvasGo.transform,
//             resources,
//             new Vector2(-40f, -40f),
//             new Vector2(160f, 64f),
//             new Color(0.75f, 0.48f, 0.14f, 1f));
//         var bookRect = bookButton.GetComponent<RectTransform>();
//         bookRect.anchorMin = bookRect.anchorMax = new Vector2(1f, 1f);
//         bookRect.pivot = new Vector2(1f, 1f);
//         bookRect.anchoredPosition = new Vector2(-40f, -40f);

//         var panel = new GameObject("BookPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
//         panel.layer = 5;
//         panel.transform.SetParent(canvasGo.transform, false);
//         var panelImage = panel.GetComponent<Image>();
//         panelImage.sprite = sprite;
//         panelImage.type = Image.Type.Sliced;
//         panelImage.color = new Color(0.12f, 0.08f, 0.05f, 0.92f);
//         panelImage.raycastTarget = true;
//         var panelRect = panel.GetComponent<RectTransform>();
//         panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0.5f);
//         panelRect.pivot = new Vector2(0.5f, 0.5f);
//         panelRect.anchoredPosition = Vector2.zero;
//         panelRect.sizeDelta = new Vector2(1100f, 740f);
//         panelRect.localScale = Vector3.one;

//         var pages = new GameObject[4];
//         for (int i = 0; i < 4; i++)
//         {
//             pages[i] = CreatePage("Page" + (i + 1), "Page " + (i + 1), panel.transform);
//             if (i > 0)
//                 pages[i].SetActive(false);
//         }

//         var prev = CreateButton("PrevButton", "Prev", panel.transform, resources, new Vector2(-400f, -300f), new Vector2(180f, 56f), new Color(0.45f, 0.32f, 0.18f, 1f));
//         var next = CreateButton("NextButton", "Next", panel.transform, resources, new Vector2(400f, -300f), new Vector2(180f, 56f), new Color(0.45f, 0.32f, 0.18f, 1f));
//         var close = CreateButton("CloseButton", "Close", panel.transform, resources, new Vector2(460f, 310f), new Vector2(160f, 56f), new Color(0.55f, 0.22f, 0.16f, 1f));
//         prev.interactable = false;

//         var label = CreateLabel(panel.transform);

//         var ui = canvasGo.AddComponent<RecipeBookUI>();
//         ui.bookPanel = panel;
//         ui.pages = pages;
//         ui.bookButton = bookButton;
//         ui.prevButton = prev;
//         ui.nextButton = next;
//         ui.closeButton = close;
//         ui.pageLabel = label;
//         ui.playerInput = playerInput;

//         panel.SetActive(false);
//         EditorUtility.SetDirty(ui);
//         EditorSceneManager.MarkSceneDirty(scene);
//         if (!EditorSceneManager.SaveScene(scene))
//             throw new InvalidOperationException("Failed to save AlchemyWheelPrototype.");

//         if (previous.IsValid() && previous.isLoaded && previous != scene)
//             EditorSceneManager.SetActiveScene(previous);

//         //Debug.Log("RecipeBookUI added to AlchemyWheelPrototype.");
//     }

//     static GameObject CreatePage(string name, string title, Transform parent)
//     {
//         var go = TMP_DefaultControls.CreateText(new TMP_DefaultControls.Resources());
//         go.name = name;
//         go.layer = 5;
//         go.transform.SetParent(parent, false);
//         var rect = go.GetComponent<RectTransform>();
//         rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
//         rect.pivot = new Vector2(0.5f, 0.5f);
//         rect.anchoredPosition = new Vector2(0f, 40f);
//         rect.sizeDelta = new Vector2(900f, 360f);
//         rect.localScale = Vector3.one;

//         var tmp = go.GetComponent<TextMeshProUGUI>();
//         tmp.text = title;
//         tmp.fontSize = 72;
//         tmp.alignment = TextAlignmentOptions.Center;
//         tmp.color = new Color(0.96f, 0.9f, 0.78f, 1f);
//         tmp.raycastTarget = false;
//         return go;
//     }

//     static TextMeshProUGUI CreateLabel(Transform parent)
//     {
//         var go = TMP_DefaultControls.CreateText(new TMP_DefaultControls.Resources());
//         go.name = "PageLabel";
//         go.layer = 5;
//         go.transform.SetParent(parent, false);
//         var rect = go.GetComponent<RectTransform>();
//         rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
//         rect.pivot = new Vector2(0.5f, 0.5f);
//         rect.anchoredPosition = new Vector2(0f, -300f);
//         rect.sizeDelta = new Vector2(220f, 56f);
//         rect.localScale = Vector3.one;

//         var tmp = go.GetComponent<TextMeshProUGUI>();
//         tmp.text = "1 / 4";
//         tmp.fontSize = 32;
//         tmp.alignment = TextAlignmentOptions.Center;
//         tmp.color = new Color(0.96f, 0.9f, 0.78f, 1f);
//         tmp.raycastTarget = false;
//         return tmp;
//     }

//     static Button CreateButton(string name, string label, Transform parent, TMP_DefaultControls.Resources resources, Vector2 position, Vector2 size, Color color)
//     {
//         var buttonGo = TMP_DefaultControls.CreateButton(resources);
//         buttonGo.name = name;
//         buttonGo.layer = 5;
//         buttonGo.transform.SetParent(parent, false);
//         var rect = buttonGo.GetComponent<RectTransform>();
//         rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
//         rect.pivot = new Vector2(0.5f, 0.5f);
//         rect.anchoredPosition = position;
//         rect.sizeDelta = size;
//         rect.localScale = Vector3.one;

//         var image = buttonGo.GetComponent<Image>();
//         image.color = color;
//         image.raycastTarget = true;

//         var tmp = buttonGo.GetComponentInChildren<TextMeshProUGUI>();
//         tmp.text = label;
//         tmp.fontSize = 24;
//         tmp.color = Color.white;
//         tmp.raycastTarget = false;
//         return buttonGo.GetComponent<Button>();
//     }

//     static void PlayUpdate()
//     {
//         if (!EditorApplication.isPlaying)
//             return;

//         frame++;
//         try
//         {
//             if (step == 0)
//             {
//                 if (frame < 8)
//                     return;
//                 if (!BeginChecks())
//                 {
//                     Finish();
//                     return;
//                 }

//                 RunBookSequence();
//                 Press(Key.Escape);
//                 frame = 0;
//                 step = 1;
//                 return;
//             }

//             if (step == 1)
//             {
//                 if (frame < 4)
//                     return;
//                 check.Ok(book.bookPanel != null && !book.bookPanel.activeSelf, "Escape closes the book");
//                 ReleaseKeys();
//                 if (book.bookPanel != null && book.bookPanel.activeSelf)
//                     book.Close();
//                 MovePlayerToTable();
//                 frame = 0;
//                 step = 2;
//                 return;
//             }

//             if (step == 2)
//             {
//                 if (frame < 10)
//                     return;
//                 Press(Key.E);
//                 frame = 0;
//                 step = 3;
//                 return;
//             }

//             if (step == 3)
//             {
//                 if (frame < 4)
//                     return;
//                 if (table.tablePanel == null || !table.tablePanel.activeSelf)
//                 {
//                     SetPlayerInRange();
//                     Press(Key.E);
//                 }

//                 frame = 0;
//                 step = 4;
//                 return;
//             }

//             if (step == 4)
//             {
//                 if (frame < 4)
//                     return;
//                 bool openedByInput = table.tablePanel != null && table.tablePanel.activeSelf;
//                 check.Ok(openedByInput, "E opens the alchemy canvas");
//                 if (!openedByInput)
//                     table.OpenPanel();

//                 check.Ok(table.tablePanel != null && table.tablePanel.activeSelf, "Alchemy canvas is open");
//                 check.Ok(Mathf.Approximately(Time.timeScale, 0f), "Table open sets timeScale to 0");
//                 check.Ok(book.gameObject.activeInHierarchy, "Book canvas stays active while alchemy is open");
//                 check.Ok(book.bookButton != null && book.bookButton.gameObject.activeInHierarchy, "Book icon stays visible while alchemy is open");

//                 float scaleBeforeBook = Time.timeScale;
//                 book.bookButton.onClick.Invoke();
//                 check.Ok(book.bookPanel.activeSelf, "Book opens over the alchemy canvas");
//                 check.Ok(table.tablePanel.activeSelf, "Opening the book leaves the alchemy canvas open");
//                 check.Ok(Mathf.Approximately(Time.timeScale, scaleBeforeBook) && Mathf.Approximately(Time.timeScale, 0f), "Opening the book does not change timeScale");
//                 check.Ok(input != null && !input.enabled, "Player look input is disabled while the book is open over alchemy");

//                 book.closeButton.onClick.Invoke();
//                 check.Ok(!book.bookPanel.activeSelf, "Close hides the book while alchemy stays up");
//                 check.Ok(table.tablePanel.activeSelf, "Closing the book leaves the alchemy canvas open");
//                 check.Ok(Mathf.Approximately(Time.timeScale, 0f), "Closing the book does not set timeScale back to 1");
//                 check.Ok(input != null && input.enabled, "Player look input is restored after closing the book");
//                 Finish();
//             }
//         }
//         catch (Exception ex)
//         {
//             if (check == null)
//                 check = new Check();
//             check.Ok(false, "exception " + ex);
//             Finish();
//         }
//     }

//     static bool BeginChecks()
//     {
//         book = UnityEngine.Object.FindFirstObjectByType<RecipeBookUI>();
//         table = UnityEngine.Object.FindFirstObjectByType<TableInteract>();
//         if (book == null || table == null)
//         {
//             check.Ok(false, "RecipeBookUI and TableInteract exist in play mode");
//             return false;
//         }

//         input = book.playerInput;
//         var canvas = book.GetComponent<Canvas>();
//         var scaler = book.GetComponent<CanvasScaler>();
//         var raycaster = book.GetComponent<GraphicRaycaster>();
//         int eventCount = UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length;

//         check.Ok(book.gameObject.activeInHierarchy, "RecipeBookUI is active at start");
//         check.Ok(canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay, "Render mode is Screen Space Overlay");
//         check.Ok(canvas != null && canvas.sortingOrder == 1, "Sort order is 1");
//         check.Ok(scaler != null && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize, "Scaler uses Scale With Screen Size");
//         check.Ok(scaler != null && scaler.referenceResolution == new Vector2(1920f, 1080f), "Reference resolution is 1920x1080");
//         check.Ok(scaler != null && Mathf.Approximately(scaler.matchWidthOrHeight, 0.5f), "Match width or height is 0.5");
//         check.Ok(raycaster != null, "Graphic Raycaster is present");
//         check.Ok(eventCount == SessionState.GetInt(EventCountKey, -1), "No extra EventSystem was created (" + eventCount + ")");
//         check.Ok(book.transform.Find("BookIcon") != null, "BookIcon exists");
//         check.Ok(book.transform.Find("BookPanel") != null, "BookPanel exists");
//         check.Ok(book.bookPanel != null && !book.bookPanel.activeSelf, "Book panel starts hidden");
//         check.Ok(table.tablePanel != null && !table.tablePanel.activeSelf, "Alchemy canvas starts hidden");
//         check.Ok(book.transform.parent != (table.tablePanel != null ? table.tablePanel.transform : null), "Recipe book is not under CanvasUI");
//         check.Ok(book.pages != null && book.pages.Length == 4, "pages length is 4");
//         check.Ok(input != null && input.enabled, "Player look input starts enabled");
//         check.Ok(Mathf.Approximately(Time.timeScale, 1f), "timeScale starts at 1");

//         var iconText = book.bookButton != null ? book.bookButton.GetComponentInChildren<TextMeshProUGUI>() : null;
//         check.Ok(iconText != null && iconText.text == "Book", "Book icon label is Book");
//         for (int i = 1; i <= 4; i++)
//             check.Ok(book.bookPanel != null && book.bookPanel.transform.Find("Page" + i) != null, "Page" + i + " exists");
//         check.Ok(book.bookPanel != null && book.bookPanel.transform.Find("PrevButton") != null, "PrevButton exists");
//         check.Ok(book.bookPanel != null && book.bookPanel.transform.Find("NextButton") != null, "NextButton exists");
//         check.Ok(book.bookPanel != null && book.bookPanel.transform.Find("CloseButton") != null, "CloseButton exists");
//         check.Ok(book.bookPanel != null && book.bookPanel.transform.Find("PageLabel") != null, "PageLabel exists");
//         return book.bookButton != null && book.bookPanel != null && book.pages != null && book.pages.Length == 4
//             && book.prevButton != null && book.nextButton != null && book.closeButton != null && book.pageLabel != null;
//     }

//     static void RunBookSequence()
//     {
//         book.bookButton.onClick.Invoke();
//         check.Ok(book.bookPanel.activeSelf, "Book button opens the panel");
//         check.Ok(OnlyPage(0), "Open shows page 1 only");
//         check.Ok(book.pageLabel.text == "1 / 4", "Label is 1 / 4 (" + book.pageLabel.text + ")");
//         check.Ok(!book.prevButton.interactable, "Prev is not clickable on page 1");
//         check.Ok(book.nextButton.interactable, "Next is clickable on page 1");
//         check.Ok(input != null && !input.enabled, "Player look input is disabled while the book is open");
//         check.Ok(Cursor.lockState == CursorLockMode.None && Cursor.visible, "Cursor is unlocked and visible");
//         check.Ok(Mathf.Approximately(Time.timeScale, 1f), "Opening the book does not change timeScale");

//         book.nextButton.onClick.Invoke();
//         check.Ok(OnlyPage(1) && book.pageLabel.text == "2 / 4", "Next goes to page 2");
//         check.Ok(book.prevButton.interactable && book.nextButton.interactable, "Both buttons are clickable on page 2");
//         book.nextButton.onClick.Invoke();
//         check.Ok(OnlyPage(2) && book.pageLabel.text == "3 / 4", "Next goes to page 3");

//         book.closeButton.onClick.Invoke();
//         check.Ok(!book.bookPanel.activeSelf, "Close hides the panel");
//         check.Ok(input != null && input.enabled, "Player look input is restored on close");
//         check.Ok(Mathf.Approximately(Time.timeScale, 1f), "Close does not change timeScale");

//         book.bookButton.onClick.Invoke();
//         check.Ok(OnlyPage(2) && book.pageLabel.text == "3 / 4", "Reopen stays on the current page");

//         book.nextButton.onClick.Invoke();
//         check.Ok(OnlyPage(3) && book.pageLabel.text == "4 / 4", "Next goes to page 4");
//         check.Ok(!book.nextButton.interactable && book.prevButton.interactable, "Next is not clickable on page 4");
//         book.nextButton.onClick.Invoke();
//         check.Ok(OnlyPage(3), "Next on the last page stays put");

//         book.prevButton.onClick.Invoke();
//         book.prevButton.onClick.Invoke();
//         book.prevButton.onClick.Invoke();
//         check.Ok(OnlyPage(0) && book.pageLabel.text == "1 / 4", "Prev returns to page 1");
//         check.Ok(!book.prevButton.interactable, "Prev is not clickable on page 1 again");
//         book.prevButton.onClick.Invoke();
//         check.Ok(OnlyPage(0), "Prev on the first page stays put");
//         check.Ok(book.bookPanel.activeSelf, "Book is still open before Escape");
//     }

//     static bool OnlyPage(int index)
//     {
//         if (book.pages == null || book.pages.Length != 4)
//             return false;
//         for (int i = 0; i < book.pages.Length; i++)
//         {
//             if (book.pages[i] == null)
//                 return false;
//             if (book.pages[i].activeSelf != (i == index))
//                 return false;
//         }

//         return true;
//     }

//     static void MovePlayerToTable()
//     {
//         if (input == null || table == null)
//             return;

//         var col = table.GetComponent<Collider>();
//         if (col == null)
//             return;

//         Vector3 dest = col.bounds.center - Vector3.up * 0.95f;
//         var body = input.GetComponent<Rigidbody>();
//         if (body != null)
//         {
//             body.linearVelocity = Vector3.zero;
//             body.position = dest;
//         }

//         input.transform.position = dest;
//         Physics.SyncTransforms();
//     }

//     static void SetPlayerInRange()
//     {
//         var field = typeof(TableInteract).GetField("playerInRange", BindingFlags.Instance | BindingFlags.NonPublic);
//         if (field != null)
//             field.SetValue(table, true);
//     }

//     static void FocusGameView()
//     {
//         var gameViewType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
//         if (gameViewType == null)
//             return;
//         EditorWindow.GetWindow(gameViewType, false, null, false).Focus();
//     }

//     static void Press(Key key)
//     {
//         FocusGameView();
//         string code = key == Key.Escape ? "53" : "14";
//         var start = new ProcessStartInfo
//         {
//             FileName = "/usr/bin/osascript",
//             Arguments = "-e \"tell application \\\"Unity\\\" to activate\" -e \"delay 0.15\" -e \"tell application \\\"System Events\\\" to key code " + code + "\"",
//             UseShellExecute = false,
//             CreateNoWindow = true
//         };
//         using (var process = Process.Start(start))
//         {
//             if (process != null)
//                 process.WaitForExit(4000);
//         }
//     }

//     static void ReleaseKeys()
//     {
//     }

//     static void Finish()
//     {
//         EditorApplication.update -= PlayUpdate;
//         string report = check != null ? check.Report() : "no checks";
//         string path = Path.Combine(Directory.GetCurrentDirectory(), "Temp/RecipeBookVerify.txt");
//         Directory.CreateDirectory(Path.GetDirectoryName(path));
//         File.WriteAllText(path, report);
//         //Debug.Log(report);
//         SessionState.SetString(PhaseKey, check != null && check.fail == 0 ? "done" : "failed");
//         if (EditorApplication.isPlaying)
//             EditorApplication.ExitPlaymode();
//     }

//     sealed class Check
//     {
//         public int pass;
//         public int fail;
//         readonly StringBuilder sb = new StringBuilder();

//         public void Ok(bool condition, string message)
//         {
//             if (condition)
//             {
//                 pass++;
//                 sb.AppendLine("PASS " + message);
//             }
//             else
//             {
//                 fail++;
//                 sb.AppendLine("FAIL " + message);
//             }
//         }

//         public string Report()
//         {
//             sb.Insert(0, "RecipeBookUI " + pass + " passed, " + fail + " failed" + Environment.NewLine);
//             return sb.ToString();
//         }
//     }
// }
