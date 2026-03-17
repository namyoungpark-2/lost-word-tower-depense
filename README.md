# 운빨 디펜스 - Unity 프로젝트

React Native에서 Unity C#으로 변환된 랜덤 타워 디펜스 게임입니다.

## 프로젝트 구조

```
UnityTD/Assets/Scripts/
├── Data/
│   └── GameData.cs           # 모든 게임 상수, 유닛/적/보스 정의
├── Core/
│   ├── GameState.cs          # 게임 상태 데이터 클래스
│   ├── GameEngine.cs         # 핵심 게임 로직 (순수 C#)
│   └── PathSystem.cs         # Z자 경로 보간
├── Managers/
│   └── GameManager.cs        # Unity 게임 루프, 화면 관리
├── Rendering/
│   ├── BattlefieldRenderer.cs # 전장 렌더링 (적/투사체/슬롯 관리)
│   └── EffectsManager.cs     # 체인 번개, 임팩트 이펙트
├── Entities/
│   ├── EnemyView.cs          # 적 비주얼
│   ├── ProjectileView.cs     # 투사체 비주얼
│   ├── TowerSlotView.cs      # 타워 슬롯 비주얼 + 클릭
│   └── FloatingTextView.cs   # 플로팅 텍스트
├── UI/
│   ├── UIManager.cs          # 모든 UI 패널 (헤더, 액션바, 유닛카드 등)
│   └── InputHandler.cs       # 키보드 단축키
└── Editor/
    └── SceneSetup.cs         # 에디터 메뉴로 씬 자동 셋업
```

## Unity 프로젝트 셋업 가이드

### 1. 새 Unity 프로젝트 생성
- Unity Hub에서 **2D (Built-in Render Pipeline)** 템플릿으로 새 프로젝트 생성
- Unity 2021.3 LTS 이상 권장

### 2. 패키지 설치
Package Manager (Window > Package Manager)에서 설치:
- **TextMeshPro** (보통 기본 포함)
- **2D Sprite** (기본 포함)

### 3. 스크립트 복사
`UnityTD/Assets/Scripts/` 폴더 전체를 Unity 프로젝트의 `Assets/Scripts/` 경로에 복사합니다.

### 4. 자동 씬 셋업
Unity 에디터 메뉴에서:
1. **RandomTD > Setup Scene** — 기본 씬 구조 생성
2. **RandomTD > Create Prefabs** — 기본 프리팹 생성

### 5. 수동 연결 (Inspector)
자동 셋업 후 Inspector에서 다음을 연결해주세요:

**GameManager 오브젝트:**
- `Battlefield Renderer` → Battlefield 오브젝트
- `UI Manager` → UIManager 오브젝트
- `Effects Manager` → EffectsManager 오브젝트

**BattlefieldRenderer 오브젝트:**
- `Enemy Prefab` → Assets/Prefabs/EnemyPrefab
- `Projectile Prefab` → Assets/Prefabs/ProjectilePrefab
- `Tower Slot Prefab` → Assets/Prefabs/TowerSlotPrefab
- `Floating Text Prefab` → Assets/Prefabs/FloatingTextPrefab
- `Path Line Renderer` → PathLine 오브젝트의 LineRenderer
- 각 Container → Enemies, Projectiles, Slots, Effects Transform

**UIManager 오브젝트:**
- Title/Game/GameOver 화면 오브젝트 연결
- 각 버튼과 텍스트를 Inspector에서 연결

### 6. InputHandler 추가
씬에 빈 게임오브젝트를 만들고 `InputHandler` 컴포넌트를 추가합니다.

## 키보드 단축키

| 키 | 기능 |
|---|---|
| Space | 유닛 소환 |
| P | 일시정지/재개 |
| A | 자동 소환 토글 |
| S | 선택 유닛 판매 |
| U | 선택 유닛 강화 |
| Q | 소환 확률 업그레이드 |
| Tab | 웨이브 스킵 |
| 1/2/3 | 속도 1x/2x/3x |
| R | 재시작 |

## 아키텍처 설명

### 원본 JS → Unity C# 매핑

| 원본 (React Native) | Unity C# | 역할 |
|---|---|---|
| `data.js` | `GameData.cs` | 모든 상수/정의 |
| `engine.js` | `GameEngine.cs` + `GameState.cs` + `PathSystem.cs` | 순수 게임 로직 |
| `App.js` (게임 루프) | `GameManager.cs` | MonoBehaviour 게임 루프 |
| `Battlefield.js` (SVG) | `BattlefieldRenderer.cs` + Entity Views | 2D 렌더링 |
| `InfoPanels.js` (React) | `UIManager.cs` | Unity Canvas UI |

### 핵심 설계 원칙
- **GameEngine** 은 순수 C# 정적 클래스로, Unity 의존성 없이 동작 (테스트 용이)
- **GameState** 는 변경 가능한 상태 객체, **GameSnapshot** 은 읽기 전용 복사본
- 렌더링은 스냅샷 기반 — 매 프레임 스냅샷 생성 후 View에 전달
- Entity는 풀링 패턴 — Dictionary로 활성 뷰 관리, 없는 엔티티는 Destroy

## 게임 데이터 요약

- **유닛**: 23종 (일반 5, 희귀 5, 영웅 5, 전설 4, 신화 4)
- **몬스터**: 8종 + 보스 8종
- **웨이브**: 최대 80, 10웨이브마다 보스
- **특수효과**: 광역, 둔화, 연쇄번개, 치명타, 오라, 다중사격
- **3합성 시스템**: 같은 유닛 3개 → 상위 등급 랜덤 유닛

## 추가 개선 사항 (선택)

프로젝트를 더 발전시키려면:
1. **스프라이트 에셋**: 기본 원/사각 대신 캐릭터 스프라이트 추가
2. **파티클 시스템**: 폭발, 소환, 공격 이펙트
3. **사운드**: BGM, 공격/소환/합성 효과음
4. **애니메이션**: DOTween으로 UI 전환, 유닛 공격 모션
5. **오브젝트 풀링**: 대량 투사체 성능 최적화
6. **Addressables**: 에셋 로딩 최적화
7. **온라인 모드**: Mirror/Netcode로 멀티플레이 구현
