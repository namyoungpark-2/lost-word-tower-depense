using UnityEngine;
using RandomTD.Core;
using RandomTD.Data;
using RandomTD.UI;
using RandomTD.Rendering;

namespace RandomTD.Managers
{
    public enum ScreenState { Title, Game }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] BattlefieldRenderer battlefieldRenderer;
        [SerializeField] UIManager uiManager;
        [SerializeField] EffectsManager effectsManager;

        GameState _state;
        GameSnapshot _snapshot;
        ScreenState _screen = ScreenState.Title;
        string _selectedDifficulty = "normal";

        public GameSnapshot Snapshot => _snapshot;
        public GameState State => _state;
        public ScreenState CurrentScreen => _screen;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        void Start()
        {
            if (battlefieldRenderer == null)
                battlefieldRenderer = FindAnyObjectByType<BattlefieldRenderer>();
            if (uiManager == null)
                uiManager = FindAnyObjectByType<UIManager>();
            if (effectsManager == null)
                effectsManager = FindAnyObjectByType<EffectsManager>();

            if (uiManager == null || battlefieldRenderer == null || effectsManager == null)
            {
                Debug.LogError("[GameManager] Could not find BattlefieldRenderer, UIManager, or EffectsManager in scene.");
                return;
            }
            ShowTitle();
        }

        void Update()
        {
            if (_screen != ScreenState.Game || _state == null) return;
            if (_state.paused || _state.gameOver) return;

            try
            {
                float dt = Mathf.Min(0.033f, Time.deltaTime);
                GameEngine.UpdateGame(_state, dt);
                RefreshSnapshot();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[GameManager] Update error: {e}");
            }
        }

        // ─── Screen Management ───────────────────────────────────────────────────
        public void ShowTitle()
        {
            _screen = ScreenState.Title;
            if (uiManager) uiManager.ShowTitleScreen();
            if (battlefieldRenderer) battlefieldRenderer.gameObject.SetActive(false);
        }

        public void StartGame(string difficulty)
        {
            _selectedDifficulty = difficulty;
            _state = GameEngine.InitializeGame(difficulty);

            // 먼저 화면 전환 & 활성화, 그 다음 렌더링
            _screen = ScreenState.Game;
            if (battlefieldRenderer) battlefieldRenderer.gameObject.SetActive(true);
            if (uiManager) uiManager.ShowGameScreen();
            RefreshSnapshot();
        }

        public void RestartGame()
        {
            _state = GameEngine.InitializeGame(_selectedDifficulty);
            _screen = ScreenState.Game;
            if (battlefieldRenderer) battlefieldRenderer.gameObject.SetActive(true);
            if (uiManager) uiManager.ShowGameScreen();
            RefreshSnapshot();
        }

        public void GoToTitle()
        {
            ShowTitle();
        }

        // ─── Game Actions ────────────────────────────────────────────────────────
        public void OnSlotPress(int index)
        {
            if (_state == null) return;
            GameEngine.HandleSlotPress(_state, index);
            RefreshSnapshot();
        }

        public void OnSummon()
        {
            if (_state == null) return;
            GameEngine.SummonRandomUnit(_state);
            RefreshSnapshot();
        }

        public void OnUpgradeSummonProb()
        {
            if (_state == null) return;
            GameEngine.UpgradeSummonProb(_state);
            RefreshSnapshot();
        }

        public void OnToggleAutoSummon()
        {
            if (_state == null) return;
            GameEngine.ToggleAutoSummon(_state);
            RefreshSnapshot();
        }

        public void OnSell()
        {
            if (_state == null) return;
            GameEngine.SellSelectedTower(_state);
            RefreshSnapshot();
        }

        public void OnLevelUp()
        {
            if (_state == null || _state.selectedIndex == null) return;
            GameEngine.LevelUpUnit(_state, _state.selectedIndex.Value);
            RefreshSnapshot();
        }

        public void OnSetSpeed(float mult)
        {
            if (_state == null) return;
            GameEngine.SetSpeed(_state, mult);
            RefreshSnapshot();
        }

        public void OnSkipWave()
        {
            if (_state == null) return;
            GameEngine.SkipWave(_state);
            RefreshSnapshot();
        }

        public void OnTogglePause()
        {
            if (_state == null) return;
            GameEngine.TogglePause(_state);
            RefreshSnapshot();
        }

        // ─── Snapshot ────────────────────────────────────────────────────────────
        void RefreshSnapshot()
        {
            _snapshot = GameEngine.SnapshotGame(_state);
            if (battlefieldRenderer) battlefieldRenderer.Render(_snapshot);
            if (effectsManager) effectsManager.UpdateEffects(_snapshot);
            if (uiManager) uiManager.UpdateGameUI(_snapshot);
        }
    }
}
