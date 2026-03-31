#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using TMPro;
using RandomTD.Managers;
using RandomTD.Rendering;
using RandomTD.UI;
using RandomTD.Entities;

namespace RandomTD.Editor
{
    /// <summary>
    /// Unity 에디터에서 Menu > RandomTD > Setup Scene으로 씬을 자동 구성합니다.
    /// 프리팹, 머티리얼 등은 수동으로 연결해야 합니다.
    /// </summary>
    public static class SceneSetup
    {
        [MenuItem("RandomTD/Setup Scene")]
        public static void SetupGameScene()
        {
            // ─── Clean up previous runs (destroy ALL root objects) ─────────────────
            // Destroy every root GameObject in the scene to guarantee no duplicates
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var roots = scene.GetRootGameObjects();
            foreach (var root in roots)
                Object.DestroyImmediate(root);

            // ─── Camera ──────────────────────────────────────────────────────────
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.backgroundColor = new Color(0.024f, 0.04f, 0.06f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.transform.position = new Vector3(0, 0, -10);

            // ─── Game Manager ────────────────────────────────────────────────────
            var gmGo = new GameObject("GameManager");
            var gm = gmGo.AddComponent<GameManager>();

            // ─── Battlefield ─────────────────────────────────────────────────────
            var bfGo = new GameObject("Battlefield");
            var bf = bfGo.AddComponent<BattlefieldRenderer>();

            var pathGo = new GameObject("PathLine");
            pathGo.transform.SetParent(bfGo.transform);
            var pathLr = pathGo.AddComponent<LineRenderer>();
            pathLr.material = new Material(Shader.Find("Sprites/Default"));

            var enemyContainer = new GameObject("Enemies");
            enemyContainer.transform.SetParent(bfGo.transform);
            var projectileContainer = new GameObject("Projectiles");
            projectileContainer.transform.SetParent(bfGo.transform);
            var slotContainer = new GameObject("Slots");
            slotContainer.transform.SetParent(bfGo.transform);
            var effectContainer = new GameObject("Effects");
            effectContainer.transform.SetParent(bfGo.transform);

            // ─── Effects Manager ─────────────────────────────────────────────────
            var efGo = new GameObject("EffectsManager");
            efGo.AddComponent<EffectsManager>();

            // ─── Canvas (UI) ─────────────────────────────────────────────────────
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>().uiScaleMode =
                UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.GetComponent<UnityEngine.UI.CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
            canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            var uiGo = new GameObject("UIManager");
            uiGo.transform.SetParent(canvasGo.transform, false);
            uiGo.AddComponent<UIManager>();

            // Title Screen
            // Title Screen — 배경 이미지 + 난이도 버튼
            var titleGo = CreatePanel("TitleScreen", canvasGo.transform);

            // 배경 이미지 (전체 화면)
            var bgGo = new GameObject("Background");
            bgGo.transform.SetParent(titleGo.transform, false);
            var bgRt = bgGo.AddComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;
            var bgRaw = bgGo.AddComponent<UnityEngine.UI.RawImage>();
            var titleTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Sprites/UI/title_background.png");
            if (titleTex != null)
                bgRaw.texture = titleTex;
            else
                Debug.LogWarning("[RandomTD] title_background.png not found at Assets/Sprites/UI/");
            bgRaw.color = Color.white;

            // 버튼 컨테이너 — 하단 중앙
            var btnContainer = new GameObject("ButtonContainer");
            btnContainer.transform.SetParent(titleGo.transform, false);
            var btnRt = btnContainer.AddComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(0.2f, 0);
            btnRt.anchorMax = new Vector2(0.8f, 0);
            btnRt.pivot = new Vector2(0.5f, 0);
            btnRt.anchoredPosition = new Vector2(0, 40);
            btnRt.sizeDelta = new Vector2(0, 220);
            var btnLayout = btnContainer.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            btnLayout.spacing = 15;
            btnLayout.childAlignment = TextAnchor.MiddleCenter;
            btnLayout.childControlWidth = true;
            btnLayout.childControlHeight = false;
            btnLayout.childForceExpandWidth = true;
            btnLayout.childForceExpandHeight = false;
            btnLayout.padding = new RectOffset(20, 20, 10, 10);

            CreateButton("NormalBtn", btnContainer.transform, "Normal", new Color(0.14f, 0.60f, 0.26f, 0.9f));
            CreateButton("HardBtn",   btnContainer.transform, "Hard",   new Color(0.80f, 0.36f, 0.08f, 0.9f));
            CreateButton("HellBtn",   btnContainer.transform, "Hell",   new Color(0.70f, 0.10f, 0.10f, 0.9f));

            // Game Screen
            var gameGo = CreatePanel("GameScreen", canvasGo.transform);
            gameGo.SetActive(false);

            // Header — 화면 상단 고정
            var headerGo = CreateAnchoredPanel("Header", gameGo.transform,
                new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), // top stretch
                Vector2.zero, new Vector2(0, 50));
            headerGo.GetComponent<UnityEngine.UI.Image>().color = new Color(0, 0, 0, 0.6f);
            AddHorizontalLayout(headerGo, 10, TextAnchor.MiddleLeft);
            CreateText("WaveText",  headerGo.transform, "Wave 1/80", 14);
            CreateText("GoldText",  headerGo.transform, "G: 150",    14);
            CreateText("LifeText",  headerGo.transform, "HP: 20/20", 14);
            CreateText("KillsText", headerGo.transform, "K: 0",      14);
            CreateText("TimeText",  headerGo.transform, "T: 0:00",   14);
            CreateText("PhaseText", headerGo.transform, "",          12);

            // Action Bar — 화면 하단 고정
            var actionGo = CreateAnchoredPanel("ActionBar", gameGo.transform,
                new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), // bottom stretch
                Vector2.zero, new Vector2(0, 60));
            actionGo.GetComponent<UnityEngine.UI.Image>().color = new Color(0, 0, 0, 0.7f);
            AddHorizontalLayout(actionGo, 4, TextAnchor.MiddleCenter);
            CreateButton("SummonBtn",      actionGo.transform, "Summon 30G");
            CreateButton("UpgradeProbBtn", actionGo.transform, "Prob+");
            CreateButton("AutoSummonBtn",  actionGo.transform, "Auto OFF");
            CreateButton("LevelUpBtn",     actionGo.transform, "Enhance");
            CreateButton("SellBtn",        actionGo.transform, "Sell");
            CreateButton("PauseBtn",       actionGo.transform, "Pause");
            CreateButton("RestartBtn",     actionGo.transform, "Restart");
            CreateButton("SkipWaveBtn",    actionGo.transform, "Skip");
            CreateButton("Speed1x",        actionGo.transform, "1x");
            CreateButton("Speed2x",        actionGo.transform, "2x");
            CreateButton("Speed3x",        actionGo.transform, "3x");

            // Selected Unit Panel — 우측, 액션바 위
            var unitCardGo = CreateAnchoredPanel("SelectedUnitCard", gameGo.transform,
                new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), // bottom-right
                new Vector2(-10, 70), new Vector2(280, 180));
            unitCardGo.GetComponent<UnityEngine.UI.Image>().color = new Color(0, 0, 0, 0.5f);
            AddVerticalLayout(unitCardGo, 4, TextAnchor.UpperLeft);

            // Log Panel — 좌측, 액션바 위 (클리핑)
            var logGo = CreateAnchoredPanel("LogPanel", gameGo.transform,
                new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), // bottom-left
                new Vector2(10, 70), new Vector2(380, 160));
            logGo.GetComponent<UnityEngine.UI.Image>().color = new Color(0, 0, 0, 0.4f);
            logGo.AddComponent<UnityEngine.UI.Mask>().showMaskGraphic = true;
            AddVerticalLayout(logGo, 2, TextAnchor.UpperLeft);
            for (int i = 0; i < 8; i++)
                CreateText($"LogEntry{i}", logGo.transform, "", 11);

            // Game Over Modal
            var modalGo = CreatePanel("GameOverModal", canvasGo.transform);
            modalGo.SetActive(false);
            AddVerticalLayout(modalGo, 16, TextAnchor.MiddleCenter);
            CreateText("GameOverTitle", modalGo.transform, "Defeat", 48, TextAlignmentOptions.Center);
            CreateSpacer(modalGo.transform, 30);
            CreateButton("RestartModalBtn", modalGo.transform, "Restart");
            CreateButton("TitleModalBtn",   modalGo.transform, "Title");

            // Pause overlay
            var pauseGo = CreatePanel("PauseOverlay", canvasGo.transform);
            pauseGo.SetActive(false);
            AddVerticalLayout(pauseGo, 0, TextAnchor.MiddleCenter);
            CreateText("PauseTitle", pauseGo.transform, "Paused", 36, TextAlignmentOptions.Center);

            // ─── Event System ────────────────────────────────────────────────────
            var existingEs = Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>();
            if (existingEs == null)
            {
                var esGo = new GameObject("EventSystem");
                esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
            else if (existingEs.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>() == null)
            {
                existingEs.gameObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            // ─── Auto-wire SerializeField references ─────────────────────────────
            var efManager = efGo.GetComponent<EffectsManager>();
            var uiManagerComp = uiGo.GetComponent<UIManager>();

            // GameManager references
            var gmSO = new SerializedObject(gm);
            gmSO.FindProperty("battlefieldRenderer").objectReferenceValue = bf;
            gmSO.FindProperty("uiManager").objectReferenceValue = uiManagerComp;
            gmSO.FindProperty("effectsManager").objectReferenceValue = efManager;
            gmSO.ApplyModifiedProperties();

            // BattlefieldRenderer containers
            var bfSO = new SerializedObject(bf);
            bfSO.FindProperty("pathLineRenderer").objectReferenceValue = pathLr;
            bfSO.FindProperty("enemyContainer").objectReferenceValue = enemyContainer.transform;
            bfSO.FindProperty("projectileContainer").objectReferenceValue = projectileContainer.transform;
            bfSO.FindProperty("slotContainer").objectReferenceValue = slotContainer.transform;
            bfSO.FindProperty("effectContainer").objectReferenceValue = effectContainer.transform;
            bfSO.ApplyModifiedProperties();

            // EffectsManager container
            var efSO = new SerializedObject(efManager);
            efSO.FindProperty("effectContainer").objectReferenceValue = effectContainer.transform;
            efSO.ApplyModifiedProperties();

            EditorUtility.SetDirty(gmGo);

            // Create prefabs and wire them immediately
            CreatePrefabs();

            // Configure sprite sheet
            ConfigureSpriteSheet();

            Debug.Log("[RandomTD] Scene setup complete! Press Play to start.");
        }

        [MenuItem("RandomTD/Create Prefabs")]
        public static void CreatePrefabs()
        {
            string prefabPath = "Assets/Prefabs";
            if (!AssetDatabase.IsValidFolder(prefabPath))
                AssetDatabase.CreateFolder("Assets", "Prefabs");

            CreateEntityPrefab("EnemyPrefab", prefabPath, true);
            CreateEntityPrefab("ProjectilePrefab", prefabPath, false);
            CreateSlotPrefab("TowerSlotPrefab", prefabPath);
            CreateFloatingTextPrefab("FloatingTextPrefab", prefabPath);

            AssetDatabase.Refresh();

            // Wire prefabs to BattlefieldRenderer in scene
            var bf = Object.FindAnyObjectByType<BattlefieldRenderer>();
            if (bf != null)
            {
                var bfSO = new SerializedObject(bf);
                bfSO.FindProperty("enemyPrefab").objectReferenceValue =
                    AssetDatabase.LoadAssetAtPath<GameObject>($"{prefabPath}/EnemyPrefab.prefab");
                bfSO.FindProperty("projectilePrefab").objectReferenceValue =
                    AssetDatabase.LoadAssetAtPath<GameObject>($"{prefabPath}/ProjectilePrefab.prefab");
                bfSO.FindProperty("towerSlotPrefab").objectReferenceValue =
                    AssetDatabase.LoadAssetAtPath<GameObject>($"{prefabPath}/TowerSlotPrefab.prefab");
                bfSO.FindProperty("floatingTextPrefab").objectReferenceValue =
                    AssetDatabase.LoadAssetAtPath<GameObject>($"{prefabPath}/FloatingTextPrefab.prefab");
                bfSO.ApplyModifiedProperties();
                EditorUtility.SetDirty(bf);
                Debug.Log("[RandomTD] Prefabs created and wired to BattlefieldRenderer.");
            }
            else
            {
                Debug.Log("[RandomTD] Prefabs created. Run Setup Scene first to wire them automatically.");
            }
        }

        static void CreateEntityPrefab(string name, string path, bool isEnemy)
        {
            var go = new GameObject(name);

            var body = new GameObject("Body");
            body.transform.SetParent(go.transform);
            var sr = body.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite();
            sr.sortingOrder = isEnemy ? 5 : 8;

            if (isEnemy)
            {
                var shadow = new GameObject("Shadow");
                shadow.transform.SetParent(go.transform);
                var shadowSr = shadow.AddComponent<SpriteRenderer>();
                shadowSr.sprite = CreateCircleSprite();
                shadowSr.sortingOrder = 4;

                var hpBg = new GameObject("HpBarBg");
                hpBg.transform.SetParent(go.transform);
                var hpBgSr = hpBg.AddComponent<SpriteRenderer>();
                hpBgSr.sprite = CreateSquareSprite();
                hpBgSr.color = new Color(0, 0, 0, 0.6f);
                hpBgSr.sortingOrder = 6;
                hpBg.transform.localScale = new Vector3(0.7f, 0.08f, 1f);
                hpBg.transform.localPosition = new Vector3(0, 0.4f, 0);

                var hpFill = new GameObject("HpBarFill");
                hpFill.transform.SetParent(hpBg.transform);
                var hpFillSr = hpFill.AddComponent<SpriteRenderer>();
                hpFillSr.sprite = CreateSquareSprite();
                hpFillSr.color = Color.green;
                hpFillSr.sortingOrder = 7;
                hpFill.transform.localScale = Vector3.one;

                go.AddComponent<EnemyView>();
            }
            else
            {
                var glow = new GameObject("Glow");
                glow.transform.SetParent(go.transform);
                var glowSr = glow.AddComponent<SpriteRenderer>();
                glowSr.sprite = CreateCircleSprite();
                glowSr.sortingOrder = 7;

                go.AddComponent<ProjectileView>();
            }

            PrefabUtility.SaveAsPrefabAsset(go, $"{path}/{name}.prefab");
            Object.DestroyImmediate(go);
        }

        static void CreateSlotPrefab(string name, string path)
        {
            var go = new GameObject(name);

            var platform = new GameObject("Platform");
            platform.transform.SetParent(go.transform);
            var sr = platform.AddComponent<SpriteRenderer>();
            sr.sprite = CreateSquareSprite();
            sr.sortingOrder = 2;

            var selGlow = new GameObject("SelectionGlow");
            selGlow.transform.SetParent(go.transform);
            var glowSr = selGlow.AddComponent<SpriteRenderer>();
            glowSr.sprite = CreateSquareSprite();
            glowSr.sortingOrder = 3;

            var rangeRing = new GameObject("RangeRing");
            rangeRing.transform.SetParent(go.transform);
            var ringSr = rangeRing.AddComponent<SpriteRenderer>();
            ringSr.sprite = CreateCircleSprite();
            ringSr.sortingOrder = 1;

            var nameGo = new GameObject("Name");
            nameGo.transform.SetParent(go.transform);
            var nameTmp = nameGo.AddComponent<TextMeshPro>();
            nameTmp.fontSize = 2;
            nameTmp.alignment = TextAlignmentOptions.Center;
            nameTmp.sortingOrder = 10;

            var levelGo = new GameObject("Level");
            levelGo.transform.SetParent(go.transform);
            var lvTmp = levelGo.AddComponent<TextMeshPro>();
            lvTmp.fontSize = 1.5f;
            lvTmp.alignment = TextAlignmentOptions.Center;
            lvTmp.sortingOrder = 10;

            var emptyGo = new GameObject("Empty");
            emptyGo.transform.SetParent(go.transform);
            var emptyTmp = emptyGo.AddComponent<TextMeshPro>();
            emptyTmp.text = "+";
            emptyTmp.fontSize = 3;
            emptyTmp.alignment = TextAlignmentOptions.Center;
            emptyTmp.sortingOrder = 10;

            go.AddComponent<BoxCollider2D>().size = new Vector2(1.2f, 1.2f);
            go.AddComponent<TowerSlotView>();

            PrefabUtility.SaveAsPrefabAsset(go, $"{path}/{name}.prefab");
            Object.DestroyImmediate(go);
        }

        static void CreateFloatingTextPrefab(string name, string path)
        {
            var go = new GameObject(name);
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.fontSize = 3;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.sortingOrder = 100;
            go.AddComponent<FloatingTextView>();
            PrefabUtility.SaveAsPrefabAsset(go, $"{path}/{name}.prefab");
            Object.DestroyImmediate(go);
        }

        // ─── Helper: Create UI elements ──────────────────────────────────────────
        static GameObject CreatePanel(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return go;
        }

        static TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize, TextAlignmentOptions align = TextAlignmentOptions.Left)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(300, 40);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = align;
            tmp.color = new Color(0.8f, 0.88f, 1f);
            return tmp;
        }

        static UnityEngine.UI.Button CreateButton(string name, Transform parent, string label,
            Color? color = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(90, 50);
            var img = go.AddComponent<UnityEngine.UI.Image>();
            img.color = color ?? new Color(0.11f, 0.31f, 0.85f);
            var btn = go.AddComponent<UnityEngine.UI.Button>();
            var le = go.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredHeight = 50;
            le.minHeight = 50;

            var txtGo = new GameObject("Text");
            txtGo.transform.SetParent(go.transform, false);
            var txtRt = txtGo.AddComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero; txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = new Vector2(4, 0); txtRt.offsetMax = new Vector2(-4, 0);
            var tmp = txtGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 12;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.enableWordWrapping = false;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 8;
            tmp.fontSizeMax = 12;

            return btn;
        }

        // ─── Layout helpers ───────────────────────────────────────────────────────
        static void AddVerticalLayout(GameObject go, int spacing, TextAnchor anchor)
        {
            var vlg = go.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.childAlignment = anchor;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.padding = new RectOffset(40, 40, 40, 40);
        }

        static void AddHorizontalLayout(GameObject go, int spacing, TextAnchor anchor)
        {
            var hlg = go.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            hlg.spacing = spacing;
            hlg.childAlignment = anchor;
            hlg.childControlWidth = true;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = false;
            hlg.padding = new RectOffset(8, 8, 4, 4);
        }

        static GameObject CreateAnchoredPanel(string name, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
            Vector2 anchoredPos, Vector2 sizeDelta)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            go.AddComponent<UnityEngine.UI.Image>();
            return go;
        }

        static void CreateSpacer(Transform parent, float height)
        {
            var go = new GameObject("Spacer");
            go.transform.SetParent(parent, false);
            var le = go.AddComponent<UnityEngine.UI.LayoutElement>();
            le.preferredHeight = height;
            le.flexibleWidth = 1;
        }

        static Sprite CreateCircleSprite()
        {
            var tex = new Texture2D(64, 64);
            var center = new Vector2(32, 32);
            for (int x = 0; x < 64; x++)
                for (int y = 0; y < 64; y++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    tex.SetPixel(x, y, dist < 30 ? Color.white : Color.clear);
                }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64);
        }

        static Sprite CreateSquareSprite()
        {
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            for (int x = 0; x < 4; x++)
                for (int y = 0; y < 4; y++)
                    tex.SetPixel(x, y, Color.white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
        }
        // ─── Sprite Sheet Configuration ──────────────────────────────────────────
        [MenuItem("RandomTD/Configure Sprite Sheet")]
        public static void ConfigureSpriteSheet()
        {
            string path = "Assets/Resources/Sprites/game_spritesheet.png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) { Debug.LogWarning($"[RandomTD] Sprite sheet not found at {path}"); return; }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;

            // Image is 1152x922. Unity sprite rects use bottom-left origin.
            // y_unity = 922 - y_top - height
            const int H = 922;
            importer.spritesheet = new[]
            {
                // ─── Blue Mage frames (row 1, y_top ~105, h ~130) ─────
                MakeMeta("mage_idle",    5,   H-105-130,  80, 130),
                MakeMeta("mage_cast1",   95,  H-105-130,  90, 130),
                MakeMeta("mage_cast2",   195, H-105-130, 100, 130),
                MakeMeta("mage_cast3",   305, H-105-130,  90, 130),
                MakeMeta("mage_item",    405, H-105-130,  80, 130),
                // ─── Blue Mage frames (row 2, y_top ~240) ─────
                MakeMeta("mage_blue1",   5,   H-240-130,  80, 130),
                MakeMeta("mage_blue2",   95,  H-240-130,  90, 130),
                MakeMeta("mage_blue3",   195, H-240-130, 100, 130),
                MakeMeta("mage_blue4",   305, H-240-130,  90, 130),
                // ─── Gold Knight frames (row 3, y_top ~375, h ~135) ─────
                MakeMeta("knight_idle",   5,  H-375-135,  65, 135),
                MakeMeta("knight_walk1",  80, H-375-135,  65, 135),
                MakeMeta("knight_walk2", 155, H-375-135,  70, 135),
                MakeMeta("knight_atk1",  235, H-375-135,  85, 135),
                MakeMeta("knight_atk2",  330, H-375-135,  80, 135),
                MakeMeta("knight_atk3",  420, H-375-135,  80, 135),
                // ─── Gold Knight frames (row 4, y_top ~510) ─────
                MakeMeta("knight_def1",   5,  H-510-135,  70, 135),
                MakeMeta("knight_def2",  85,  H-510-135,  75, 135),
                MakeMeta("knight_def3", 170,  H-510-135,  90, 135),
                MakeMeta("knight_def4", 270,  H-510-135,  85, 135),
                MakeMeta("knight_def5", 365,  H-510-135,  85, 135),
                MakeMeta("knight_def6", 460,  H-510-135,  80, 135),
                // ─── Dark Creatures (row 5, y_top ~650, h ~130) ─────
                MakeMeta("enemy_idle",    5,  H-650-130,  90, 130),
                MakeMeta("enemy_walk1",  105, H-650-130,  85, 130),
                MakeMeta("enemy_walk2",  200, H-650-130,  90, 130),
                MakeMeta("enemy_walk3",  300, H-650-130,  85, 130),
                MakeMeta("enemy_walk4",  395, H-650-130,  90, 130),
                // ─── Dark Creatures (row 6, y_top ~785) ─────
                MakeMeta("enemy_atk1",    5,  H-785-130,  95, 130),
                MakeMeta("enemy_atk2",  110,  H-785-130,  90, 130),
                MakeMeta("enemy_atk3",  210,  H-785-130,  95, 130),
                MakeMeta("enemy_atk4",  315,  H-785-130,  90, 130),
                // ─── Environment ─────
                MakeMeta("tower_building", 590, H-10-280,  240, 280),
                MakeMeta("background",     840, H-10-250,  300, 250),
                // ─── Effects ─────
                MakeMeta("magic_purple", 530, H-660-140, 140, 140),
                MakeMeta("magic_blue",   690, H-660-140, 140, 140),
                // ─── UI ─────
                MakeMeta("tap_to_start", 840, H-840-55,  200, 55),
                // ─── Logo ─────
                MakeMeta("logo",          5, H-5-100,   285, 100),
            };

            importer.SaveAndReimport();
            Debug.Log($"[RandomTD] Sprite sheet configured with {importer.spritesheet.Length} sprites");
        }

        static SpriteMetaData MakeMeta(string name, float x, float y, float w, float h)
        {
            return new SpriteMetaData
            {
                name = name,
                rect = new Rect(x, y, w, h),
                alignment = (int)SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f)
            };
        }
    }
}
#endif
