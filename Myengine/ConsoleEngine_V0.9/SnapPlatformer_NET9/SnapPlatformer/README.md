# Skyline / Snap
Windows / Visual Studio 2022 (NET 9 SDK 지원 버전), .NET 9.0.

1. ZIP 압축 해제 후 SnapPlatformer.csproj 열기
2. Ctrl+F5 실행. 콘솔 창은 100x28 문자 이상 권장.
3. Enter 시작 / 재시작, A/D 또는 좌우 화살표 이동, Space/W/위 화살표 점프, Esc 종료.

## 설계
- 월드 205 x 40 타일, 출발 x=2, 목표 x=202, 속도 10 tiles/s: 순수 수평 이동 20초. 점프 및 실수 포함 실제 플레이 시간은 더 길 수 있음.
- 화면 한 타일 = ASCII 두 문자. 월드 좌표와 화면 좌표 분리.
- Camera: 가로 36~64%, 세로 32~68% 데드존, 지수 보간, 월드 경계 제한.
- Platform snap: 하강 중 이전/현재 발 위치가 발판 상단을 통과하면 상단에 정확히 스냅하는 단방향 발판.
- Screen: 문자/색상 백 버퍼를 만든 뒤 ANSI 홈 위치에서 한 번에 출력. 프레임 중 Console.Clear 호출하지 않음. 실제 콘솔 호스트에 따라 미세한 깜빡임은 가능.
- Game juice: 점프/착지/코인 파티클, 착지/낙하 카메라 흔들림, 코인 획득 색상 강조, 코요테 타임과 점프 버퍼, 패럴렉스 별 배경.
- Title -> Game -> Result -> Retry. 낙하 시 체크포인트 복귀.
- Windows GetAsyncKeyState 및 ANSI VT 사용. 이스케이프는 C# 문자열의 \\ (리터럴 역슬래시) 및 \x1b (ANSI ESC)로 처리. 본 게임의 ASCII 그래픽에는 역슬래시 문자를 사용하지 않음.
- 이 환경에는 .NET SDK가 없어 실제 빌드/실행 검증은 하지 못했음.
