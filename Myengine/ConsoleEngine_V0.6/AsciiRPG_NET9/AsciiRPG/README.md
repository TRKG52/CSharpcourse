# ASCII RPG: STAR KINGDOM (.NET 9)

기존 ConsoleEngine v0.7 계열 프로젝트를 사용합니다. 엔진 미포함.

## 실행
1. AsciiRPG 폴더를 ConsoleEngine 폴더와 같은 상위 폴더에 배치합니다.
2. Visual Studio 솔루션 우클릭 > 추가 > 기존 프로젝트 > AsciiRPG.csproj.
3. AsciiRPG를 시작 프로젝트로 설정하고 Ctrl+F5. 콘솔은 최소 73x31 권장.
4. .NET 9 SDK 필요. 엔진 경로가 다르면 csproj의 EngineProject를 수정합니다.

## 플레이
- WASD/방향키 이동, E 상호작용, ESC 타이틀.
- T 마을: 무료 회복, 물약/검/방어구 구매. B 보스: 레벨 4 이상.
- 전투: 1 공격, 2 방어, 3 물약, 4 도주, 5 강공격(3턴마다).
- 몬스터를 처치해 경험치와 골드를 얻고 레벨업하면 체력이 회복됩니다.
- 최종 보스를 처치하면 승리. 저장 기능 없음.

## 구조
Program: SceneGame 실행. RpgScenes: 타이틀, 필드, 전투, 상점, 결과 및 Hero/Enemy 데이터.
Shapes, Shape, AsciiCanvas: 제공된 원본 그대로. Art: AsciiCanvas.ToString()을 엔진 Screen.DrawText에 전달.
AsciiArtCanvas.cs는 중복 정의 방지를 위해 포함하지 않았습니다.

전체 엔진 및 .NET SDK가 없는 제작 환경에서 실제 빌드는 검증하지 못했습니다.
