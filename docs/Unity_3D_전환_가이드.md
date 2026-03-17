# Unity 2D → 3D 전환 가이드

운빨 디펜스 Unity 프로젝트를 2D에서 3D로 바꿀 때의 난이도와 수정 포인트를 정리한 문서입니다.

---

## 1. 전체 난이도 요약

| 구분 | 난이도 | 설명 |
|------|--------|------|
| **코드/구조만** | **중하 ~ 중간** | 로직은 거의 그대로, 렌더링·입력만 3D로 전환 |
| **에셋(3D 모델) 포함** | **중 ~ 상** | 품질 요구에 따라 모델링·리깅 등 별도 작업 |

게임 로직이 `GameEngine` 쪽에 잘 분리되어 있어서, **렌더링/입력 레이어만 손보면** 되므로 3D 전환 자체는 부담이 크지 않습니다.

---

## 2. 변경 없음 / 최소 변경

### 2.1 게임 로직 (변경 거의 없음)

| 파일 | 이유 |
|------|------|
| `GameEngine.cs` | 좌표를 (x, y)로 쓰든 (x, 0, z)로 쓰든 내부 연산은 동일. "게임 좌표 → 월드 좌표" 변환만 3D로 바꾸면 됨. |
| `GameState.cs` | 상태 데이터 구조 동일. |
| `GameData.cs` | 상수·정의 동일. waypoint만 3D로 해석(y=0 등)하면 됨. |

### 2.2 경로 시스템 (쉬움)

| 파일 | 작업 |
|------|------|
| `PathSystem.cs` | 경로 길이·보간 공식 그대로 두고, waypoint를 3D로 해석 (예: y=0 또는 지형 높이). |

### 2.3 UI (변경 없음)

| 파일 | 이유 |
|------|------|
| `UIManager.cs` / Canvas | UI는 2D/3D 구분 없이 동일하게 사용 가능. |

---

## 3. 수정이 필요한 부분

### 3.1 좌표 변환 (쉬움)

**위치:** `BattlefieldRenderer.cs` — `GameToWorld(float gx, float gy)`

- **2D:** `(gx, gy) → (x, y, 0)` (XY 평면)
- **3D:** `(gx, gy) → (x, 0, z)` (XZ 평면, Unity 관례)

게임 좌표계는 그대로 두고, 월드로 나갈 때만 XZ 평면에 매핑하면 됩니다.

### 3.2 카메라 (쉬움)

- **현재:** Orthographic 2D
- **3D:** Top-down(위에서 내려다보는) 시점으로 변경
  - Orthographic 3D 또는 Perspective 카메라 사용
  - 위치: 위쪽(Y+)에서 XZ 평면을 내려다보도록 설정

### 3.3 슬롯 클릭 처리 (쉬움 ~ 중간)

- **2D:** `OnMouseDown` + `Collider2D`
- **3D:** `Camera.ScreenPointToRay` + 3D Raycast  
  또는 EventSystem + 3D Collider

`TowerSlotView`에서 클릭을 3D 레이캐스트로 처리하도록 변경합니다.

### 3.4 엔티티 뷰 (중간)

| 컴포넌트 | 변경 내용 |
|----------|-----------|
| `EnemyView` | `SpriteRenderer` → `MeshRenderer`, 2D 스프라이트 → 3D 메시(또는 프리팹) |
| `ProjectileView` | 동일하게 3D 메시/프리팹으로 교체 |
| `TowerSlotView` | 슬롯 플랫폼·아이콘을 3D 메시로, 클릭은 3D 콜라이더·레이캐스트 |

스크립트 구조(초기화·업데이트)는 유지하고, 참조만 3D용으로 바꾸면 됩니다.

### 3.5 전장/지형 (쉬움)

- 현재 2D 전장은 배경만 있는 형태일 수 있음.
- 3D에서는 바닥용 **Plane** 또는 **Quad** 메시를 하나 두고, 경로·슬롯을 그 위에 배치하면 됨.

### 3.6 이펙트 (쉬움)

- `LineRenderer`, 파티클 시스템은 이미 3D에서 동작.
- `EffectsManager`의 체인 번개·폭발 등은 좌표만 3D(XZ)로 맞추면 됨.

---

## 4. 난이도를 올리는 요소 (선택)

- **고퀄리티 3D 모델:** 유닛·적·타워·투사체를 직접 제작하거나 에셋 구매·리깅이 필요하면 작업량과 난이도가 올라감.  
  **임시:** Cube/Capsule 등 기본 도형으로 대체하면 로직 쪽 난이도는 유지.
- **카메라 연출:** 줌, 기울기, 시점 전환 등을 넣으면 추가 구현이 필요해짐.

---

## 5. 작업 순서 제안

1. **좌표 변환** — `GameToWorld`를 XZ 평면 3D로 변경.
2. **카메라** — Top-down 3D 시점 설정.
3. **경로** — waypoint를 3D로 해석 (PathSystem/GameData).
4. **바닥** — Plane/Quad로 전장 바닥 배치.
5. **슬롯 클릭** — 3D 레이캐스트로 전환.
6. **엔티티 뷰** — Enemy/Projectile/Slot을 3D 메시·프리팹으로 교체.
7. **이펙트** — 위치만 3D에 맞춤.

---

## 6. 참고: 프로젝트 구조

3D 전환 시에도 아래 구조는 유지하는 것이 좋습니다.

```
Assets/Scripts/
├── Data/GameData.cs       ← 상수만 3D waypoint 해석
├── Core/
│   ├── GameState.cs      ← 변경 없음
│   ├── GameEngine.cs     ← 변경 없음
│   └── PathSystem.cs     ← 반환값 3D 해석만
├── Managers/GameManager.cs
├── Rendering/
│   ├── BattlefieldRenderer.cs  ← GameToWorld, 클릭 처리
│   └── EffectsManager.cs
├── Entities/             ← Sprite → Mesh 참조 변경
└── UI/                   ← 변경 없음
```

---

*이 문서는 Unity 2D 버전(UnityTD) 기준으로 작성되었습니다.*
