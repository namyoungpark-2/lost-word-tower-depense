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
            // ─── Camera ──────────────────────────────────────────────────────────
            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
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
            var titleGo = CreatePanel("TitleScreen", canvasGo.transform);
            CreateText("Title", titleGo.transform, "⚔️ 운빨 디펜스", 48, TextAlignmentOptions.Center);
            CreateText("Subtitle", titleGo.transform, "랜덤 타워 디펜스 · 80 웨이브 돌파!", 18, TextAlignmentOptions.Center);
            CreateButton("NormalBtn", titleGo.transform, "🌿 보통");
            CreateButton("HardBtn", titleGo.transform, "🔥 어려움");
            CreateButton("HellBtn", titleGo.transform, "💀 지옥");

            // Game Screen
            var gameGo = CreatePanel("GameScreen", canvasGo.transform);
            gameGo.SetActive(false);

            // Header
            var headerGo = CreatePanel("Header", gameGo.transform);
            CreateText("WaveText", headerGo.transform, "Wave 1/80", 14);
            CreateText("GoldText", headerGo.transform, "150", 14);
            CreateText("LifeText", headerGo.transform, "20/20", 14);
            CreateText("KillsText", headerGo.transform, "0", 14);
            CreateText("TimeText", headerGo.transform, "0:00", 14);
            CreateText("PhaseText", headerGo.transform, "", 12);

            // Action Bar
            var actionGo = CreatePanel("ActionBar", gameGo.transform);
            CreateButton("SummonBtn", actionGo.transform, "✨ 소환 30G");
            CreateButton("UpgradeProbBtn", actionGo.transform, "📈 확률↑ 60G");
            CreateButton("AutoSummonBtn", actionGo.transform, "⏹ 자동OFF");
            CreateButton("LevelUpBtn", actionGo.transform, "⬆ 강화");
            CreateButton("SellBtn", actionGo.transform, "💰 판매");
            CreateButton("PauseBtn", actionGo.transform, "⏸ 정지");
            CreateButton("RestartBtn", actionGo.transform, "🔁 재시작");
            CreateButton("SkipWaveBtn", actionGo.transform, "⏭ 스킵");
            CreateButton("Speed1x", actionGo.transform, "1x");
            CreateButton("Speed2x", actionGo.transform, "2x");
            CreateButton("Speed3x", actionGo.transform, "3x");

            // Selected Unit Panel
            CreatePanel("SelectedUnitCard", gameGo.transform);

            // Log Panel
            var logGo = CreatePanel("LogPanel", gameGo.transform);
            for (int i = 0; i < 8; i++)
                CreateText($"LogEntry{i}", logGo.transform, "", 11);

            // Game Over Modal
            var modalGo = CreatePanel("GameOverModal", canvasGo.transform);
            modalGo.SetActive(false);
            CreateText("GameOverTitle", modalGo.transform, "패배", 36, TextAlignmentOptions.Center);
            CreateButton("RestartModalBtn", modalGo.transform, "🔁 다시 시작");
            CreateButton("TitleModalBtn", modalGo.transform, "🏠 타이틀로");

            // Pause overlay
            var pauseGo = CreatePanel("PauseOverlay", canvasGo.transform);
            pauseGo.SetActive(false);
            CreateText("PauseTitle", pauseGo.transform, "⏸ 일시정지", 36, TextAlignmentOptions.Center);

            // ─── Event System ────────────────────────────────────────────────────
            if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var esGo = new GameObject("EventSystem");
                esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            Debug.Log("[RandomTD] 씬 셋업 완료! 프리팹과 SerializeField 참조를 인스펙터에서 연결해주세요.");
            EditorUtility.SetDirty(gmGo);
        }

        [MenuItem("RandomTD/Create Prefabs")]
        public static void CreatePrefabs()
        {
            string prefabPath = "Assets/Prefabs";
            if (!AssetDatabase.IsValidFolder(prefabPath))
                AssetDatabase.CreateFolder("Assets", "Prefabs");

            // Enemy prefab
            CreateEntityPrefab("EnemyPrefab", prefabPath, true);
            // Projectile prefab
            CreateEntityPrefab("ProjectilePrefab", prefabPath, false);
            // Tower Slot prefab
            CreateSlotPrefab("TowerSlotPrefab", prefabPath);
            // Floating text prefab
            CreateFloatingTextPrefab("FloatingTextPrefab", prefabPath);

            AssetDatabase.Refresh();
            Debug.Log("[RandomTD] 프리팹 생성 완료! Assets/Prefabs 폴더를 확인하세요.");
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

        static UnityEngine.UI.Button CreateButton(string name, Transform parent, string label)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(200, 50);
            var img = go.AddComponent<UnityEngine.UI.Image>();
            img.color = new Color(0.11f, 0.31f, 0.85f);
            var btn = go.AddComponent<UnityEngine.UI.Button>();

            var txtGo = new GameObject("Text");
            txtGo.transform.SetParent(go.transform, false);
            var txtRt = txtGo.AddComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero; txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = Vector2.zero; txtRt.offsetMax = Vector2.zero;
            var tmp = txtGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 16;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            return btn;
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
    }
}
#endif
