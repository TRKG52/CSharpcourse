<!--
  게임 분석 템플릿
  - ( ) 안의 안내 문장과 빈칸을 채우고, 다 쓰면 안내 문장은 지웁니다.
  - 그림은 images 폴더의 같은 이름 PNG를 바꿔 넣으면 그대로 보입니다.
  - 이런 주석은 미리보기에 보이지 않습니다. 다 쓴 뒤 지워도 됩니다.
  - 채운 예시: ../example-tetris/tetris-analysis.md
-->

# 게임 분석: (게임 제목)

| 항목 | 내용 |
| --- | --- |
| 게임 제목 | ConsolePlatformerBoshy |
| 출시 연도 · 개발 | 2026 |
| 장르 | 플랫포머 |
| 분석한 판 (버전 · 플랫폼) | |
| 분석한 사람 | 성은호 |
| 분석 날짜 | 2026-12-07 |

> **한 줄 요약:** 콘솔 엔진에 애니메이션 구현 - Sprite 애니메이션 
---

## 1. 실제 게임 분석

### 1-1. 게임 화면

![게임 화면](images/game-screen.png)

*그림 1. (어떤 장면인지 한 줄 설명) · 출처: (직접 캡처 / 가져온 곳)*

<!-- 분석할 요소가 한 화면에 다 보이는 장면을 고릅니다. 장면이 더 필요하면 game-screen-2.png처럼 파일을 추가하고 위 줄을 복사합니다. -->



## 2. 클래스 설계

### 2-1. 클래스 다이어그램


![애니메이션 다이어그램](animation_state_diagram.png)


![클래스 다이어그램](class-diagram.png)

*그림 2. (게임 제목) 클래스 다이어그램 · 그린 도구: (draw.io / PowerPoint / 손그림 사진 등)*

<!--
  UML 표기법
  - 상자: 위 칸 = 클래스 이름, 가운데 칸 = 필드, 아래 칸 = 메서드
  - + public, - private, # protected
  - 추상 클래스: 이름을 기울여 쓰거나 «abstract», 인터페이스: «interface»
  - 실선 + 빈 삼각형 = 상속, 점선 + 빈 삼각형 = 인터페이스 구현
  - 검은 마름모 = 포함 (전체가 부분을 만들고 가진다)
  - 실선 화살표 = 연관 (필드로 가리킨다), 점선 화살표 = 사용 · 생성
-->


### 2-2. 클래스 설명

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| :--- | :--- | :--- | :--- | :--- |
| **Time** | 정적 클래스 (`static`) | `DeltaTime`, `_sw`, `_lastTime` | `Update()` | 프레임 속도와 무관하게 물리·이동·애니메이션 시간을 일관되게 계산하기 위해 전역 시간 관리 전담으로 분리 |
| **Input** | 정적 클래스 (`static`) | `_prev`, `_curr` | `Update()`, `GetKeyDown()`, `GetKey()`, `GetKeyUp()` | 키의 눌림·유지·뗌 3단계 상태를 한 프레임 단위로 스냅샷 비교해 입력 처리 책임을 게임 로직과 분리 |
| **Renderer** | 클래스 | `Width`, `Height`, `_buffer` | `Clear()`, `DrawText()`, `DrawSprite()`, `Present()` | 콘솔 직접 출력 시 발생하는 화면 깜빡임을 막기 위해 2차원 문자 버퍼 기반의 더블 버퍼링 렌더링 전담 |
| **GameObject** | 클래스 | `Tag`, `X`, `Y`, `IsActive`, `_components` | `AddComponent<T>()`, `GetComponent<T>()`, `Update()`, `Render()` | 플레이어·보스·발판·탄막 등 모든 게임 개체를 단일 컨테이너로 표준화하고 컴포넌트 조합으로 기능을 확장하기 위함 |
| **Component** | 추상 클래스 (`abstract`) | `Owner` | `Update()`, `Render()` | 모든 컴포넌트가 소속된 `GameObject` 참조를 공통으로 보유하고, 프레임 루프의 생명주기(`Update`/`Render`)를 일관되게 호출받기 위함 |
| **SpriteAnimator** | 클래스 (`Component` 상속) | `_animations`, `_currentAnim`, `_frameIndex`, `_timer`, `FrameDuration`, `Width`, `Height` | `AddAnimation()`, `Play()`, `Update()`, `Render()` | 아스키 아트 문자열 배열의 프레임 전환과 렌더러 출력을 담당하며, 현재 프레임 크기를 외부에 제공 |
| **BoxCollider** | 클래스 (`Component` 상속) | `Width`, `Height`, `IsTrigger` | `Update()`, `Intersects()` | `SpriteAnimator`의 가로·세로 크기에 맞춰 충돌 영역을 자동 동기화하고 AABB 충돌 판정을 독립적으로 수행 |
| **GameData** | 정적 클래스 (`static`) | `Stage`, `Coins`, `MoveSpeed`, `JumpForce`, `Damage`, `FireRate`, `IsClear` | *(없음 - 순수 데이터 보관)* | 씬이 파괴되고 전환되어도 스테이지, 재화, 상점 업그레이드 수치가 유지되도록 영속 데이터를 분리 |
| **Scene** | 추상 클래스 (`abstract`) | *(없음)* | `Enter()`, `Update()`, `Render()` | 타이틀·게임·결과·상점 화면이 동일한 규격으로 진입(`Enter`), 갱신(`Update`), 그리기(`Render`) 되도록 뼈대 정의 |
| **SceneManager** | 정적 클래스 (`static`) | `CurrentScene` | `LoadScene()` | 현재 활성화된 씬을 추적하고 씬 전환 시 `Enter()` 초기화를 보장하는 중앙 상태 관리자 역할 |
| **TitleScene** | 클래스 (`Scene` 상속) | *(없음)* | `Enter()`, `Update()`, `Render()` | 게임 시작 안내 UI 출력 및 새 게임 시작 시 `GameData` 초기화 전담 |
| **GameScene** | 클래스 (`Scene` 상속) | `_player`, `_boss`, `_objects`, `_bullets`, `_velX`, `_velY`, `_isGrounded` | `Enter()`, `Update()`, `Render()`, 패턴·생성 헬퍼 메서드 | 실제 플랫포머 물리, 단방향 발판, 헬로키티 보스 AI 및 4가지 탄막/레이저 패턴, 충돌 판정 등 핵심 인게임 로직 수행 |
| **ResultScene** | 클래스 (`Scene` 상속) | *(없음)* | `Enter()`, `Update()`, `Render()` | 클리어/게임오버 결과 표시 및 승리 시 다음 스테이지 증가 처리 전담 |
| **ShopScene** | 클래스 (`Scene` 상속) | `_msg` | `Enter()`, `Update()`, `Render()` | 보유 코인을 소모해 공격력·연사력·이동속도를 강화하고 다시 `GameScene`으로 순환시키는 업그레이드 로직 전담 |

---

### 2-3. 관계 설명

| 관계 | 종류 | 설명 |
| :--- | :--- | :--- |
| `SpriteAnimator` → `Component` | 상속 | `Component`를 상속받아 `Owner` 참조와 `Update`/`Render` 생명주기 메서드를 재정의(Override)함 |
| `BoxCollider` → `Component` | 상속 | `Component`를 상속받아 매 프레임 `Update()`에서 스프라이트 크기를 동기화함 |
| `TitleScene`, `GameScene`, `ResultScene`, `ShopScene` → `Scene` | 상속 | 추상 클래스 `Scene`의 `Enter()`, `Update()`, `Render()`를 각 화면 목적에 맞게 구현함 |
| `GameObject` → `Component` | 포함 (합성) | `GameObject` 내부 리스트(`_components`)에 여러 `Component` 인스턴스를 소유하며 생명주기를 함께 관리함 |
| `SceneManager` → `Scene` | 포함 (집합) | `CurrentScene` 필드를 통해 현재 실행 중인 `Scene` 객체를 참조하고 갱신함 |
| `GameScene` → `GameObject` | 포함 | 플레이어(`_player`), 보스(`_boss`), 발판 및 탄막(`_objects`, `_bullets`) 인스턴스를 생성·보유하고 제어함 |
| `BoxCollider` → `SpriteAnimator` | 연관 (의존) | `BoxCollider.Update()` 내부에서 `Owner.GetComponent<SpriteAnimator>()`를 호출해 현재 스프라이트의 `Width`와 `Height`를 읽어옴 |
| `GameScene`, `TitleScene`, `ResultScene`, `ShopScene` → `GameData`, `SceneManager` | 사용 | 정적 멤버에 접근해 플레이어 스탯/코인을 읽고 수정하며, 조건 충족 시 다음 씬으로 전환을 요청함 |
| `Component`, `Scene` → `Renderer` | 사용 | `Render(Renderer)` 메서드의 매개변수로 `Renderer`를 전달받아 화면 버퍼에 텍스트와 스프라이트를 기록함 |
| `GameScene`, `SpriteAnimator` → `Time`, `Input` | 사용 | `Time.DeltaTime`으로 이동량·타이머를 계산하고 `Input`으로 키 입력 상태를 조회함 |

---

### 2-4. 설계 판단

| 구분 | 대상 및 내용 | 판단 이유 |
| :--- | :--- | :--- |
| **추상 클래스로 만든 것** | `Component`, `Scene` | **공통 구현 및 상태 보유 필요:** `Component`는 모든 하위 컴포넌트가 공통으로 `Owner` 필드를 가져야 하고, 일부 컴포넌트는 `Render()`를 생략할 수 있도록 `virtual` 기본 구현을 제공해야 했습니다. `Scene` 역시 3단계 생명주기(`Enter`, `Update`, `Render`) 규약을 강제하면서 추후 공통 페이드 효과나 UI 필드를 확장하기 적합하여 추상 클래스로 설계했습니다. |
| **인터페이스로 만든 것** | *(사용하지 않음)* | **과도한 추상화 방지:** 콘솔 게임 규모상 모든 엔티티 동작이 `Component` 상속 체계 안에서 해결되며, 다중 상속 형태의 행위 계약(`IDamageable` 등) 대신 `Tag` 분기와 컴포넌트 조회(`GetComponent<T>()`)로 처리하는 편이 코드 복잡도를 낮추고 가독성을 유지하는 데 유리했습니다. |
| **고민했지만 따로 만들지 않은 클래스** | `PlayerController`, `BossAI`, `Bullet` | **참조 결합도 및 파편화 최소화:** 플레이어와 보스의 행동 로직을 별도 컴포넌트 클래스로 분리할지 고민했으나, 탄막 충돌·레이저 락온 좌표 참조 등 상호작용이 `GameScene`의 오브젝트 리스트와 강하게 얽혀 있어 `GameScene` 내부에서 통합 제어하는 편이 참조 전달 비용을 줄일 수 있었습니다. 탄막 또한 별도 클래스 대신 기존 `GameObject`에 `Tag`와 속도 벡터를 조합해 엔진 구조를 재사용했습니다. |

---


## 3. 자료구조와 알고리즘

<!-- 항목이 더 있으면 ① 블록을 통째로 복사해 번호와 그림 파일 이름(ds-3.png, algo-3.png …)을 바꿉니다. -->

### 3-1. 자료구조

#### ① (자료구조 이름) — (어디에 쓰나)

![자료구조 1](images/ds-1.png)

*그림 3. (그림 설명)*

- **담는 것:** 
- **쓰는 클래스:** 
- **고른 이유:** (다른 자료구조와 비교해서)
- **주요 연산과 시간 복잡도:** 

```csharp
// (선택) 핵심 코드
```

#### ② (자료구조 이름) — (어디에 쓰나)

![자료구조 2](images/ds-2.png)

*그림 4. (그림 설명)*

- **담는 것:** 
- **쓰는 클래스:** 
- **고른 이유:** 
- **주요 연산과 시간 복잡도:** 

### 3-2. 알고리즘

#### ① (알고리즘 이름) — (무엇을 해결하나)


![알고리즘1](algo-1.svg)
*그림 5. (그림 설명)*


| 항목 | 내용 |
| :--- | :--- |
| **문제** | 2D 플랫포머에서 대각선 이동 시 X·Y 좌표를 한꺼번에 갱신하면 발판의 윗면에 닿았는지 옆면에 부딪혔는지 구분할 수 없어 모서리에 끼이거나 바닥을 뚫고 떨어집니다. 또한 발판 아래에서 위로 점프할 때는 통과하고, 위에서 아래로 낙하할 때만 착지해야 합니다. |
| **단계** | **1. 이전 좌표 보존 및 X축 우선 이동:** 이동 전 플레이어의 하단 좌표(`prevBottom = Y + Height`)를 저장한 뒤 X축 속도(`_velX * dt`)만 먼저 적용하고 좌우 벽면·경계를 보정합니다.<br>**2. Y축 이동 및 AABB 겹침 검사:** 중력이 반영된 Y축 속도(`_velY * dt`)를 적용한 뒤 `BoxCollider.Intersects()`로 플레이어와 발판 사각형 영역의 교차 여부를 판정합니다.<br>**3. 단방향 발판 조건 판정 및 위치 스냅:** 겹침 발생 시 낙하 중(`_velY > 0`)이면서 이전 프레임의 발바닥 위치가 발판 윗면 위쪽(`prevBottom <= platform.Y + 0.5f`)에 있었을 경우에만 발판 윗면(`platform.Y - Height`)으로 좌표를 스냅하고 착지(`_isGrounded = true`) 상태로 전환합니다. |
| **쓰는 곳** | `BoxCollider.Intersects()`, `GameScene.Update()` |
| **시간 복잡도** | $O(N)$ ($N$: 현재 씬에 활성화된 발판 및 오브젝트의 총 개수. 프레임당 1회 순회하며 상수 시간 $O(1)$의 사각형 범위 비교 수행) |
| **실제 게임과 다른 점** | 상용 2D 물리 엔진(Box2D 등)은 고속 이동 시 터널링(Tunneling) 방지를 위해 이동 경로 전체를 투영하는 연속 충돌 감지(CCD)와 접촉 법선 벡터(Contact Normal)를 계산하지만, 본 콘솔 엔진에서는 60 FPS 고정 프레임 환경에 맞춰 축 분리(X축 ➔ Y축 순차 처리)와 이전 프레임 하단 좌표 비교만으로 가볍고 직관적인 플랫포머 물리를 구현했습니다. |

```csharp
// 1. 이동 전 발바닥 좌표 기록 및 X축 선행 이동
float prevBottom = _player.Y + pCol.Height;
_player.X += _velX * dt;

// 2. Y축 이동 후 단방향 발판 충돌 검사
_player.Y += _velY * dt;
_isGrounded = false;

foreach (var obj in _objects)
{
    if (!obj.IsActive || obj.Tag != "Platform") continue;
    var oCol = obj.GetComponent<BoxCollider>()!;

    // 3. AABB 겹침 + 낙하 중 + 이전 프레임에 발판 위에 있었는지 판정
    if (pCol.Intersects(oCol) && _velY > 0 && prevBottom <= obj.Y + 0.5f)
    {
        _player.Y = obj.Y - pCol.Height; // 발판 윗면으로 위치 스냅
        _velY = 0;
        _isGrounded = true;
    }
}
```

#### ② (알고리즘 이름) — (무엇을 해결하나)

![알고리즘 2](images/algo-2.png)

*그림 6. (그림 설명)*

- **문제:** 
- **단계:**
  1. 
  2. 
- **쓰는 곳 (클래스 · 메서드):** 
- **시간 복잡도:** 

### 3-3. 한눈에 정리

| 이름 | 구분 | 쓰는 곳 | 시간 복잡도 | 한 줄 이유 |
| --- | --- | --- | --- | --- |
| | 자료구조 | | | |
| | 알고리즘 | | | |

---

## 4. 참고 자료

- 그림 1: (캡처한 곳 / 이미지 출처)
- (참고한 글 · 영상 · 문서)
