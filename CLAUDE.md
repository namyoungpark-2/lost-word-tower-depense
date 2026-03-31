# CLAUDE.md — 운빨 디펜스 Unity 프로젝트

이 파일은 Claude Code가 이 프로젝트 작업 시 참고하는 컨텍스트 문서입니다.

---

## 프로젝트 한 줄 요약

JavaScript 웹 게임에서 Unity 2D C#으로 변환된 랜덤 소환 타워 디펜스.
18슬롯 그리드에 유닛을 배치하고 80웨이브의 적을 방어합니다.

---

## 핵심 아키텍처 (반드시 읽을 것)

### 데이터 흐름

```
Input → GameEngine.UpdateGame(GameState, dt)
           ↓
        GameEngine.SnapshotGame(GameState) → GameSnapshot (읽기 전용)
           ↓
        BattlefieldRenderer.Render(snap)
        EffectsManager.UpdateEffects(snap)
        UIManager.UpdateGameUI(snap)
```

- `GameState` = 변경 가능한 단일 진실 소스
- `GameSnapshot` = 렌더링 전용 읽기 전용 복사본 (매 프레임 생성)
- `GameEngine` = 순수 정적 클래스, Unity 의존성 없음 (Mathf, Color, Vector2 제외)

### 파일별 역할 (lazy loading용 요약)

가장 중요한 파일 3개만 읽으면 전체 게임 로직 파악 가능:

1. `Assets/Scripts/Data/GameData.cs` — 모든 게임 상수/유닛/적 정의
2. `Assets/Scripts/Core/GameEngine.cs` — 게임 로직 전체 (716줄)
3. `Assets/Scripts/Core/GameState.cs` — 상태 데이터 구조

나머지 파일은 렌더링/UI 역할:

4. `Assets/Scripts/Managers/GameManager.cs` — Unity 게임 루프, 화면 전환
5. `Assets/Scripts/Rendering/BattlefieldRenderer.cs` — 적/투사체/슬롯 뷰 관리
6. `Assets/Scripts/Rendering/EffectsManager.cs` — 체인번개, 폭발 이펙트
7. `Assets/Scripts/UI/UIManager.cs` — Canvas UI 전체 (418줄)
8. `Assets/Scripts/UI/InputHandler.cs` — 키보드 단축키만 처리
9. `Assets/Scripts/Entities/*.cs` — 개별 엔티티 MonoBehaviour 뷰

에디터 전용 (빌드에 포함 안 됨):
10. `Assets/Scripts/Editor/SceneSetup.cs` — 씬 자동 생성 메뉴

---

## 좌표 시스템

게임 내부 좌표(780×580)와 Unity 월드 좌표 간 변환:

```csharp
// BattlefieldRenderer.cs
const float SCALE = 0.02f;
Vector3 GameToWorld(float gx, float gy) => new(
    (gx - 390) * 0.02f,
    (290 - gy) * 0.02f,
    0f
);
```

- 게임 좌표 원점: 좌상단
- Unity 좌표 원점: 화면 중앙
- 1 게임 단위 = 0.02 Unity 단위

---

## 네임스페이스 구조

```
RandomTD.Core      → GameEngine, GameState, PathSystem
RandomTD.Data      → GameData + 데이터 구조체
RandomTD.Entities  → EnemyView, ProjectileView, TowerSlotView, FloatingTextView
RandomTD.Managers  → GameManager
RandomTD.Rendering → BattlefieldRenderer, EffectsManager
RandomTD.UI        → UIManager, InputHandler
RandomTD.Editor    → SceneSetup (#if UNITY_EDITOR)
```

---

## 게임 데이터 핵심

### 유닛 (23종)

등급: normal(5) → rare(5) → heroic(5) → legendary(4) → mythic(4)

유닛 정의는 모두 `GameData.UNIT_DEFS` Dictionary에 있음.
특수 능력: splash, slow, chain, crit, aura, multishot, stun

### 3합성 시스템

`GameEngine.TryAutoMerge()` — 슬롯 더블탭 시 호출.
같은 유닛 3개 있으면 2개 제거, 현재 슬롯을 다음 등급 랜덤 유닛으로 교체.
mythic 등급은 합성 불가.

### 적 경로

`PathSystem.cs` — 7개 웨이포인트, Z자형 경로.
`traveled` 값(거리)으로 위치 계산. `PathSystem.TotalLength` 초과 시 생명력 감소.

### 웨이브

- 준비 단계(prepare): 카운트다운 6초
- 전투 단계(battle): 적 스폰 큐 처리
- 10웨이브마다 보스 추가 스폰
- 웨이브 클리어 보너스 골드: `25 + wave * 4`

---

## 알려진 한계 및 개선 필요 사항

### 성능

- **GameObject 생성/삭제**: EnemyView, ProjectileView를 매 생성/소멸마다 Instantiate/Destroy.
  → 개선: Object Pooling 도입 권장 (다수 적이 동시 출현 시 GC 스파이크 가능)

- **매 프레임 GameSnapshot 생성**: `GameEngine.SnapshotGame()`이 매 Update()마다 호출되어 힙 할당 발생.
  → 개선: dirty flag 기반 조건부 스냅샷 생성

- **RecalcAuras() 중복 호출**: `UpdateTowers()`와 소환/판매/합성 시 매번 O(n²) 계산.
  → 개선: 타워 변경 시에만 재계산 (dirty flag)

### 입력

- `TowerSlotView.OnMouseDown()` — 레거시 Input 시스템 사용.
  → 신규 Input System으로 마이그레이션 가능하나 현재는 정상 동작함.

### UI

- UIManager의 SerializeField 항목 수가 많아 수동 연결 작업이 번거로움.
  → 자동 검색 방식(`GameObject.Find` 또는 `GetComponentInChildren`) 도입 고려.

---

## 코드 수정 시 주의사항

### GameState 수정

`GameState`를 직접 수정하지 말고 `GameEngine`의 메서드를 통해서만 변경할 것.
이유: 스냅샷 일관성 보장, 사이드 이펙트(RecalcAuras, AddLog 등) 처리.

### GameData 수정

`GameData`는 static readonly — 런타임에 변경 불가.
유닛 스탯 변경 시 `GameData.cs`의 UNIT_DEFS Dictionary 직접 수정.

### SceneSetup 수정

`#if UNITY_EDITOR` 안에 있어야 함. 런타임 빌드에 포함되지 않음.
SerializedObject로 참조 연결 시 반드시 `ApplyModifiedProperties()` 호출.

### 새 유닛 추가 방법

1. `GameData.UNIT_DEFS`에 `UnitDef` 추가
2. `GameData.GRADE_ORDER`에 해당 등급이 이미 있는지 확인
3. `UNITS_BY_GRADE`는 자동으로 빌드됨 (BuildUnitsByGrade())
4. 소환 확률 테이블(`SUMMON_PROB_TABLE`)에서 해당 등급 확률 조정 불필요 (등급 단위로 관리)

---

## Unity 씬 구조

Setup Scene 실행 후 생성되는 Hierarchy:

```
Main Camera
GameManager          ← BattlefieldRenderer, UIManager, EffectsManager 참조 자동 연결
Battlefield          ← BattlefieldRenderer MonoBehaviour
  ├── PathLine       ← LineRenderer (적 이동 경로 표시)
  ├── Enemies        ← EnemyView 동적 생성 컨테이너
  ├── Projectiles    ← ProjectileView 동적 생성 컨테이너
  ├── Slots          ← TowerSlotView 18개 생성 컨테이너
  └── Effects        ← ImpactEffect 컨테이너
EffectsManager       ← 체인번개 LineRenderer 풀, 폭발 파티클
Canvas (ScreenSpaceOverlay, 1080×1920)
  ├── UIManager
  ├── TitleScreen
  ├── GameScreen
  │   ├── Header
  │   ├── ActionBar
  │   ├── SelectedUnitCard
  │   └── LogPanel
  ├── GameOverModal
  └── PauseOverlay
EventSystem
InputHandler
```

---

## 테스트 체크리스트

코드 변경 후 Play Mode에서 확인:

- [ ] 타이틀 화면 → 보통 버튼 → 게임 시작
- [ ] Console에 NullReferenceException 없음
- [ ] 기본 유닛 5개 슬롯에 배치됨
- [ ] Space 키 → 소환, 골드 30 감소
- [ ] 카운트다운 후 웨이브 시작, 적 경로 이동
- [ ] 유닛이 적에게 투사체 발사
- [ ] 적 처치 시 골드 증가, 플로팅 텍스트 표시
- [ ] 슬롯 클릭 → 선택, 범위 링 표시
- [ ] 같은 유닛 3개 → 더블클릭 → 합성
- [ ] 생명력 0 → 패배 모달
- [ ] 웨이브 80 클리어 → 승리 모달

---

## 의존성

| 패키지 | 버전 | 용도 |
|--------|------|------|
| TextMeshPro | Unity 기본 포함 | UI 텍스트, 월드 텍스트 |
| 2D Sprite | Unity 기본 포함 | SpriteRenderer |
| UnityEngine.UI | Unity 기본 포함 | Canvas, Button, Image |

외부 에셋/패키지 의존성 없음.

---

## 변환 이력

원본: JavaScript 웹 게임 (canvas 렌더링, React 유사 UI)

변환 매핑:
- JS `data.js` → `GameData.cs` (static readonly Dictionary)
- JS 이벤트 루프 → Unity `Update()` + `Time.deltaTime`
- JS canvas API → Unity `SpriteRenderer` + `LineRenderer`
- JS React 컴포넌트 → Unity `Canvas` + `TextMeshProUGUI`
- JS `requestAnimationFrame` → Unity `MonoBehaviour.Update()`
- JS 객체 리터럴 스냅샷 → C# `GameSnapshot` 클래스

좌표 변환: JS (0,0) 좌상단 → Unity (0,0) 화면 중앙, Y축 반전
