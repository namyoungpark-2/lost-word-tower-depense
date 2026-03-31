# ⚔️ 운빨 디펜스 (Lost Word Tower Defense)

JavaScript(웹) 버전에서 Unity C#으로 변환된 랜덤 소환 기반 타워 디펜스 게임입니다.

- **Unity 버전**: 6000.3.11f1 (Unity 6.3)
- **장르**: 타워 디펜스 (랜덤 소환 / 3합성 시스템)
- **웨이브**: 80웨이브 (10웨이브마다 보스)
- **난이도**: 보통 / 어려움 / 지옥

---

## 실행 방법

### 1단계 — Unity Hub에서 이 폴더를 직접 열기

이 폴더 자체가 Unity 프로젝트입니다. 새 프로젝트를 만들 필요 없습니다.

1. Unity Hub 실행
2. `Open` (또는 `Add project from disk`) 클릭
3. `lost-word-tower-depense` 폴더 선택
4. Unity `6000.3.x` 버전으로 열기

### 2단계 — 빈 씬 만들기

```
File > New Scene > Empty > Create
File > Save As > Assets/Scenes/Game.unity
```

### 3단계 — 씬 자동 생성

Unity 상단 메뉴:
```
RandomTD > Setup Scene
RandomTD > Create Prefabs
```

`Assets/Prefabs/` 폴더에 프리팹 4개가 자동 생성됩니다.

### 4단계 — 프리팹 연결

Hierarchy에서 `Battlefield` 클릭 → Inspector에서 드래그앤드롭:

| Inspector 필드 | 연결 대상 |
|----------------|-----------|
| Enemy Prefab | `Assets/Prefabs/EnemyPrefab` |
| Projectile Prefab | `Assets/Prefabs/ProjectilePrefab` |
| Tower Slot Prefab | `Assets/Prefabs/TowerSlotPrefab` |
| Floating Text Prefab | `Assets/Prefabs/FloatingTextPrefab` |

### 5단계 — InputHandler 추가

Hierarchy에서 `+` > `Create Empty` → 이름 `InputHandler` → `Add Component > InputHandler`

### 6단계 — 실행

▶ **Play** 클릭 → 타이틀 화면이 나오면 성공

> UIManager는 시작 시 UI 요소를 자동으로 찾아 연결합니다. 수동 연결 불필요.

---

## 조작법

| 키 | 기능 |
|----|------|
| `Space` | 유닛 소환 (30G) |
| `A` | 자동 소환 ON/OFF |
| `P` | 일시정지 / 재개 |
| `S` | 선택 유닛 판매 |
| `U` | 선택 유닛 강화 |
| `Q` | 소환 확률 업그레이드 |
| `Tab` | 웨이브 스킵 |
| `1` / `2` / `3` | 게임 속도 1x / 2x / 3x |
| `R` | 재시작 |
| 슬롯 클릭 | 유닛 선택 |
| 슬롯 더블클릭 | 3합성 시도 |

---

## 프로젝트 구조

```
Assets/Scripts/
├── Core/           GameEngine.cs, GameState.cs, PathSystem.cs
├── Data/           GameData.cs (모든 유닛/적/보스 데이터)
├── Editor/         SceneSetup.cs (씬 자동 생성 메뉴)
├── Entities/       EnemyView, ProjectileView, TowerSlotView, FloatingTextView
├── Managers/       GameManager.cs
├── Rendering/      BattlefieldRenderer.cs, EffectsManager.cs
└── UI/             UIManager.cs, InputHandler.cs
```

---

## 유닛 등급

| 등급 | 유닛 수 | 특수 능력 |
|------|---------|-----------|
| 일반 | 5종 | 둔화, 광역 |
| 희귀 | 5종 | 둔화, 연쇄, 크리티컬 |
| 영웅 | 5종 | 오라, 스턴, 연쇄 2회 |
| 전설 | 4종 | 광역+연쇄, 오라, 스턴 |
| 신화 | 4종 | 오라+둔화, 다중발사, 연쇄 2회 |

3합성: 같은 유닛 3개 → 해당 슬롯 더블클릭 → 다음 등급 랜덤 유닛

---

## 빌드

```
File > Build Settings > Add Open Scenes > Build
```
