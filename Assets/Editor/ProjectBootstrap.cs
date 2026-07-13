using System.IO;
using DoorwayToPlay.Core;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DoorwayToPlay.EditorTools
{
    /// <summary>
    /// Generates every scene, prefab and asset the game needs, so nothing has
    /// to be hand-authored in the editor. Idempotent: safe to run again after
    /// script changes. Also runnable headless:
    ///   Unity -batchmode -executeMethod DoorwayToPlay.EditorTools.ProjectBootstrap.Bootstrap
    /// </summary>
    public static class ProjectBootstrap
    {
        const string ScenesFolder = "Assets/Scenes";
        const string PrefabsFolder = "Assets/Prefabs";
        const string SettingsFolder = "Assets/Settings";
        const string MaterialsFolder = "Assets/Prefabs/Materials";
        const string ConfigPath = SettingsFolder + "/SteamConfig.asset";
        const string DoorPrefabPath = PrefabsFolder + "/DoorPrefab.prefab";
        const string SegmentPrefabPath = PrefabsFolder + "/CorridorSegment.prefab";
        const string MainMenuScenePath = ScenesFolder + "/MainMenu.unity";
        const string CorridorScenePath = ScenesFolder + "/Corridor.unity";

        static readonly Color DarkBlue = Hex("#0A0F1F");
        static readonly Color NeonCyan = Hex("#00E5FF");
        static readonly Color White = Color.white;
        static readonly Color PanelBg = new Color(0.07f, 0.09f, 0.17f, 0.85f);

        [MenuItem("Tools/DoorwayToPlay/Bootstrap Project")]
        public static void Bootstrap()
        {
            EnsureFolders();
            EnsureTmpEssentials();

            SteamConfig config = EnsureConfig();
            Material wallMat = EnsureMaterial("Wall", DarkBlue, false);
            Material floorMat = EnsureMaterial("Floor", new Color(0.03f, 0.04f, 0.08f), false);
            Material doorMat = EnsureMaterial("Door", new Color(0.05f, 0.12f, 0.22f), false);
            Material glowMat = EnsureMaterial("Glow", NeonCyan, true);

            BuildDoorPrefab(config, wallMat, doorMat, glowMat);
            BuildSegmentPrefab(wallMat, floorMat, glowMat);
            BuildMainMenuScene(config);
            BuildCorridorScene(config);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(CorridorScenePath, true)
            };
            PlayerSettings.productName = "DoorwayToPlay";

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("DoorwayToPlay bootstrap complete.");
        }

        // ---------------------------------------------------------------- setup

        static void EnsureFolders()
        {
            EnsureFolder("Assets", "Scenes");
            EnsureFolder("Assets", "Prefabs");
            EnsureFolder("Assets", "Settings");
            EnsureFolder(PrefabsFolder, "Materials");
        }

        static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name))
                AssetDatabase.CreateFolder(parent, name);
        }

        // ImportPackage is asynchronous — it needs an editor tick that never
        // arrives inside a single -executeMethod pass (spec B1/V11). Headless
        // runs must import essentials in a prior CLI phase via -importPackage;
        // this call only helps interactive editor sessions, where the import
        // completes on the next tick and a bootstrap re-run succeeds.
        static void EnsureTmpEssentials()
        {
            if (AssetDatabase.IsValidFolder("Assets/TextMesh Pro"))
                return;
            string package = Path.Combine(TMPro.EditorUtilities.TMP_EditorUtility.packageFullPath,
                "Package Resources/TMP Essential Resources.unitypackage");
            if (File.Exists(package))
                AssetDatabase.ImportPackage(package, false);
            else
                Debug.LogWarning($"TMP essentials package not found at {package}");
        }

        static SteamConfig EnsureConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<SteamConfig>(ConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<SteamConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }
            return config;
        }

        static Material EnsureMaterial(string name, Color color, bool emissive)
        {
            string path = $"{MaterialsFolder}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            if (emissive)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 2f);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static TMP_FontAsset DefaultFont()
        {
            TMP_FontAsset font = null;
            try
            {
                // Throws NRE when the TMP Settings asset itself is missing.
                font = TMP_Settings.defaultFontAsset;
            }
            catch (System.Exception)
            {
            }
            if (font == null)
                font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                    "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            if (font == null)
                throw new System.InvalidOperationException(
                    "TMP Essential Resources are not imported. Interactive: Window > TextMeshPro > " +
                    "Import TMP Essential Resources, then rerun the bootstrap. Headless: run Unity with " +
                    "-importPackage <ugui package>/Package Resources/TMP Essential Resources.unitypackage first (spec V11).");
            return font;
        }

        // -------------------------------------------------------------- prefabs

        static void BuildDoorPrefab(SteamConfig config, Material frameMat, Material doorMat, Material glowMat)
        {
            var root = new GameObject("DoorPrefab");
            try
            {
                var collider = root.AddComponent<BoxCollider>();
                collider.center = new Vector3(0f, 1.3f, 0f);
                collider.size = new Vector3(1.6f, 2.6f, 0.5f);

                GameObject frame = Cube("Frame", root.transform,
                    new Vector3(0f, 1.3f, -0.05f), new Vector3(1.5f, 2.6f, 0.15f), frameMat);

                GameObject trim = Cube("Trim", root.transform,
                    new Vector3(0f, 2.65f, 0f), new Vector3(1.55f, 0.08f, 0.18f), glowMat);

                var hinge = new GameObject("Hinge");
                hinge.transform.SetParent(root.transform, false);
                hinge.transform.localPosition = new Vector3(-0.6f, 0f, 0f);

                GameObject panel = Cube("Panel", hinge.transform,
                    new Vector3(0.6f, 1.25f, 0.05f), new Vector3(1.2f, 2.4f, 0.08f), doorMat);

                var labelGO = new GameObject("Label", typeof(RectTransform));
                labelGO.transform.SetParent(root.transform, false);
                labelGO.transform.localPosition = new Vector3(0f, 2.95f, 0f);
                // Player stands on the door's local +Z side; TMP text reads from -Z.
                labelGO.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                var label = labelGO.AddComponent<TextMeshPro>();
                label.rectTransform.sizeDelta = new Vector2(3.4f, 0.8f);
                label.font = DefaultFont();
                label.fontSize = 3f;
                label.color = NeonCyan;
                label.alignment = TextAlignmentOptions.Center;
                label.textWrappingMode = TextWrappingModes.NoWrap;
                label.overflowMode = TextOverflowModes.Ellipsis;
                label.text = "Game Name";

                var audio = root.AddComponent<AudioSource>();
                audio.playOnAwake = false;
                audio.spatialBlend = 1f;

                var door = root.AddComponent<DoorController>();
                door.nameLabel = label;
                door.hinge = hinge.transform;
                door.audioSource = audio;

                PrefabUtility.SaveAsPrefabAsset(root, DoorPrefabPath);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        static void BuildSegmentPrefab(Material wallMat, Material floorMat, Material glowMat)
        {
            var root = new GameObject("CorridorSegment");
            try
            {
                float length = 5f;
                float width = 4f;
                float height = 3.5f;

                Cube("Floor", root.transform, new Vector3(0f, -0.05f, 0f),
                    new Vector3(width, 0.1f, length), floorMat);
                Cube("Ceiling", root.transform, new Vector3(0f, height + 0.05f, 0f),
                    new Vector3(width, 0.1f, length), wallMat);
                Cube("WallLeft", root.transform, new Vector3(-width / 2f, height / 2f, 0f),
                    new Vector3(0.1f, height, length), wallMat);
                Cube("WallRight", root.transform, new Vector3(width / 2f, height / 2f, 0f),
                    new Vector3(0.1f, height, length), wallMat);

                // Neon strips along both walls.
                GameObject stripL = Cube("StripLeft", root.transform,
                    new Vector3(-width / 2f + 0.08f, height - 0.6f, 0f),
                    new Vector3(0.05f, 0.05f, length), glowMat);
                Object.DestroyImmediate(stripL.GetComponent<Collider>());
                GameObject stripR = Cube("StripRight", root.transform,
                    new Vector3(width / 2f - 0.08f, height - 0.6f, 0f),
                    new Vector3(0.05f, 0.05f, length), glowMat);
                Object.DestroyImmediate(stripR.GetComponent<Collider>());

                var lightGO = new GameObject("Light");
                lightGO.transform.SetParent(root.transform, false);
                lightGO.transform.localPosition = new Vector3(0f, height - 0.3f, 0f);
                var light = lightGO.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(0.55f, 0.9f, 1f);
                light.intensity = 1.3f;
                light.range = 7f;

                PrefabUtility.SaveAsPrefabAsset(root, SegmentPrefabPath);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        static GameObject Cube(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        // --------------------------------------------------------------- scenes

        static void BuildMainMenuScene(SteamConfig config)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = DarkBlue;

            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            var cam = camGO.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = DarkBlue;
            camGO.AddComponent<AudioListener>();

            var steamGO = new GameObject("SteamManager");
            steamGO.AddComponent<SteamManager>();

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            Transform canvas = CreateCanvas("Canvas").transform;

            CreateUgui(canvas, "Title", "DoorwayToPlay", 72f, White,
                new Vector2(0.5f, 0.82f), new Vector2(1200f, 100f), TextAlignmentOptions.Center);
            CreateUgui(canvas, "Subtitle", "Walk through your Steam library.", 28f, NeonCyan,
                new Vector2(0.5f, 0.74f), new Vector2(1200f, 40f), TextAlignmentOptions.Center);

            TMP_InputField keyInput = CreateInput(canvas, "ApiKeyInput", "Steam Web API Key",
                new Vector2(0.5f, 0.58f), new Vector2(620f, 56f));
            TMP_InputField idInput = CreateInput(canvas, "SteamIdInput", "SteamID64 (auto-filled if Steam is running)",
                new Vector2(0.5f, 0.48f), new Vector2(620f, 56f));

            Button loadButton = CreateButton(canvas, "LoadButton", "Load my Steam Library",
                new Vector2(0.5f, 0.35f), new Vector2(420f, 64f));

            TMP_Text status = CreateUgui(canvas, "Status", string.Empty, 26f, NeonCyan,
                new Vector2(0.5f, 0.24f), new Vector2(1000f, 60f), TextAlignmentOptions.Center);

            CreateUgui(canvas, "Hint", "Get a free key at steamcommunity.com/dev/apikey", 20f,
                new Color(1f, 1f, 1f, 0.45f),
                new Vector2(0.5f, 0.06f), new Vector2(1000f, 30f), TextAlignmentOptions.Center);

            var menuGO = new GameObject("MainMenu");
            var fetcher = menuGO.AddComponent<LibraryFetcher>();
            var menu = menuGO.AddComponent<MainMenuUI>();
            menu.apiKeyInput = keyInput;
            menu.steamIdInput = idInput;
            menu.loadButton = loadButton;
            menu.statusText = status;
            menu.fetcher = fetcher;

            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        static void BuildCorridorScene(SteamConfig config)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.10f, 0.13f, 0.24f);

            var playerGO = new GameObject("Player");
            playerGO.layer = 2; // Ignore Raycast, so interaction rays skip the player
            playerGO.transform.position = new Vector3(0f, 0.05f, 0f);
            var cc = playerGO.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.radius = 0.35f;

            var camGO = new GameObject("PlayerCamera");
            camGO.tag = "MainCamera";
            camGO.layer = 2;
            camGO.transform.SetParent(playerGO.transform, false);
            camGO.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var cam = camGO.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = DarkBlue;
            camGO.AddComponent<AudioListener>();

            var footsteps = playerGO.AddComponent<AudioSource>();
            footsteps.playOnAwake = false;
            footsteps.loop = true;

            var player = playerGO.AddComponent<PlayerController>();
            player.config = config;
            player.cameraTransform = camGO.transform;
            player.footstepSource = footsteps;

            var interaction = camGO.AddComponent<InteractionController>();
            interaction.config = config;
            interaction.playerCamera = cam;

            var corridorGO = new GameObject("CorridorManager");
            var corridor = corridorGO.AddComponent<CorridorManager>();
            corridor.config = config;
            corridor.doorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DoorPrefabPath);
            corridor.segmentPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SegmentPrefabPath);
            corridor.player = playerGO.transform;

            var ambientGO = new GameObject("AmbientAudio");
            var ambient = ambientGO.AddComponent<AudioSource>();
            ambient.loop = true;
            ambient.playOnAwake = true;
            ambient.volume = 0.4f;

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            Transform canvas = CreateCanvas("HUDCanvas").transform;

            TMP_Text prompt = CreateUgui(canvas, "Prompt", string.Empty, 30f, White,
                new Vector2(0.5f, 0.12f), new Vector2(900f, 50f), TextAlignmentOptions.Center);
            TMP_Text message = CreateUgui(canvas, "Message", string.Empty, 44f, NeonCyan,
                new Vector2(0.5f, 0.55f), new Vector2(1100f, 80f), TextAlignmentOptions.Center);

            var panelGO = new GameObject("InfoPanel", typeof(RectTransform), typeof(Image));
            panelGO.transform.SetParent(canvas, false);
            var panelRect = panelGO.GetComponent<RectTransform>();
            panelRect.anchorMin = panelRect.anchorMax = panelRect.pivot = new Vector2(0f, 1f);
            panelRect.anchoredPosition = new Vector2(24f, -24f);
            panelRect.sizeDelta = new Vector2(430f, 110f);
            panelGO.GetComponent<Image>().color = PanelBg;

            TMP_Text infoName = CreateUgui(panelGO.transform, "InfoName", string.Empty, 30f, White,
                new Vector2(0.5f, 0.68f), new Vector2(400f, 44f), TextAlignmentOptions.Left);
            TMP_Text infoHours = CreateUgui(panelGO.transform, "InfoHours", string.Empty, 24f, NeonCyan,
                new Vector2(0.5f, 0.28f), new Vector2(400f, 36f), TextAlignmentOptions.Left);

            var hudGO = new GameObject("HUD");
            var hud = hudGO.AddComponent<HUDController>();
            hud.promptText = prompt;
            hud.messageText = message;
            hud.infoPanel = panelGO;
            hud.infoNameText = infoName;
            hud.infoHoursText = infoHours;

            EditorSceneManager.SaveScene(scene, CorridorScenePath);
        }

        // ------------------------------------------------------------ UI helpers

        static GameObject CreateCanvas(string name)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            return go;
        }

        static TMP_Text CreateUgui(Transform parent, string name, string text, float size, Color color,
            Vector2 anchor, Vector2 sizeDelta, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = sizeDelta;
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.font = DefaultFont();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = alignment;
            return tmp;
        }

        static TMP_InputField CreateInput(Transform parent, string name, string placeholder,
            Vector2 anchor, Vector2 sizeDelta)
        {
            GameObject go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            go.name = name;
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = sizeDelta;

            go.GetComponent<Image>().color = new Color(0.09f, 0.12f, 0.22f, 1f);
            var field = go.GetComponent<TMP_InputField>();
            field.textComponent.color = White;
            field.textComponent.fontSize = 26f;
            if (field.placeholder is TMP_Text ph)
            {
                ph.text = placeholder;
                ph.fontSize = 26f;
                ph.color = new Color(1f, 1f, 1f, 0.35f);
            }
            return field;
        }

        static Button CreateButton(Transform parent, string name, string label,
            Vector2 anchor, Vector2 sizeDelta)
        {
            GameObject go = TMP_DefaultControls.CreateButton(new TMP_DefaultControls.Resources());
            go.name = name;
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = sizeDelta;

            go.GetComponent<Image>().color = NeonCyan;
            var text = go.GetComponentInChildren<TMP_Text>();
            text.text = label;
            text.fontSize = 30f;
            text.color = DarkBlue;
            text.fontStyle = FontStyles.Bold;
            return go.GetComponent<Button>();
        }

        static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return color;
        }
    }
}
