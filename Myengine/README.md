# 콘솔 엔진과 게임 실습

버전별로 콘솔 엔진을 발전시키고, 엔진 위에 여러 장르의 실습 게임을 구현한 폴더입니다.

| 폴더 | 설명 |
|---|---|
| [`AshenDuel_NET9`](./AshenDuel_NET9) | .NET 9 기반 대전 게임 실습 |
| [`ConsoleEngine_V0.7`](./ConsoleEngine_V0.7) | 초기 콘솔 엔진과 게임 예제 |
| [`ConsoleEngine_V0.9`](./ConsoleEngine_V0.9) | 장면 관리와 구성 요소가 확장된 엔진 버전 |

## ConsoleEngine_V0.9 주요 프로젝트

- `ConsoleEngine`: 화면, 씬, 게임 오브젝트, 입력, 충돌 등 엔진 코어
- `ConsoleEngineApp_net9`: 엔진 기능을 조합한 샘플 앱
- `PlatGame`: 플랫폼 게임 실습
- `DodgeGame`: 회피 게임 실습
- `PocketMonConsole`: 필드와 배틀 씬이 있는 콘솔 게임
- `SnapPlatformer_NET9`: 스냅 플랫폼 이동 실습
- `ProceduralDungeon_NET9`: 절차적 던전 생성 실습
- `*Tests`: 화면, 입력, 프레임 통계 테스트

각 프로젝트는 프로젝트 폴더 안의 `.csproj`를 기준으로 실행할 수 있습니다.

```powershell
cd .\ConsoleEngine_V0.9\PlatGame
dotnet run
```
