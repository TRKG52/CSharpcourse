# PlatformerGame (ConsoleEngine 기반)

게임 분석 문서의 클래스 설계와 알고리즘(50ms 코요테 타임, 100ms 점프 입력 버퍼링, AABB 충돌 판정) 및 상점(`ShopScene`)이 반영된 C# 콘솔 플랫포머 게임 소스 코드입니다.

## 포함된 파일
- `Interfaces.cs`: `IUpdatable`, `ICollidable`, `ICoyoteJumpable`
- `StructsAndEnums.cs`: `Vector2`, `RectF`, `GameState` (`SHOP` 상태 추가)
- `GameObject.cs`: `GameObject`, `MovableEntity` 추상 클래스
- `Entities.cs`: `Platform`, `MovingPlatform`, `Trap`, `Item`, `Goal`, `Enemy`
- `Player.cs`: 코요테 타임 및 점프 버퍼링이 구현된 `Player`
- `CameraAndInput.cs`: `Camera`, `InputManager`
- `ShopScene.cs`: `S` 키로 열고 점수를 소비해 능력치/목숨을 구매하는 상점 화면
- `PlatformerGameApp.cs`: `GameBase`를 상속한 메인 게임 루프 및 AABB 물리 충돌 처리
- `Program.cs`: 실행 진입점
