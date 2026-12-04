using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Configures ProjectSettings and Scene CanvasScalers for portrait phone screens with auto-resizing.
/// </summary>
public static class PhoneScreenSetup
{
    [MenuItem("Tools/Apply Phone Auto-Resize Settings")]
    public static void Apply()
    {
        // 1. Lock to Portrait phone settings & set Windows Standalone portrait window
        PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = true;
        PlayerSettings.allowedAutorotateToLandscapeLeft = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = false;
        PlayerSettings.defaultScreenWidth = 540;
        PlayerSettings.defaultScreenHeight = 960;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        AssetDatabase.SaveAssets();

        string previousScenePath = SceneManager.GetActiveScene().path;

        // 2. Update ScreenSpace Canvases in both scenes to ScaleWithScreenSize (Expand)
        UpdateSceneCanvases("Assets/Sceen/sceen.unity", new Vector2(480f, 854f));
        UpdateSceneCanvases("Assets/Sceen/mainlv.unity", new Vector2(800f, 1422f));

        if (!string.IsNullOrEmpty(previousScenePath) && System.IO.File.Exists(previousScenePath))
        {
            EditorSceneManager.OpenScene(previousScenePath, OpenSceneMode.Single);
        }

        Debug.Log("[PhoneScreenSetup] Applied phone-only target, Portrait orientation, and auto-resize CanvasScalers to sceen.unity and mainlv.unity.");
    }

    [MenuItem("Tools/Remove Online UI Buttons")]
    public static void RemoveOnlineUIButtons()
    {
        string scenePath = "Assets/Sceen/mainlv.unity";
        if (!System.IO.File.Exists(scenePath))
        {
            Debug.LogWarning($"[PhoneScreenSetup] Scene not found: {scenePath}");
            return;
        }

        string previousScenePath = SceneManager.GetActiveScene().path;
        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        var targetsToDestroy = new System.Collections.Generic.HashSet<GameObject>();
        string[] onlineLabels = { "Daily Video", "More Games", "Log in", "Facebook" };

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Button btn in root.GetComponentsInChildren<Button>(true))
            {
                bool isOnlineButton = false;

                // Check onClick listeners targeting fb or BuyADS
                int eventCount = btn.onClick.GetPersistentEventCount();
                for (int i = 0; i < eventCount; i++)
                {
                    Object target = btn.onClick.GetPersistentTarget(i);
                    if (target is fb || target is BuyADS)
                    {
                        isOnlineButton = true;
                        break;
                    }
                }

                // Check child Text labels matching online buttons
                if (!isOnlineButton)
                {
                    foreach (Text txt in btn.GetComponentsInChildren<Text>(true))
                    {
                        if (string.IsNullOrEmpty(txt.text)) continue;
                        foreach (string label in onlineLabels)
                        {
                            if (txt.text.IndexOf(label, System.StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                isOnlineButton = true;
                                break;
                            }
                        }
                        if (isOnlineButton) break;
                    }
                }

                if (isOnlineButton)
                {
                    targetsToDestroy.Add(btn.gameObject);
                }
            }
        }

        int removedCount = 0;
        foreach (GameObject go in targetsToDestroy)
        {
            if (go != null)
            {
                Undo.DestroyObjectImmediate(go);
                removedCount++;
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        if (!string.IsNullOrEmpty(previousScenePath) && System.IO.File.Exists(previousScenePath) && previousScenePath != scenePath)
        {
            EditorSceneManager.OpenScene(previousScenePath, OpenSceneMode.Single);
        }

        Debug.Log($"[PhoneScreenSetup] Removed {removedCount} online UI button(s) from {scenePath}.");
    }

    private static void UpdateSceneCanvases(string scenePath, Vector2 referenceResolution)
    {
        if (!System.IO.File.Exists(scenePath))
        {
            Debug.LogWarning($"[PhoneScreenSetup] Scene not found: {scenePath}");
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        int updatedCount = 0;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            CanvasScaler[] scalers = root.GetComponentsInChildren<CanvasScaler>(true);
            foreach (CanvasScaler scaler in scalers)
            {
                Canvas canvas = scaler.GetComponent<Canvas>();
                if (canvas != null && canvas.renderMode == RenderMode.WorldSpace)
                {
                    continue;
                }

                Undo.RecordObject(scaler, "Configure Phone Auto-Resize CanvasScaler");
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = referenceResolution;
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
                EditorUtility.SetDirty(scaler);
                updatedCount++;
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[PhoneScreenSetup] Updated {updatedCount} ScreenSpace CanvasScaler(s) in {scenePath} to {referenceResolution.x}x{referenceResolution.y} (Expand).");
    }
}
