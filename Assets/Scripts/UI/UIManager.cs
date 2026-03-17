using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using RandomTD.Core;
using RandomTD.Data;
using RandomTD.Managers;

namespace RandomTD.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("Screen Roots")]
        [SerializeField] GameObject titleScreen;
        [SerializeField] GameObject gameScreen;
        [SerializeField] GameObject gameOverModal;

        // ─── Title Screen ────────────────────────────────────────────────────────
        [Header("Title Screen")]
        [SerializeField] Button normalBtn;
        [SerializeField] Button hardBtn;
        [SerializeField] Button hellBtn;

        // ─── Header ──────────────────────────────────────────────────────────────
        [Header("Header")]
        [SerializeField] TextMeshProUGUI waveText;
        [SerializeField] TextMeshProUGUI goldText;
        [SerializeField] TextMeshProUGUI lifeText;
        [SerializeField] TextMeshProUGUI killsText;
        [SerializeField] TextMeshProUGUI timeText;
        [SerializeField] TextMeshProUGUI phaseText;
        [SerializeField] Image waveProgressFill;
        [SerializeField] TextMeshProUGUI bossWarningText;
        [SerializeField] TextMeshProUGUI difficultyLabel;

        // ─── Action Bar ──────────────────────────────────────────────────────────
        [Header("Action Bar")]
        [SerializeField] Button summonBtn;
        [SerializeField] TextMeshProUGUI summonBtnText;
        [SerializeField] Button upgradeProbBtn;
        [SerializeField] TextMeshProUGUI upgradeProbBtnText;
        [SerializeField] Button autoSummonBtn;
        [SerializeField] TextMeshProUGUI autoSummonBtnText;
        [SerializeField] Button levelUpBtn;
        [SerializeField] TextMeshProUGUI levelUpBtnText;
        [SerializeField] Button sellBtn;
        [SerializeField] Button pauseBtn;
        [SerializeField] TextMeshProUGUI pauseBtnText;
        [SerializeField] Button restartBtn;
        [SerializeField] Button skipWaveBtn;
        [SerializeField] Button speed1xBtn;
        [SerializeField] Button speed2xBtn;
        [SerializeField] Button speed3xBtn;

        // ─── Summon Prob Panel ───────────────────────────────────────────────────
        [Header("Summon Probability")]
        [SerializeField] TextMeshProUGUI probLevelText;
        [SerializeField] TextMeshProUGUI[] probGradeTexts;
        [SerializeField] Image[] probBarFills;

        // ─── Selected Unit Card ──────────────────────────────────────────────────
        [Header("Selected Unit")]
        [SerializeField] GameObject unitCardPanel;
        [SerializeField] GameObject unitCardEmpty;
        [SerializeField] TextMeshProUGUI unitName;
        [SerializeField] TextMeshProUGUI unitGrade;
        [SerializeField] TextMeshProUGUI unitLevel;
        [SerializeField] TextMeshProUGUI unitDesc;
        [SerializeField] TextMeshProUGUI unitDamage;
        [SerializeField] TextMeshProUGUI unitFireRate;
        [SerializeField] TextMeshProUGUI unitRange;
        [SerializeField] TextMeshProUGUI unitDPS;
        [SerializeField] TextMeshProUGUI mergeInfoText;
        [SerializeField] GameObject specialsContainer;
        [SerializeField] TextMeshProUGUI specialsText;
        [SerializeField] Image unitCardAccent;

        // ─── Combo ───────────────────────────────────────────────────────────────
        [Header("Combo")]
        [SerializeField] GameObject comboBadge;
        [SerializeField] TextMeshProUGUI comboText;

        // ─── Speed ───────────────────────────────────────────────────────────────
        [Header("Speed")]
        [SerializeField] GameObject speedBadge;
        [SerializeField] TextMeshProUGUI speedText;

        // ─── Log Panel ───────────────────────────────────────────────────────────
        [Header("Log")]
        [SerializeField] TextMeshProUGUI[] logEntries;

        // ─── Unit Collection ─────────────────────────────────────────────────────
        [Header("Collection")]
        [SerializeField] TextMeshProUGUI collectionProgressText;
        [SerializeField] Image collectionProgressFill;

        // ─── Game Over Modal ─────────────────────────────────────────────────────
        [Header("Game Over")]
        [SerializeField] TextMeshProUGUI gameOverTitle;
        [SerializeField] TextMeshProUGUI gameOverWave;
        [SerializeField] TextMeshProUGUI gameOverKills;
        [SerializeField] TextMeshProUGUI gameOverGold;
        [SerializeField] TextMeshProUGUI gameOverCombo;
        [SerializeField] TextMeshProUGUI gameOverTime;
        [SerializeField] TextMeshProUGUI gameOverDamage;
        [SerializeField] TextMeshProUGUI gameOverMerges;
        [SerializeField] TextMeshProUGUI gameOverSummons;
        [SerializeField] TextMeshProUGUI gameOverDiscovered;
        [SerializeField] Button restartModalBtn;
        [SerializeField] Button titleModalBtn;
        [SerializeField] Image gameOverAccent;

        // ─── Pause ───────────────────────────────────────────────────────────────
        [Header("Pause")]
        [SerializeField] GameObject pauseOverlay;

        void Awake()
        {
            SetupButtons();
        }

        void SetupButtons()
        {
            if (normalBtn) normalBtn.onClick.AddListener(() => GameManager.Instance?.StartGame("normal"));
            if (hardBtn) hardBtn.onClick.AddListener(() => GameManager.Instance?.StartGame("hard"));
            if (hellBtn) hellBtn.onClick.AddListener(() => GameManager.Instance?.StartGame("hell"));

            if (summonBtn) summonBtn.onClick.AddListener(() => GameManager.Instance?.OnSummon());
            if (upgradeProbBtn) upgradeProbBtn.onClick.AddListener(() => GameManager.Instance?.OnUpgradeSummonProb());
            if (autoSummonBtn) autoSummonBtn.onClick.AddListener(() => GameManager.Instance?.OnToggleAutoSummon());
            if (levelUpBtn) levelUpBtn.onClick.AddListener(() => GameManager.Instance?.OnLevelUp());
            if (sellBtn) sellBtn.onClick.AddListener(() => GameManager.Instance?.OnSell());
            if (pauseBtn) pauseBtn.onClick.AddListener(() => GameManager.Instance?.OnTogglePause());
            if (restartBtn) restartBtn.onClick.AddListener(() => GameManager.Instance?.RestartGame());
            if (skipWaveBtn) skipWaveBtn.onClick.AddListener(() => GameManager.Instance?.OnSkipWave());

            if (speed1xBtn) speed1xBtn.onClick.AddListener(() => GameManager.Instance?.OnSetSpeed(1f));
            if (speed2xBtn) speed2xBtn.onClick.AddListener(() => GameManager.Instance?.OnSetSpeed(2f));
            if (speed3xBtn) speed3xBtn.onClick.AddListener(() => GameManager.Instance?.OnSetSpeed(3f));

            if (restartModalBtn) restartModalBtn.onClick.AddListener(() => { GameManager.Instance?.RestartGame(); HideGameOverModal(); });
            if (titleModalBtn) titleModalBtn.onClick.AddListener(() => { GameManager.Instance?.GoToTitle(); HideGameOverModal(); });
        }

        // ─── Screen Transitions ──────────────────────────────────────────────────
        public void ShowTitleScreen()
        {
            if (titleScreen) titleScreen.SetActive(true);
            if (gameScreen) gameScreen.SetActive(false);
            if (gameOverModal) gameOverModal.SetActive(false);
        }

        public void ShowGameScreen()
        {
            if (titleScreen) titleScreen.SetActive(false);
            if (gameScreen) gameScreen.SetActive(true);
            if (gameOverModal) gameOverModal.SetActive(false);
        }

        void HideGameOverModal()
        {
            if (gameOverModal) gameOverModal.SetActive(false);
        }

        // ─── Update All Game UI ──────────────────────────────────────────────────
        public void UpdateGameUI(GameSnapshot snap)
        {
            if (snap == null) return;
            UpdateHeader(snap);
            UpdateActionBar(snap);
            UpdateSummonProbPanel(snap);
            UpdateSelectedUnitCard(snap);
            UpdateCombo(snap);
            UpdateSpeed(snap);
            UpdateLogPanel(snap);
            UpdatePauseOverlay(snap);
            UpdateGameOverModal(snap);
        }

        // ─── Header ──────────────────────────────────────────────────────────────
        void UpdateHeader(GameSnapshot snap)
        {
            if (waveText) waveText.text = $"Wave {snap.wave}/{snap.maxWave}";
            if (goldText) goldText.text = snap.gold.ToString();
            if (lifeText) lifeText.text = $"{snap.life}/{snap.maxLife}";
            if (killsText) killsText.text = snap.kills.ToString();
            if (timeText) timeText.text = FormatTime(snap.elapsedTime);
            if (phaseText) phaseText.text = snap.phaseText;

            if (waveProgressFill)
                waveProgressFill.fillAmount = (snap.wave - 1f) / snap.maxWave;

            if (bossWarningText)
            {
                bossWarningText.gameObject.SetActive(snap.bossWarning);
                if (snap.bossWarning) bossWarningText.text = "⚠️ 보스 접근 중!";
            }

            if (difficultyLabel && GameData.DIFFICULTIES.TryGetValue(snap.difficulty, out var diff))
            {
                difficultyLabel.text = diff.name;
                difficultyLabel.color = diff.color;
            }

            float lifeRatio = snap.maxLife > 0 ? (float)snap.life / snap.maxLife : 1f;
            if (lifeText)
                lifeText.color = lifeRatio <= 0.3f ? new Color(1f, 0.33f, 0.33f) : new Color(0.8f, 0.88f, 1f);
        }

        // ─── Action Bar ──────────────────────────────────────────────────────────
        void UpdateActionBar(GameSnapshot snap)
        {
            bool canSummon = snap.gold >= GameData.SUMMON_COST;
            if (summonBtn) summonBtn.interactable = canSummon;
            if (summonBtnText) summonBtnText.text = $"소환 {GameData.SUMMON_COST}G";

            int nextProb = snap.summonProbLevel + 1;
            bool probMaxed = nextProb >= GameData.SUMMON_PROB_TABLE.Length;
            if (upgradeProbBtn) upgradeProbBtn.interactable = !probMaxed && snap.gold >= (probMaxed ? 0 : GameData.SUMMON_PROB_TABLE[nextProb].cost);
            if (upgradeProbBtnText) upgradeProbBtnText.text = probMaxed ? "확률 MAX" : $"확률↑ {GameData.SUMMON_PROB_TABLE[nextProb].cost}G";

            if (autoSummonBtnText) autoSummonBtnText.text = snap.autoSummon ? "자동ON" : "자동OFF";
            if (pauseBtnText) pauseBtnText.text = snap.paused ? "재개" : "정지";

            var selTower = snap.selectedIndex.HasValue ? snap.slots[snap.selectedIndex.Value] : null;
            bool canLvUp = selTower != null && selTower.level < GameData.MAX_UNIT_LEVEL;
            int lvCost = canLvUp ? GameData.LEVEL_UP_COSTS[selTower.level] : 0;
            if (levelUpBtn)
            {
                levelUpBtn.gameObject.SetActive(canLvUp);
                levelUpBtn.interactable = canLvUp && snap.gold >= lvCost;
            }
            if (levelUpBtnText && canLvUp) levelUpBtnText.text = $"강화 {lvCost}G";
            if (sellBtn) sellBtn.interactable = snap.selectedIndex.HasValue;
            if (skipWaveBtn) skipWaveBtn.gameObject.SetActive(snap.phase == "prepare");

            UpdateSpeedButtons(snap.speedMultiplier);
        }

        void UpdateSpeedButtons(float current)
        {
            SetSpeedBtnActive(speed1xBtn, current == 1f);
            SetSpeedBtnActive(speed2xBtn, current == 2f);
            SetSpeedBtnActive(speed3xBtn, current == 3f);
        }

        static void SetSpeedBtnActive(Button btn, bool active)
        {
            if (btn == null) return;
            var colors = btn.colors;
            colors.normalColor = active ? new Color(0.11f, 0.31f, 0.85f) : new Color(0.04f, 0.09f, 0.16f);
            btn.colors = colors;
        }

        // ─── Summon Prob Panel ───────────────────────────────────────────────────
        void UpdateSummonProbPanel(GameSnapshot snap)
        {
            if (probLevelText) probLevelText.text = $"Lv{snap.summonProbLevel}";
            var row = GameData.SUMMON_PROB_TABLE[Mathf.Clamp(snap.summonProbLevel, 0, GameData.SUMMON_PROB_TABLE.Length - 1)];
            for (int i = 0; i < GameData.GRADE_ORDER.Length && i < (probGradeTexts?.Length ?? 0); i++)
            {
                var grade = GameData.GRADE_ORDER[i];
                var gradeInfo = GameData.GRADES[grade];
                if (probGradeTexts[i])
                {
                    probGradeTexts[i].text = $"{gradeInfo.name}\n{row.probs[i]}%";
                    probGradeTexts[i].color = gradeInfo.color;
                }
                if (probBarFills != null && i < probBarFills.Length && probBarFills[i])
                {
                    probBarFills[i].fillAmount = row.probs[i] / 100f;
                    probBarFills[i].color = gradeInfo.color;
                }
            }
        }

        // ─── Selected Unit Card ──────────────────────────────────────────────────
        void UpdateSelectedUnitCard(GameSnapshot snap)
        {
            var idx = snap.selectedIndex;
            var tower = idx.HasValue ? snap.slots[idx.Value] : null;

            bool hasTower = tower != null;
            if (unitCardPanel) unitCardPanel.SetActive(hasTower);
            if (unitCardEmpty) unitCardEmpty.SetActive(!hasTower);

            if (!hasTower) return;

            if (!GameData.UNIT_DEFS.TryGetValue(tower.id, out var def)) return;
            var gradeInfo = GameData.GRADES.GetValueOrDefault(def.grade);
            if (gradeInfo == null) return;

            var buff = (snap.buffs != null && idx.Value < snap.buffs.Length) ? snap.buffs[idx.Value] : new BuffData(1, 1);
            float lvMul = GameData.LevelMultiplier(tower.level);
            float damage = def.damage * lvMul * buff.damage;
            float fireRate = def.fireRate * buff.rate * (1 + (tower.level - 1) * 0.05f);
            float dps = damage * fireRate;

            if (unitName) { unitName.text = def.name; unitName.color = gradeInfo.color; }
            if (unitGrade) { unitGrade.text = gradeInfo.name; unitGrade.color = gradeInfo.color; }
            if (unitLevel) unitLevel.text = $"Lv{tower.level}";
            if (unitDesc) unitDesc.text = "";
            if (unitDamage) unitDamage.text = damage.ToString("F1");
            if (unitFireRate) unitFireRate.text = $"{fireRate:F2}/s";
            if (unitRange) unitRange.text = def.range.ToString();
            if (unitDPS) unitDPS.text = dps.ToString("F1");
            if (unitCardAccent) unitCardAccent.color = gradeInfo.color;

            // Merge info
            int sameCount = snap.slots.Count(s => s != null && s.id == tower.id);
            bool canMerge = sameCount >= 3 && def.grade != "mythic";
            if (mergeInfoText)
            {
                if (canMerge)
                {
                    mergeInfoText.text = $"✦ 합성 가능! ({sameCount}개 보유)";
                    mergeInfoText.color = new Color(1f, 0.8f, 0.27f);
                }
                else if (sameCount >= 2 && def.grade != "mythic")
                {
                    mergeInfoText.text = $"합성까지 {3 - sameCount}개 더 필요";
                    mergeInfoText.color = new Color(0.42f, 0.48f, 0.54f);
                }
                else
                {
                    mergeInfoText.text = "";
                }
            }

            // Specials
            if (specialsText)
            {
                var specials = new System.Text.StringBuilder();
                if (def.splashRadius > 0) specials.Append($"💥 광역(반경{def.splashRadius})  ");
                if (def.slowPct > 0) specials.Append($"❄️ 둔화({Mathf.Round(def.slowPct * 100)}%)  ");
                if (def.chainCount > 0) specials.Append($"⚡ 연쇄({def.chainCount}회)  ");
                if (def.critChance > 0) specials.Append($"🎯 크리({Mathf.Round(def.critChance * 100)}%)  ");
                if (def.aura != null) specials.Append($"🌟 오라(범위{def.aura.range})  ");
                if (def.multishot > 0) specials.Append($"🔀 다중({def.multishot + 1}발)  ");
                specialsText.text = specials.ToString();
            }
            if (specialsContainer) specialsContainer.SetActive(
                def.splashRadius > 0 || def.slowPct > 0 || def.chainCount > 0 ||
                def.critChance > 0 || def.aura != null || def.multishot > 0);
        }

        // ─── Combo ───────────────────────────────────────────────────────────────
        void UpdateCombo(GameSnapshot snap)
        {
            bool show = snap.comboCount >= 5;
            if (comboBadge) comboBadge.SetActive(show);
            if (show && comboText) comboText.text = $"🔥 {snap.comboCount} COMBO";
        }

        // ─── Speed ───────────────────────────────────────────────────────────────
        void UpdateSpeed(GameSnapshot snap)
        {
            bool show = snap.speedMultiplier > 1;
            if (speedBadge) speedBadge.SetActive(show);
            if (show && speedText) speedText.text = $"⚡ {snap.speedMultiplier}x";
        }

        // ─── Log ─────────────────────────────────────────────────────────────────
        void UpdateLogPanel(GameSnapshot snap)
        {
            if (logEntries == null) return;
            for (int i = 0; i < logEntries.Length; i++)
            {
                if (logEntries[i] == null) continue;
                if (i < snap.logs.Count)
                {
                    logEntries[i].text = snap.logs[i];
                    logEntries[i].color = i == 0 ? new Color(0.66f, 0.78f, 0.91f) : new Color(0.35f, 0.47f, 0.6f);
                    logEntries[i].gameObject.SetActive(true);
                }
                else
                {
                    logEntries[i].gameObject.SetActive(false);
                }
            }
        }

        // ─── Pause ───────────────────────────────────────────────────────────────
        void UpdatePauseOverlay(GameSnapshot snap)
        {
            if (pauseOverlay) pauseOverlay.SetActive(snap.paused && !snap.gameOver);
        }

        // ─── Game Over ───────────────────────────────────────────────────────────
        void UpdateGameOverModal(GameSnapshot snap)
        {
            if (!snap.gameOver) { if (gameOverModal) gameOverModal.SetActive(false); return; }
            if (gameOverModal) gameOverModal.SetActive(true);

            bool isWin = snap.victoryText == "승리!";
            if (gameOverTitle) { gameOverTitle.text = isWin ? "🏆 승리!" : "💀 패배"; gameOverTitle.color = isWin ? new Color(0.96f, 0.77f, 0.19f) : new Color(0.94f, 0.31f, 0.31f); }
            if (gameOverAccent) gameOverAccent.color = isWin ? new Color(0.2f, 0.8f, 0.4f) : new Color(0.8f, 0.2f, 0.27f);
            if (gameOverWave) gameOverWave.text = $"{snap.wave}/{snap.maxWave}";
            if (gameOverKills) gameOverKills.text = $"{snap.kills}마리";
            if (gameOverGold) gameOverGold.text = $"{snap.gold}G";
            if (gameOverCombo) gameOverCombo.text = $"{snap.bestCombo}";
            if (gameOverTime) gameOverTime.text = FormatTime(snap.elapsedTime);
            if (gameOverDamage) gameOverDamage.text = $"{(snap.totalDamage / 1000f):F1}K";
            if (gameOverMerges) gameOverMerges.text = $"{snap.totalMerges}회";
            if (gameOverSummons) gameOverSummons.text = $"{snap.totalSummons}회";
            if (gameOverDiscovered) gameOverDiscovered.text = $"{snap.discovered?.Length ?? 0}종";
        }

        // ─── Utility ─────────────────────────────────────────────────────────────
        static string FormatTime(float seconds)
        {
            int m = Mathf.FloorToInt(seconds / 60);
            int s = Mathf.FloorToInt(seconds % 60);
            return $"{m}:{s:D2}";
        }
    }
}
