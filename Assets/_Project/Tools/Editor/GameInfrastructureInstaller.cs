#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using Substructure.Analytics;
using Substructure.Audio;
using Substructure.Core.Boot;
using Substructure.Core.Config;
using Substructure.Core.Platform;
using Substructure.Core.Save;
using Substructure.Game.Economy;
using Substructure.Game.Inventory;
using Substructure.Game.Sample;
using Substructure.Localization;
using Substructure.Monetization;
using Substructure.Tools.RuntimeDebug;
using Substructure.UI.Components;
using Substructure.UI.Navigation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Substructure.Tools.Editor
{
    public static class GameInfrastructureInstaller
    {
        private const string Root = "Assets/_Project";
        private const string ConfigPath = Root + "/Core/Config/DefaultGameInfrastructureConfig.asset";
        private const string InstallerPath = Root + "/Core/Config/DefaultServiceInstaller.asset";
        private const string SaveConfigPath = Root + "/Core/Save/DefaultSaveConfig.asset";
        private const string RemoteConfigPath = Root + "/Core/Config/DefaultRemoteConfig.asset";
        private const string LocalizationConfigPath = Root + "/Localization/DefaultLocalizationConfig.asset";
        private const string AudioConfigPath = Root + "/Audio/DefaultAudioConfig.asset";
        private const string AnalyticsConfigPath = Root + "/Analytics/DefaultAnalyticsConfig.asset";
        private const string MonetizationConfigPath = Root + "/Monetization/DefaultMonetizationConfig.asset";
        private const string PlatformConfigPath = Root + "/Core/Platform/DefaultPlatformConfig.asset";
        private const string EconomyConfigPath = Root + "/Game/Economy/DefaultEconomyConfig.asset";
        private const string ItemCatalogPath = Root + "/Game/Inventory/DefaultItemCatalog.asset";
        private const string BootstrapperPrefabPath = Root + "/Core/Boot/GameInfrastructureBootstrapper.prefab";
        private const string SampleScenePath = Root + "/Game/Sample/Scenes/CoreInfrastructureSample.unity";

        private static readonly string[] Folders =
        {
            Root,
            Root + "/Core",
            Root + "/Core/Boot",
            Root + "/Core/Services",
            Root + "/Core/Events",
            Root + "/Core/State",
            Root + "/Core/Config",
            Root + "/Core/Save",
            Root + "/Core/Platform",
            Root + "/Core/Diagnostics",
            Root + "/UI",
            Root + "/UI/Screens",
            Root + "/UI/Popups",
            Root + "/UI/Components",
            Root + "/UI/Navigation",
            Root + "/Game",
            Root + "/Game/Modules",
            Root + "/Game/Economy",
            Root + "/Game/Inventory",
            Root + "/Game/Sample",
            Root + "/Game/Sample/Scenes",
            Root + "/Audio",
            Root + "/Monetization",
            Root + "/Localization",
            Root + "/Analytics",
            Root + "/Tools",
            Root + "/Tools/Editor",
            Root + "/Tools/RuntimeDebug",
            Root + "/Documentation"
        };

        [MenuItem("Tools/Game Infrastructure/Install Core Infrastructure")]
        public static void InstallCoreInfrastructure()
        {
            var report = new InstallReport();

            try
            {
                EnsureFolders(report);

                var saveConfig = EnsureAsset<SaveConfig>(SaveConfigPath, asset => asset.EnsureDefaults(), report);
                var remoteConfig = EnsureAsset<RemoteConfigConfig>(RemoteConfigPath, asset => asset.EnsureDefaults(), report);
                var localizationConfig = EnsureAsset<LocalizationConfig>(LocalizationConfigPath, asset => asset.EnsureDefaults(), report);
                var audioConfig = EnsureAsset<AudioConfig>(AudioConfigPath, asset =>
                {
                    asset.EnsureDefaults();
                    asset.SetMixerIfEmpty(FindExistingMixer());
                }, report);
                var analyticsConfig = EnsureAsset<AnalyticsConfig>(AnalyticsConfigPath, asset => asset.EnsureDefaults(), report);
                var monetizationConfig = EnsureAsset<MonetizationConfig>(MonetizationConfigPath, asset => asset.EnsureDefaults(), report);
                var platformConfig = EnsureAsset<PlatformConfig>(PlatformConfigPath, asset => asset.EnsureDefaults(), report);
                var economyConfig = EnsureAsset<EconomyConfig>(EconomyConfigPath, asset => asset.EnsureDefaults(), report);
                var itemCatalog = EnsureAsset<ItemCatalogConfig>(ItemCatalogPath, asset => asset.EnsureDefaults(), report);
                var serviceInstaller = EnsureAsset<DefaultServiceInstaller>(InstallerPath, _ => { }, report);

                var infrastructureConfig = EnsureAsset<GameInfrastructureConfig>(ConfigPath, asset =>
                {
                    asset.SetIdentity("game-infrastructure", 1);
                    asset.SetReferences(
                        saveConfig,
                        remoteConfig,
                        localizationConfig,
                        audioConfig,
                        analyticsConfig,
                        monetizationConfig,
                        platformConfig,
                        economyConfig,
                        itemCatalog);
                }, report);

                EnsureBootstrapperPrefab(infrastructureConfig, serviceInstaller, report);
                EnsureSampleScene(infrastructureConfig, serviceInstaller, report);
                EnsureBuildSettings(report);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                EditorSceneManager.OpenScene(SampleScenePath, OpenSceneMode.Single);

                if (audioConfig.Mixer == null)
                {
                    report.Warnings.Add("No AudioMixer asset found. AudioConfig is valid; runtime uses AudioSource channels until a mixer is assigned.");
                }

                Debug.Log(report.BuildMessage());
            }
            catch (Exception exception)
            {
                Debug.LogError("[Infrastructure Installer] Installation failed: " + exception);
                throw;
            }
        }

        private static void EnsureFolders(InstallReport report)
        {
            foreach (var folder in Folders)
            {
                if (AssetDatabase.IsValidFolder(folder))
                {
                    continue;
                }

                var parent = System.IO.Path.GetDirectoryName(folder)?.Replace('\\', '/');
                var name = System.IO.Path.GetFileName(folder);
                if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(name))
                {
                    AssetDatabase.CreateFolder(parent, name);
                    report.Created.Add(folder);
                }
            }
        }

        private static T EnsureAsset<T>(string path, Action<T> configure, InstallReport report) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
                report.Created.Add(path);
            }
            else
            {
                report.Updated.Add(path);
            }

            configure?.Invoke(asset);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static AudioMixer FindExistingMixer()
        {
            var guid = AssetDatabase.FindAssets("t:AudioMixer").FirstOrDefault();
            if (string.IsNullOrEmpty(guid))
            {
                return null;
            }

            return AssetDatabase.LoadAssetAtPath<AudioMixer>(AssetDatabase.GUIDToAssetPath(guid));
        }

        private static void EnsureBootstrapperPrefab(
            GameInfrastructureConfig config,
            ServiceInstallerSO installer,
            InstallReport report)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(BootstrapperPrefabPath);
            GameObject root;
            if (prefab == null)
            {
                root = new GameObject("Game Infrastructure Bootstrapper");
                report.Created.Add(BootstrapperPrefabPath);
            }
            else
            {
                root = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                report.Updated.Add(BootstrapperPrefabPath);
            }

            var bootstrapper = EnsureComponent<GameInfrastructureBootstrapper>(root);
            bootstrapper.SetReferences(config, installer, null, null, null);
            PrefabUtility.SaveAsPrefabAsset(root, BootstrapperPrefabPath);
            Object.DestroyImmediate(root);
        }

        private static void EnsureSampleScene(
            GameInfrastructureConfig config,
            ServiceInstallerSO installer,
            InstallReport report)
        {
            if (!Application.isBatchMode && SceneManager.GetActiveScene().isDirty)
            {
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            }

            var scene = System.IO.File.Exists(SampleScenePath)
                ? EditorSceneManager.OpenScene(SampleScenePath, OpenSceneMode.Single)
                : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            if (!System.IO.File.Exists(SampleScenePath))
            {
                report.Created.Add(SampleScenePath);
            }
            else
            {
                report.Updated.Add(SampleScenePath);
            }

            EnsureCamera();
            EnsureEventSystem();

            var canvas = EnsureCanvas();
            var safeArea = EnsureSafeArea(canvas.transform);
            var screenManager = EnsureScreens(safeArea.transform);
            var popupManager = EnsurePopups(safeArea.transform);
            var toast = EnsureToast(safeArea.transform);
            var debugPanel = EnsureDebugPanel(safeArea.transform);
            var scenarioTester = EnsureScenarioTester();
            EnsureBootstrapperInstance(config, installer, screenManager, popupManager, toast);

            WireMainMenu(screenManager.transform);
            WireGameplay(screenManager.transform, scenarioTester);
            WireSettingsPopup(popupManager.transform);
            WireDebugPanel(debugPanel);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, SampleScenePath);
        }

        private static void EnsureCamera()
        {
            var cameraObject = GameObject.Find("Main Camera");
            if (cameraObject == null)
            {
                cameraObject = new GameObject("Main Camera");
            }

            var camera = EnsureComponent<Camera>(cameraObject);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.1f, 0.12f);
            camera.orthographic = true;
            cameraObject.tag = "MainCamera";
            EnsureComponent<AudioListener>(cameraObject);
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null)
            {
                return;
            }

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private static Canvas EnsureCanvas()
        {
            var canvasObject = GameObject.Find("Core Sample Canvas");
            if (canvasObject == null)
            {
                canvasObject = new GameObject("Core Sample Canvas", typeof(RectTransform));
            }

            var canvas = EnsureComponent<Canvas>(canvasObject);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            EnsureComponent<GraphicRaycaster>(canvasObject);
            var scaler = EnsureComponent<CanvasScaler>(canvasObject);
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static GameObject EnsureSafeArea(Transform canvas)
        {
            var safeArea = EnsureChild(canvas, "Safe Area");
            SetStretch(safeArea.GetComponent<RectTransform>());
            EnsureComponent<SafeAreaFitter>(safeArea);
            return safeArea;
        }

        private static ScreenManager EnsureScreens(Transform safeArea)
        {
            var screens = EnsureChild(safeArea, "Screens");
            SetStretch(screens.GetComponent<RectTransform>());
            var manager = EnsureComponent<ScreenManager>(screens);

            CreateScreen(screens.transform, "LoadingScreen", "loading", true, new Color(0.07f, 0.09f, 0.11f));
            CreateScreen(screens.transform, "MainMenuScreen", "main-menu", false, new Color(0.08f, 0.11f, 0.15f));
            CreateScreen(screens.transform, "GameplayScreen", "gameplay", false, new Color(0.09f, 0.11f, 0.10f));
            return manager;
        }

        private static PopupManager EnsurePopups(Transform safeArea)
        {
            var popups = EnsureChild(safeArea, "PopupRoot");
            SetStretch(popups.GetComponent<RectTransform>());
            var manager = EnsureComponent<PopupManager>(popups);

            var popup = EnsureChild(popups.transform, "SettingsPopup");
            SetCentered(popup.GetComponent<RectTransform>(), new Vector2(760, 760));
            EnsureComponent<Image>(popup).color = new Color(0.13f, 0.16f, 0.18f, 0.96f);
            var view = EnsureComponent<PopupView>(popup);
            view.SetPopupId("settings");
            EnsureComponent<CanvasGroup>(popup);
            return manager;
        }

        private static ToastView EnsureToast(Transform safeArea)
        {
            var toastObject = EnsureChild(safeArea, "Toast");
            SetAnchored(toastObject.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 130), new Vector2(620, 90));
            EnsureComponent<Image>(toastObject).color = new Color(0.03f, 0.04f, 0.05f, 0.92f);
            EnsureComponent<CanvasGroup>(toastObject);
            var label = CreateText(toastObject.transform, "Message", null, "Toast", 30, TextAlignmentOptions.Center);
            SetStretch(label.rectTransform);
            var toast = EnsureComponent<ToastView>(toastObject);
            SetSerializedField(toast, "canvasGroup", toastObject.GetComponent<CanvasGroup>());
            SetSerializedField(toast, "messageLabel", label);
            return toast;
        }

        private static RuntimeDebugPanel EnsureDebugPanel(Transform safeArea)
        {
            var root = EnsureChild(safeArea, "RuntimeDebug");
            SetStretch(root.GetComponent<RectTransform>());
            var panel = EnsureComponent<RuntimeDebugPanel>(root);
            return panel;
        }

        private static GameScenarioTester EnsureScenarioTester()
        {
            var testerObject = GameObject.Find("Sample Scenario Tester");
            if (testerObject == null)
            {
                testerObject = new GameObject("Sample Scenario Tester");
            }

            return EnsureComponent<GameScenarioTester>(testerObject);
        }

        private static void EnsureBootstrapperInstance(
            GameInfrastructureConfig config,
            ServiceInstallerSO installer,
            ScreenManager screenManager,
            PopupManager popupManager,
            ToastView toast)
        {
            var bootstrapperObject = GameObject.Find("Core Bootstrapper");
            if (bootstrapperObject == null)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(BootstrapperPrefabPath);
                bootstrapperObject = prefab != null
                    ? PrefabUtility.InstantiatePrefab(prefab) as GameObject
                    : new GameObject("Core Bootstrapper");

                bootstrapperObject.name = "Core Bootstrapper";
            }

            var bootstrapper = EnsureComponent<GameInfrastructureBootstrapper>(bootstrapperObject);
            bootstrapper.SetReferences(config, installer, screenManager, popupManager, toast);
            PrefabUtility.RecordPrefabInstancePropertyModifications(bootstrapper);
        }

        private static void WireMainMenu(Transform screensRoot)
        {
            var screen = screensRoot.Find("MainMenuScreen");
            if (screen == null)
            {
                return;
            }

            ClearLayout(screen.gameObject);
            var stack = EnsureVerticalStack(screen, "Content", new RectOffset(70, 70, 90, 90), 24, TextAnchor.MiddleCenter);
            CreateText(stack.transform, "Title", "app.title", "Core Infrastructure Sample", 54, TextAlignmentOptions.Center);
            CreateText(stack.transform, "Subtitle", "menu.subtitle", "Reusable game foundation", 28, TextAlignmentOptions.Center);
            var start = CreateButton(stack.transform, "StartButton", "menu.start", "Start Sample Loop");
            var settings = CreateButton(stack.transform, "SettingsButton", "menu.settings", "Settings");

            var controller = EnsureComponent<SampleMainMenuController>(screen.gameObject);
            controller.SetReferences(start, settings);
        }

        private static void WireGameplay(Transform screensRoot, GameScenarioTester tester)
        {
            var screen = screensRoot.Find("GameplayScreen");
            if (screen == null)
            {
                return;
            }

            ClearLayout(screen.gameObject);
            var stack = EnsureVerticalStack(screen, "Content", new RectOffset(48, 48, 64, 64), 18, TextAnchor.UpperCenter);
            CreateText(stack.transform, "Title", "gameplay.title", "Sample Gameplay Loop", 42, TextAlignmentOptions.Center);
            var currency = CreateText(stack.transform, "CurrencyLabel", null, "Coins: 0", 34, TextAlignmentOptions.Center);
            var status = CreateText(stack.transform, "StatusLabel", null, "Demo skin locked", 24, TextAlignmentOptions.Center);
            var platform = CreateText(stack.transform, "PlatformLabel", null, "Platform", 22, TextAlignmentOptions.Center);
            var remote = CreateText(stack.transform, "RemoteLabel", null, "Coin Multiplier: 1", 22, TextAlignmentOptions.Center);

            var earn = CreateButton(stack.transform, "EarnButton", "gameplay.earn", "Earn Coins");
            var spend = CreateButton(stack.transform, "SpendButton", "gameplay.spend", "Spend Coins");
            var reward = CreateButton(stack.transform, "RewardButton", "gameplay.reward", "Claim Reward");
            var shop = CreateButton(stack.transform, "ShopButton", "gameplay.shop", "Unlock Demo Skin");
            var rewarded = CreateButton(stack.transform, "RewardedAdButton", "gameplay.rewarded", "Watch Rewarded Ad");
            var interstitial = CreateButton(stack.transform, "InterstitialAdButton", "gameplay.interstitial", "Show Interstitial");
            var remoteButton = CreateButton(stack.transform, "RemoteConfigButton", "gameplay.remote", "Refresh Remote Config");
            var scenario = CreateButton(stack.transform, "ScenarioButton", "gameplay.scenario", "Run Scenario Test");
            var back = CreateButton(stack.transform, "BackButton", "gameplay.back", "Back to Menu");

            var controller = EnsureComponent<SampleGameplayController>(screen.gameObject);
            controller.SetReferences(currency, status, platform, remote, earn, spend, reward, shop, rewarded, interstitial, remoteButton, scenario, back, tester);
        }

        private static void WireSettingsPopup(Transform popupRoot)
        {
            var popup = popupRoot.Find("SettingsPopup");
            if (popup == null)
            {
                return;
            }

            ClearLayout(popup.gameObject);
            var stack = EnsureVerticalStack(popup, "Content", new RectOffset(40, 40, 36, 36), 18, TextAnchor.UpperCenter);
            CreateText(stack.transform, "Title", "settings.title", "Settings", 42, TextAlignmentOptions.Center);
            var mute = CreateToggle(stack.transform, "MuteToggle", "settings.mute", "Mute");
            CreateText(stack.transform, "MusicLabel", "settings.music", "Music", 24, TextAlignmentOptions.Left);
            var music = CreateSlider(stack.transform, "MusicSlider");
            CreateText(stack.transform, "SfxLabel", "settings.sfx", "SFX", 24, TextAlignmentOptions.Left);
            var sfx = CreateSlider(stack.transform, "SfxSlider");
            CreateText(stack.transform, "LanguageLabel", "settings.language", "Language", 24, TextAlignmentOptions.Left);
            var languageValue = CreateText(stack.transform, "LanguageValue", null, "English", 24, TextAlignmentOptions.Center);
            var english = CreateButton(stack.transform, "EnglishButton", null, "English");
            var turkish = CreateButton(stack.transform, "TurkishButton", null, "Turkce");
            var close = CreateButton(stack.transform, "CloseButton", "settings.close", "Close");

            var controller = EnsureComponent<SampleSettingsPopupController>(popup.gameObject);
            controller.SetReferences(close, mute, music, sfx, english, turkish, languageValue);
        }

        private static void WireDebugPanel(RuntimeDebugPanel debugPanel)
        {
            var root = debugPanel.gameObject.transform;
            var toggle = CreateButton(root, "DebugToggleButton", "debug.toggle", "Debug");
            SetAnchored(toggle.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24, -24), new Vector2(210, 70));

            var panelRoot = EnsureChild(root, "Panel");
            SetAnchored(panelRoot.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-24, 0), new Vector2(430, -140));
            EnsureComponent<Image>(panelRoot).color = new Color(0.04f, 0.05f, 0.06f, 0.92f);
            ClearLayout(panelRoot);
            var stack = EnsureVerticalStack(panelRoot.transform, "Content", new RectOffset(20, 20, 20, 20), 10, TextAnchor.UpperCenter);
            CreateText(stack.transform, "Title", "debug.title", "Debug Panel", 28, TextAlignmentOptions.Center);
            var add = CreateButton(stack.transform, "AddCurrencyButton", "debug.add.currency", "+500 Coins");
            var remove = CreateButton(stack.transform, "RemoveCurrencyButton", "debug.remove.currency", "-100 Coins");
            var reset = CreateButton(stack.transform, "ResetSaveButton", "debug.reset.save", "Reset Save");
            var refresh = CreateButton(stack.transform, "RefreshConfigButton", "debug.remote.refresh", "Refresh Config");
            var rewarded = CreateButton(stack.transform, "DebugRewardedButton", "gameplay.rewarded", "Watch Rewarded Ad");
            var interstitial = CreateButton(stack.transform, "DebugInterstitialButton", "gameplay.interstitial", "Show Interstitial");
            var savePath = CreateText(stack.transform, "SavePathLabel", null, "Save path", 16, TextAlignmentOptions.Left);
            var events = CreateText(stack.transform, "AnalyticsLabel", null, "Analytics events", 16, TextAlignmentOptions.Left);
            events.rectTransform.sizeDelta = new Vector2(0, 260);

            debugPanel.SetReferences(panelRoot, toggle, add, remove, reset, refresh, rewarded, interstitial, events, savePath);
        }

        private static GameObject CreateScreen(Transform parent, string name, string id, bool visible, Color background)
        {
            var screen = EnsureChild(parent, name);
            SetStretch(screen.GetComponent<RectTransform>());
            EnsureComponent<Image>(screen).color = background;
            EnsureComponent<CanvasGroup>(screen);
            var view = EnsureComponent<ScreenView>(screen);
            view.SetScreenId(id);
            view.SetVisible(visible);
            return screen;
        }

        private static GameObject EnsureVerticalStack(Transform parent, string name, RectOffset padding, int spacing, TextAnchor alignment)
        {
            var stack = EnsureChild(parent, name);
            SetStretch(stack.GetComponent<RectTransform>());
            var layout = EnsureComponent<VerticalLayoutGroup>(stack);
            layout.padding = padding;
            layout.spacing = spacing;
            layout.childAlignment = alignment;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            return stack;
        }

        private static TMP_Text CreateText(Transform parent, string name, string localizationKey, string fallback, float fontSize, TextAlignmentOptions alignment)
        {
            var textObject = EnsureChild(parent, name);
            var text = EnsureComponent<TextMeshProUGUI>(textObject);
            text.text = fallback;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = new Color(0.93f, 0.96f, 0.98f);
            text.textWrappingMode = TextWrappingModes.Normal;
            var layout = EnsureComponent<LayoutElement>(textObject);
            layout.preferredHeight = Mathf.Max(42f, fontSize * 1.55f);
            layout.minHeight = layout.preferredHeight;

            if (!string.IsNullOrWhiteSpace(localizationKey))
            {
                EnsureComponent<LocalizedText>(textObject).SetKey(localizationKey);
            }

            return text;
        }

        private static Button CreateButton(Transform parent, string name, string localizationKey, string fallback)
        {
            var buttonObject = EnsureChild(parent, name);
            var image = EnsureComponent<Image>(buttonObject);
            image.color = new Color(0.18f, 0.37f, 0.48f);
            var button = EnsureComponent<Button>(buttonObject);
            button.targetGraphic = image;
            var layout = EnsureComponent<LayoutElement>(buttonObject);
            layout.preferredHeight = 74f;
            layout.minHeight = 64f;

            var label = CreateText(buttonObject.transform, "Label", localizationKey, fallback, 24, TextAlignmentOptions.Center);
            SetStretch(label.rectTransform);
            return button;
        }

        private static Slider CreateSlider(Transform parent, string name)
        {
            var sliderObject = EnsureChild(parent, name);
            var slider = EnsureComponent<Slider>(sliderObject);
            var layout = EnsureComponent<LayoutElement>(sliderObject);
            layout.preferredHeight = 48f;
            layout.minHeight = 48f;

            var background = EnsureChild(sliderObject.transform, "Background");
            SetStretch(background.GetComponent<RectTransform>());
            EnsureComponent<Image>(background).color = new Color(0.05f, 0.06f, 0.07f);

            var fillArea = EnsureChild(sliderObject.transform, "Fill Area");
            SetStretch(fillArea.GetComponent<RectTransform>());
            var fill = EnsureChild(fillArea.transform, "Fill");
            SetStretch(fill.GetComponent<RectTransform>());
            EnsureComponent<Image>(fill).color = new Color(0.29f, 0.62f, 0.48f);

            var handleArea = EnsureChild(sliderObject.transform, "Handle Slide Area");
            SetStretch(handleArea.GetComponent<RectTransform>());
            var handle = EnsureChild(handleArea.transform, "Handle");
            SetCentered(handle.GetComponent<RectTransform>(), new Vector2(38, 48));
            var handleImage = EnsureComponent<Image>(handle);
            handleImage.color = new Color(0.94f, 0.96f, 0.98f);

            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.handleRect = handle.GetComponent<RectTransform>();
            slider.targetGraphic = handleImage;
            return slider;
        }

        private static Toggle CreateToggle(Transform parent, string name, string localizationKey, string fallback)
        {
            var toggleObject = EnsureChild(parent, name);
            var toggle = EnsureComponent<Toggle>(toggleObject);
            var layout = EnsureComponent<LayoutElement>(toggleObject);
            layout.preferredHeight = 56f;
            layout.minHeight = 56f;

            var horizontal = EnsureComponent<HorizontalLayoutGroup>(toggleObject);
            horizontal.spacing = 12;
            horizontal.childControlWidth = false;
            horizontal.childControlHeight = true;
            horizontal.childForceExpandWidth = false;
            horizontal.childForceExpandHeight = false;

            var box = EnsureChild(toggleObject.transform, "Box");
            var boxLayout = EnsureComponent<LayoutElement>(box);
            boxLayout.preferredWidth = 46;
            boxLayout.preferredHeight = 46;
            var boxImage = EnsureComponent<Image>(box);
            boxImage.color = new Color(0.05f, 0.06f, 0.07f);

            var checkmark = EnsureChild(box.transform, "Checkmark");
            SetStretch(checkmark.GetComponent<RectTransform>());
            var checkmarkImage = EnsureComponent<Image>(checkmark);
            checkmarkImage.color = new Color(0.29f, 0.62f, 0.48f);

            CreateText(toggleObject.transform, "Label", localizationKey, fallback, 24, TextAlignmentOptions.Left);
            toggle.targetGraphic = boxImage;
            toggle.graphic = checkmarkImage;
            return toggle;
        }

        private static GameObject EnsureChild(Transform parent, string name)
        {
            var child = parent.Find(name);
            if (child != null)
            {
                return child.gameObject;
            }

            var created = new GameObject(name, typeof(RectTransform));
            created.transform.SetParent(parent, false);
            return created;
        }

        private static T EnsureComponent<T>(GameObject target) where T : Component
        {
            if (target.TryGetComponent<T>(out var component))
            {
                return component;
            }

            return target.AddComponent<T>();
        }

        private static void ClearLayout(GameObject target)
        {
            foreach (var layout in target.GetComponents<HorizontalOrVerticalLayoutGroup>())
            {
                Object.DestroyImmediate(layout);
            }
        }

        private static void SetStretch(RectTransform rectTransform)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }

        private static void SetCentered(RectTransform rectTransform, Vector2 size)
        {
            SetAnchored(rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
        }

        private static void SetAnchored(RectTransform rectTransform, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
        {
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.pivot = pivot;
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = size;
        }

        private static void SetSerializedField(Object target, string fieldName, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(fieldName).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureBuildSettings(InstallReport report)
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.Any(scene => scene.path == SampleScenePath))
            {
                report.Updated.Add("Build Settings already contains sample scene");
                return;
            }

            scenes.Add(new EditorBuildSettingsScene(SampleScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            report.Created.Add("Build Settings entry: " + SampleScenePath);
        }

        private sealed class InstallReport
        {
            public readonly List<string> Created = new List<string>();
            public readonly List<string> Updated = new List<string>();
            public readonly List<string> Warnings = new List<string>();

            public string BuildMessage()
            {
                var created = Created.Count > 0 ? string.Join("\n - ", Created.Distinct()) : "None";
                var updated = Updated.Count > 0 ? string.Join("\n - ", Updated.Distinct()) : "None";

                return "[Infrastructure Installer] Core infrastructure installed.\n"
                    + "Created:\n - " + created + "\n"
                    + "Updated/verified:\n - " + updated + "\n"
                    + (Warnings.Count > 0 ? "Warnings:\n - " + string.Join("\n - ", Warnings.Distinct()) + "\n" : string.Empty)
                    + "Menu: Tools/Game Infrastructure/Install Core Infrastructure\n"
                    + "Sample scene: " + SampleScenePath;
            }
        }
    }
}
#endif
