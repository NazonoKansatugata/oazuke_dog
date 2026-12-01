using OazukeDog.Characters;
using OazukeDog.Core;
using OazukeDog.Difficulty;
using OazukeDog.Gameplay;
using OazukeDog.Input;
using OazukeDog.Result;
using OazukeDog.Save;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OazukeDog.Editor
{
    public static class MainScenePhase1Setup
    {
        private const string ScenePath = "Assets/Scenes/MainScene.unity";
        private const string RootName = "Phase1Root";
        private const string CharacterFolder = "Assets/ScriptableObjects/Characters";
        private const string DifficultyFolder = "Assets/ScriptableObjects/Difficulty";

        [MenuItem("OazukeDog/Setup Phase 1 Scene")]
        public static void Setup()
        {
            Scene scene = LoadScene();
            GameObject oldRoot = GameObject.Find(RootName);
            if (oldRoot != null)
            {
                Object.DestroyImmediate(oldRoot);
            }

            GameObject root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, "Setup Phase 1 Scene");

            GameObject managers = CreateChild(root, "Managers");
            InputManager inputManager = managers.AddComponent<InputManager>();
            ScreenManager screenManager = managers.AddComponent<ScreenManager>();
            CharacterSelectController characterController = managers.AddComponent<CharacterSelectController>();
            SnackController snackController = managers.AddComponent<SnackController>();
            DifficultyManager difficultyManager = managers.AddComponent<DifficultyManager>();
            CharacterBiteController biteController = managers.AddComponent<CharacterBiteController>();
            SaveManager saveManager = managers.AddComponent<SaveManager>();
            ScoreService scoreService = managers.AddComponent<ScoreService>();
            ResultController resultController = managers.AddComponent<ResultController>();
            CharacterVisualPresenter visualPresenter = managers.AddComponent<CharacterVisualPresenter>();
            ScreenPresentationController presentationController =
                managers.AddComponent<ScreenPresentationController>();

            GameObject eventSystemObject = CreateChild(root, "EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            InputSystemUIInputModule uiInputModule = eventSystemObject.AddComponent<InputSystemUIInputModule>();
            uiInputModule.AssignDefaultActions();

            GameObject canvasObject = CreateChild(root, "Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = true;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();

            RectTransform safeAreaRoot = CreateRectChild(
                canvasObject,
                "SafeAreaRoot",
                Vector2.zero,
                Vector2.one);
            safeAreaRoot.gameObject.AddComponent<SafeAreaFitter>();

            GameObject title = CreateScreen(safeAreaRoot.gameObject, "TitlePanel", new Color(0.18f, 0.52f, 0.82f));
            CreateText(title, "TitleLabel", "おあずけ！どっぐず（仮名）", 76, new Vector2(0f, 280f));
            CreateText(title, "TitleHint", "上にスワイプ: スタート\n左: 遊び方 / 右: クレジット", 38, new Vector2(0f, 80f));

            GameObject characterSelect = CreateScreen(
                safeAreaRoot.gameObject,
                "CharacterSelectPanel",
                new Color(0.93f, 0.67f, 0.34f));
            CreateText(characterSelect, "CharacterLabel", "キャラクター選択", 68, new Vector2(0f, 320f));
            Image[] selectionVisuals =
            {
                CreateRoundedVisual(
                    characterSelect,
                    "CharacterVisualMame",
                    new Vector2(0f, -110f),
                    new Color(0.96f, 0.82f, 0.43f)),
                CreateRoundedVisual(
                    characterSelect,
                    "CharacterVisualKuro",
                    new Vector2(290f, 0f),
                    new Color(0.18f, 0.20f, 0.24f)),
                CreateRoundedVisual(
                    characterSelect,
                    "CharacterVisualShiro",
                    new Vector2(-290f, 0f),
                    new Color(0.92f, 0.94f, 0.95f))
            };
            Text selectionName = CreateText(
                characterSelect,
                "CharacterName",
                "まめ",
                48,
                new Vector2(0f, -260f));
            selectionName.resizeTextForBestFit = true;
            CreateText(
                characterSelect,
                "CharacterHint",
                "左右にスワイプ: 切替\n上にスワイプ: ゲーム開始",
                34,
                new Vector2(0f, -420f));

            GameObject game = CreateScreen(safeAreaRoot.gameObject, "GamePanel", new Color(0.35f, 0.72f, 0.48f));
            CreateText(game, "GameLabel", "ゲーム画面", 72, new Vector2(0f, 260f));
            Image gameVisual = CreateRoundedVisual(
                game,
                "SelectedCharacterVisual",
                new Vector2(0f, 420f),
                new Color(0.96f, 0.82f, 0.43f));
            Text gameCharacterName = CreateText(
                game,
                "SelectedCharacterName",
                "まめ",
                44,
                new Vector2(0f, 160f));
            RectTransform track = CreateRectChild(game, "SnackTrack", Vector2.zero, Vector2.one);
            RectTransform mouthMarker = CreateMarker(
                track.gameObject,
                "MouthMarker",
                new Vector2(0f, 280f),
                new Vector2(500f, 20f),
                new Color(1f, 0.35f, 0.25f, 0.75f));
            RectTransform homeMarker = CreateMarker(
                track.gameObject,
                "HomeMarker",
                new Vector2(0f, -620f),
                new Vector2(500f, 20f),
                new Color(0.25f, 0.95f, 0.8f, 0.75f));
            Image snack = CreateRoundedVisual(
                track.gameObject,
                "Snack",
                homeMarker.anchoredPosition,
                new Color(0.92f, 0.52f, 0.22f));
            snack.rectTransform.sizeDelta = new Vector2(160f, 160f);
            snack.raycastTarget = true;
            Text distanceText = CreateText(
                game,
                "DistanceText",
                "距離: 0",
                42,
                new Vector2(0f, 30f));
            Text snackStatus = CreateText(
                game,
                "SnackStatus",
                "おやつをタッチして掴む",
                34,
                new Vector2(0f, -810f));
            Text dangerText = CreateText(
                game,
                "DangerText",
                "危険度: 安全地帯",
                34,
                new Vector2(0f, 700f));
            Text delayText = CreateText(
                game,
                "DelayText",
                "噛みつき: なし",
                32,
                new Vector2(0f, 640f));
            Text elapsedText = CreateText(
                game,
                "ElapsedText",
                "経過: 0.0秒",
                32,
                new Vector2(360f, 860f));
            Text attackText = CreateText(
                game,
                "AttackText",
                "待機中",
                34,
                new Vector2(0f, 580f));
            Text scoreText = CreateText(
                game,
                "ScoreText",
                "スコア: 0",
                36,
                new Vector2(-340f, 860f));

            GameObject result = CreateScreen(
                safeAreaRoot.gameObject,
                "ResultPanel",
                new Color(0.75f, 0.38f, 0.52f));
            CreateText(result, "ResultLabel", "リザルト", 76, new Vector2(0f, 280f));
            Text finalScoreText = CreateText(
                result,
                "FinalScoreText",
                "最終スコア: 0",
                56,
                new Vector2(0f, 80f));
            Text highScoreText = CreateText(
                result,
                "HighScoreText",
                "ハイスコア: 0",
                46,
                new Vector2(0f, -40f));
            Text newRecordText = CreateText(
                result,
                "NewRecordText",
                "NEW RECORD!",
                48,
                new Vector2(0f, -160f));
            newRecordText.color = new Color(1f, 0.86f, 0.2f);
            newRecordText.gameObject.SetActive(false);
            Button shareButton = CreateButton(
                result,
                "ShareButton",
                "Xで共有",
                new Vector2(0f, -330f));
            CreateText(result, "ResultHint", "上にスワイプ: タイトルへ", 36, new Vector2(0f, -520f));

            GameObject credits = CreateOverlay(title, "CreditsOverlay", new Color(0.08f, 0.12f, 0.20f, 0.96f));
            CreateText(credits, "CreditsText", "STAFF CREDITS\n\n制作メンバー", 50, Vector2.zero);

            GameObject howToPlay = CreateOverlay(title, "HowToPlayOverlay", new Color(0.12f, 0.10f, 0.08f, 0.96f));
            CreateText(
                howToPlay,
                "HowToPlayText",
                "遊び方\n\nおやつを近づけ、\n食べそうになったら引っ込める。",
                48,
                Vector2.zero);

            ConfigureScreenManager(
                screenManager,
                inputManager,
                title,
                characterSelect,
                game,
                result,
                credits,
                howToPlay);
            ConfigureCharacterController(
                characterController,
                inputManager,
                screenManager,
                CreateDefaultCharacters(),
                selectionVisuals,
                selectionName,
                gameVisual,
                gameCharacterName);
            ConfigureSnackController(
                snackController,
                inputManager,
                screenManager,
                snack.rectTransform,
                track,
                homeMarker,
                mouthMarker,
                distanceText,
                snackStatus);
            ConfigureDifficultyManager(
                difficultyManager,
                screenManager,
                snackController,
                CreateDifficultyConfig(),
                dangerText,
                delayText,
                elapsedText);
            ConfigureBiteController(
                biteController,
                screenManager,
                snackController,
                difficultyManager,
                gameVisual.rectTransform,
                attackText);
            ConfigureVisualPresenter(
                visualPresenter,
                difficultyManager,
                characterController,
                biteController,
                snackController,
                gameVisual);
            ConfigureScoreService(
                scoreService,
                screenManager,
                snackController,
                saveManager,
                scoreText);
            ConfigureResultController(
                resultController,
                screenManager,
                scoreService,
                finalScoreText,
                highScoreText,
                newRecordText,
                shareButton,
                result.GetComponent<RectTransform>());
            ConfigureScreenPresentation(
                presentationController,
                screenManager,
                title,
                characterSelect,
                game,
                result);

            title.SetActive(true);
            characterSelect.SetActive(false);
            game.SetActive(false);
            result.SetActive(false);
            credits.SetActive(false);
            howToPlay.SetActive(false);

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            SetBuildScene();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            Selection.activeGameObject = root;
            Debug.Log("Phase 1 through Phase 7 scene setup completed.");
        }

        private static Scene LoadScene()
        {
            if (System.IO.File.Exists(ScenePath))
            {
                return EditorSceneManager.OpenScene(ScenePath);
            }

            return EditorSceneManager.NewScene(
                NewSceneSetup.DefaultGameObjects,
                NewSceneMode.Single);
        }

        private static void ConfigureScreenManager(
            ScreenManager manager,
            InputManager inputManager,
            GameObject title,
            GameObject characterSelect,
            GameObject game,
            GameObject result,
            GameObject credits,
            GameObject howToPlay)
        {
            SerializedObject serializedManager = new SerializedObject(manager);
            serializedManager.FindProperty("inputManager").objectReferenceValue = inputManager;
            serializedManager.FindProperty("titlePanel").objectReferenceValue = title;
            serializedManager.FindProperty("characterSelectPanel").objectReferenceValue = characterSelect;
            serializedManager.FindProperty("gamePanel").objectReferenceValue = game;
            serializedManager.FindProperty("resultPanel").objectReferenceValue = result;
            serializedManager.FindProperty("creditsOverlay").objectReferenceValue = credits;
            serializedManager.FindProperty("howToPlayOverlay").objectReferenceValue = howToPlay;
            serializedManager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBuildScene()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
        }

        private static CharacterDefinition[] CreateDefaultCharacters()
        {
            return new[]
            {
                CreateCharacter("mame", "まめ", new Color(0.96f, 0.82f, 0.43f)),
                CreateCharacter("kuro", "くろ", new Color(0.18f, 0.20f, 0.24f)),
                CreateCharacter("shiro", "しろ", new Color(0.92f, 0.94f, 0.95f))
            };
        }

        private static CharacterDefinition CreateCharacter(
            string id,
            string displayName,
            Color color)
        {
            if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
            {
                AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
            }

            if (!AssetDatabase.IsValidFolder(CharacterFolder))
            {
                AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Characters");
            }

            string assetPath = $"{CharacterFolder}/{id}.asset";
            CharacterDefinition definition = AssetDatabase.LoadAssetAtPath<CharacterDefinition>(assetPath);
            if (definition == null)
            {
                definition = ScriptableObject.CreateInstance<CharacterDefinition>();
                AssetDatabase.CreateAsset(definition, assetPath);
            }

            SerializedObject serialized = new SerializedObject(definition);
            serialized.FindProperty("characterId").stringValue = id;
            serialized.FindProperty("displayName").stringValue = displayName;
            serialized.FindProperty("placeholderColor").colorValue = color;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(definition);
            return definition;
        }

        private static void ConfigureCharacterController(
            CharacterSelectController controller,
            InputManager inputManager,
            ScreenManager screenManager,
            CharacterDefinition[] characters,
            Image[] selectionVisuals,
            Text selectionName,
            Image gameVisual,
            Text gameCharacterName)
        {
            SerializedObject serialized = new SerializedObject(controller);
            serialized.FindProperty("inputManager").objectReferenceValue = inputManager;
            serialized.FindProperty("screenManager").objectReferenceValue = screenManager;
            SerializedProperty definitions = serialized.FindProperty("characters");
            definitions.arraySize = characters.Length;
            for (int i = 0; i < characters.Length; i++)
            {
                definitions.GetArrayElementAtIndex(i).objectReferenceValue = characters[i];
            }

            SerializedProperty visuals = serialized.FindProperty("selectionVisuals");
            visuals.arraySize = selectionVisuals.Length;
            for (int i = 0; i < selectionVisuals.Length; i++)
            {
                visuals.GetArrayElementAtIndex(i).objectReferenceValue = selectionVisuals[i];
            }
            serialized.FindProperty("selectionName").objectReferenceValue = selectionName;
            serialized.FindProperty("gameVisual").objectReferenceValue = gameVisual;
            serialized.FindProperty("gameCharacterName").objectReferenceValue = gameCharacterName;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureSnackController(
            SnackController controller,
            InputManager inputManager,
            ScreenManager screenManager,
            RectTransform snack,
            RectTransform track,
            RectTransform homeMarker,
            RectTransform mouthMarker,
            Text distanceText,
            Text statusText)
        {
            SerializedObject serialized = new SerializedObject(controller);
            serialized.FindProperty("inputManager").objectReferenceValue = inputManager;
            serialized.FindProperty("screenManager").objectReferenceValue = screenManager;
            serialized.FindProperty("snackRect").objectReferenceValue = snack;
            serialized.FindProperty("trackRect").objectReferenceValue = track;
            serialized.FindProperty("homeMarker").objectReferenceValue = homeMarker;
            serialized.FindProperty("mouthMarker").objectReferenceValue = mouthMarker;
            serialized.FindProperty("distanceText").objectReferenceValue = distanceText;
            serialized.FindProperty("statusText").objectReferenceValue = statusText;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static DifficultyConfig CreateDifficultyConfig()
        {
            if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
            {
                AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
            }

            if (!AssetDatabase.IsValidFolder(DifficultyFolder))
            {
                AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Difficulty");
            }

            const string assetPath = DifficultyFolder + "/DefaultDifficulty.asset";
            DifficultyConfig config = AssetDatabase.LoadAssetAtPath<DifficultyConfig>(assetPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<DifficultyConfig>();
                AssetDatabase.CreateAsset(config, assetPath);
            }

            SerializedObject serialized = new SerializedObject(config);
            SerializedProperty reactionDelays = serialized.FindProperty("reactionDelays");
            float[] defaults = { 0.8f, 0.65f, 0.45f, 0.25f };
            reactionDelays.arraySize = defaults.Length;
            for (int i = 0; i < defaults.Length; i++)
            {
                reactionDelays.GetArrayElementAtIndex(i).floatValue = defaults[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
            return config;
        }

        private static void ConfigureDifficultyManager(
            DifficultyManager manager,
            ScreenManager screenManager,
            SnackController snackController,
            DifficultyConfig config,
            Text dangerText,
            Text delayText,
            Text elapsedText)
        {
            SerializedObject serialized = new SerializedObject(manager);
            serialized.FindProperty("screenManager").objectReferenceValue = screenManager;
            serialized.FindProperty("snackController").objectReferenceValue = snackController;
            serialized.FindProperty("config").objectReferenceValue = config;
            serialized.FindProperty("dangerText").objectReferenceValue = dangerText;
            serialized.FindProperty("delayText").objectReferenceValue = delayText;
            serialized.FindProperty("elapsedText").objectReferenceValue = elapsedText;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureBiteController(
            CharacterBiteController controller,
            ScreenManager screenManager,
            SnackController snackController,
            DifficultyManager difficultyManager,
            RectTransform characterVisual,
            Text attackText)
        {
            SerializedObject serialized = new SerializedObject(controller);
            serialized.FindProperty("screenManager").objectReferenceValue = screenManager;
            serialized.FindProperty("snackController").objectReferenceValue = snackController;
            serialized.FindProperty("difficultyManager").objectReferenceValue = difficultyManager;
            serialized.FindProperty("characterVisual").objectReferenceValue = characterVisual;
            serialized.FindProperty("attackText").objectReferenceValue = attackText;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureScoreService(
            ScoreService service,
            ScreenManager screenManager,
            SnackController snackController,
            SaveManager saveManager,
            Text scoreText)
        {
            SerializedObject serialized = new SerializedObject(service);
            serialized.FindProperty("screenManager").objectReferenceValue = screenManager;
            serialized.FindProperty("snackController").objectReferenceValue = snackController;
            serialized.FindProperty("saveManager").objectReferenceValue = saveManager;
            serialized.FindProperty("scoreText").objectReferenceValue = scoreText;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureResultController(
            ResultController controller,
            ScreenManager screenManager,
            ScoreService scoreService,
            Text finalScoreText,
            Text highScoreText,
            Text newRecordText,
            Button shareButton,
            RectTransform resultContent)
        {
            SerializedObject serialized = new SerializedObject(controller);
            serialized.FindProperty("screenManager").objectReferenceValue = screenManager;
            serialized.FindProperty("scoreService").objectReferenceValue = scoreService;
            serialized.FindProperty("finalScoreText").objectReferenceValue = finalScoreText;
            serialized.FindProperty("highScoreText").objectReferenceValue = highScoreText;
            serialized.FindProperty("newRecordText").objectReferenceValue = newRecordText;
            serialized.FindProperty("shareButton").objectReferenceValue = shareButton;
            serialized.FindProperty("resultContent").objectReferenceValue = resultContent;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureVisualPresenter(
            CharacterVisualPresenter presenter,
            DifficultyManager difficultyManager,
            CharacterSelectController characterSelectController,
            CharacterBiteController biteController,
            SnackController snackController,
            Image characterImage)
        {
            SerializedObject serialized = new SerializedObject(presenter);
            serialized.FindProperty("difficultyManager").objectReferenceValue = difficultyManager;
            serialized.FindProperty("characterSelectController").objectReferenceValue = characterSelectController;
            serialized.FindProperty("biteController").objectReferenceValue = biteController;
            serialized.FindProperty("snackController").objectReferenceValue = snackController;
            serialized.FindProperty("characterImage").objectReferenceValue = characterImage;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureScreenPresentation(
            ScreenPresentationController presentationController,
            ScreenManager screenManager,
            GameObject title,
            GameObject characterSelect,
            GameObject game,
            GameObject result)
        {
            GameObject[] panels = { title, characterSelect, game, result };
            ScreenId[] ids =
            {
                ScreenId.Title,
                ScreenId.CharacterSelect,
                ScreenId.Game,
                ScreenId.Result
            };
            SerializedObject serialized = new SerializedObject(presentationController);
            serialized.FindProperty("screenManager").objectReferenceValue = screenManager;
            SerializedProperty bindings = serialized.FindProperty("panels");
            bindings.arraySize = panels.Length;
            for (int i = 0; i < panels.Length; i++)
            {
                CanvasGroup group = panels[i].GetComponent<CanvasGroup>();
                if (group == null)
                {
                    group = panels[i].AddComponent<CanvasGroup>();
                }

                SerializedProperty binding = bindings.GetArrayElementAtIndex(i);
                binding.FindPropertyRelative("screen").enumValueIndex = (int)ids[i];
                binding.FindPropertyRelative("group").objectReferenceValue = group;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreateChild(GameObject parent, string name)
        {
            GameObject child = new GameObject(name);
            child.transform.SetParent(parent.transform, false);
            return child;
        }

        private static GameObject CreateScreen(
            GameObject parent,
            string name,
            Color color)
        {
            RectTransform rect = CreateRectChild(parent, name, Vector2.zero, Vector2.one);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return rect.gameObject;
        }

        private static GameObject CreateOverlay(
            GameObject parent,
            string name,
            Color color)
        {
            GameObject overlay = CreateScreen(parent, name, color);
            overlay.transform.SetAsLastSibling();
            return overlay;
        }

        private static RectTransform CreateRectChild(
            GameObject parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax)
        {
            GameObject child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent.transform, false);
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static Text CreateText(
            GameObject parent,
            string name,
            string content,
            int fontSize,
            Vector2 position)
        {
            RectTransform rect = CreateRectChild(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
            rect.sizeDelta = new Vector2(940f, 600f);
            rect.anchoredPosition = position;

            Text text = rect.gameObject.AddComponent<Text>();
            text.text = content;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.supportRichText = false;
            return text;
        }

        private static Image CreateRoundedVisual(
            GameObject parent,
            string name,
            Vector2 position,
            Color color)
        {
            RectTransform rect = CreateRectChild(
                parent,
                name,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f));
            rect.sizeDelta = new Vector2(300f, 300f);
            rect.anchoredPosition = position;

            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Button CreateButton(
            GameObject parent,
            string name,
            string label,
            Vector2 position)
        {
            RectTransform rect = CreateRectChild(
                parent,
                name,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f));
            rect.sizeDelta = new Vector2(360f, 110f);
            rect.anchoredPosition = position;
            Image background = rect.gameObject.AddComponent<Image>();
            background.color = new Color(0.08f, 0.65f, 0.92f);
            Button button = rect.gameObject.AddComponent<Button>();

            Text text = CreateText(rect.gameObject, "Label", label, 40, Vector2.zero);
            RectTransform labelRect = text.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            labelRect.sizeDelta = Vector2.zero;
            text.raycastTarget = false;
            return button;
        }

        private static RectTransform CreateMarker(
            GameObject parent,
            string name,
            Vector2 position,
            Vector2 size,
            Color color)
        {
            RectTransform rect = CreateRectChild(
                parent,
                name,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f));
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }
    }
}
