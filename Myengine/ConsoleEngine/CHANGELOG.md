## 0.3.0
- 바뀜: Update의 deltaTime = 지난 프레임에 실제로 걸린 시간 (고정 0.05 아님)
- 추가: GameBase.MaxDeltaTime(0.1초)과 ClampDeltaTime — 긴 멈춤 뒤 순간이동 방지
- 추가: FrameStats — 최근 30프레임의 평균·최댓값 (링 버퍼)
- 추가: GameBase.ShowStats — 오른쪽 위에 FPS와 작업 시간(W)
- 테스트: FrameStatsTests 6개 (모두 11개)
- 데모: ShowStats 켜기, H로 무거운 프레임 실험


## 0.4.0
- 추가: InputState — 이번 프레임에 눌린 키 (WasPressed, CountPressed)
- 추가: ICommand, KeyMap — 키를 명령에 묶기 (Bind·Unbind·IsBound·Rebind·Handle)
- 추가: GameBase.Keyboard, GameBase.Keys (protected)
- 바뀜: 묶인 키는 명령이, 나머지는 Input이 처리
- 바뀜: GameBase.Input abstract → virtual (기존 override는 그대로 컴파일)
- 테스트: KeyMapTests 4개, InputStateTests 2개 (모두 17개)
- 데모: 이동은 MoveCommand, K로 ←/→ ↔ A/D, R은 Keyboard로 (H 실험 삭제)

