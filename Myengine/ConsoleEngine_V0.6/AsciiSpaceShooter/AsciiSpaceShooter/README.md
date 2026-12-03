# ASCII SPACE SHOOTER

기존 ConsoleEngine v0.7.0 계열을 참조하는 C# 콘솔 슈팅 게임.

## 실행
1. 압축을 풀어 AsciiSpaceShooter 폴더를 기존 ConsoleEngine 프로젝트 폴더와 같은 상위 폴더에 배치한다.
2. AsciiSpaceShooter.csproj를 Visual Studio에서 열고 실행(F5)한다. 또는 해당 폴더에서 `dotnet run`을 실행한다.
3. 엔진 위치가 다르면 csproj의 EngineProject 값을 실제 ConsoleEngine.csproj 경로로 변경한다.
4. 엔진의 대상 프레임워크가 net8.0과 호환되지 않으면 게임 프로젝트의 TargetFramework를 엔진에 맞춘다.
5. 콘솔 창은 최소 65열 x 29행을 권장한다.

기존 프로젝트에 직접 넣으려면 Program.cs를 교체하고 ShooterScene.cs, Shape.cs, Shapes.cs, AsciiCanvas.cs를 추가한다. 이미 같은 이름의 파일이 있다면 중복 추가하지 않는다. AsciiArtCanvas.cs에는 Shape 및 AsciiCanvas가 중복 선언되어 있으므로 동시에 컴파일하지 않는다.

## 조작
- Enter: 시작 / 재시작
- WASD / 방향키: 이동
- Space: 발사 (키 반복으로 연사 가능)
- P: 일시정지
- Esc: 타이틀 복귀 / 타이틀에서 종료

## 구조
- Program.cs: 기존 SceneGame을 생성하고 Run 호출
- ShooterScene.cs: 타이틀, 플레이, 결과 장면과 게임 규칙, 화면 어댑터
- Shapes.cs: 기존 ASCII 모양 (원본 유지)
- Shape.cs: 기존 셀 단위 충돌 판정 (원본 유지)
- AsciiCanvas.cs: 기존 그림 버퍼 (원본 유지)

게임은 엔진의 Input/Update/Render를 이용한다. AsciiCanvas.ToString()의 각 줄을 Screen.DrawText()로 전달하므로 별도 콘솔 출력 루프를 만들지 않는다. 충돌은 Shape.CellsOverlap을 사용한다. 적 처치 +100점, 초기 체력 5, 20초마다 레벨 상승. 피격 후 0.9초 무적.

## 검증 범위
제공된 엔진 API와 소스 기준으로 작성했다. 이 환경에는 .NET SDK와 전체 엔진 프로젝트가 없어 실제 빌드 및 플레이 테스트는 수행하지 못했다. 엔진 소스는 포함하지 않았다.
