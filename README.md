# [프로젝트 이름]

> 이 저장소의 주제를 한 문장으로 쓰세요.
> 예: C# 기초부터 매일 쌓는 학습·개발 기록

이 저장소는 **매일 업데이트하는 개발 기록**입니다. 하루에 한 번, 작업을 PR로 올리고 그날의 문서를 남깁니다.

## 개발 기록 (매일 추가)

가장 최근 날짜가 맨 위입니다. 상세 내용은 [개발 일지](./docs/개발일지.md)에서 날짜로 확인하세요.

| 날짜 | 한 일 | 작성 문서 | PR |
|---|---|---|---|
| 2026-11-18 | 변수 | [개발 과정](./docs/20261117TIL.md) | |
| 2026-11-19 | 웹입문서 | [개발 과정](./src/웹%20입문서/웹%20입문서.md) | |
| 2026-11-20 | 반복조건문 | [개발 과정](./src/day3/) | |
| 2026-11-23 | 객체지향 | [개발일지](./docs/개발일지/20261123.md) | |
| 2026-11-24 | pull request | [shooting 게임 실습](./docs/게임개발개념라이브러리/게임루프&아키텍쳐/게임루프/탄막슈팅/) | |
| 2026-11-25 | team project | [시스템 문서](https://github.com/MunJaeSeong/ConsoleEngineGame/blob/HEAD/docs/game/System.md) | |
| 2026-11-26 | team project system | [README](https://github.com/MunJaeSeong/ConsoleEngineGame#readme) | |
| 2026-11-27 | 자료구조 알고리즘 | [자료구조 알고리즘](./docs/개발일지/20261127/자료구조%20알고리즘.md) | |
| 2026-11-30 | 테트리스 구현 | [개발일지 폴더](./docs/개발일지/20261130/) | |
| 2026-11-30 | 콘솔엔진0.3구현 | [변경 기록](./Myengine/ConsoleEngine/CHANGELOG.md) | |
| 2026-11-30 | 플랫포머 게임 분석 | [코요테 점프](./docs/개발일지/게임분석실습/플랫포머/template/game-analysis.md) | |
| 2026-11-30 | 콘솔엔진| [코요테 점프](./docs/개발일지/게임분석실습/플랫포머/template/game-analysis.md) | |
| 2026-11-30 | 콘솔엔진| [인풋기능추가](./@CSharpcourse/Myengine/ConsoleEngine/CHANGELOG.md)| |
| 2026-12-02 | 장면 전환| [포켓몬스터 분석](./docs/개발일지/게임분석실습/포켓몬스터/SceneFlow.md)| |
| 2026-12-07 | 콘솔 애니메이션 게임 구현 | [ConsoleAnimation](./docs/mygame_mk.1/template/game-analysis.md)| |
| 2026-12-08 | 카메라 연출 | [카메라](./docs/개발일지/게임분석실습/카메라/카메라.md)| |

## 바로가기
![flow chart](assets/game_loop_flowchart.svg)
| 문서 | 무엇이 있나요 |
|---|---|
| [개발 일지](./docs/개발일지.md) | **날짜별 작업 기록 — 이 저장소의 중심** |
| [문서 작성 규격](./docs/규격/README.md) | 어떤 문서를 어떻게 쓰는지 · 오늘 뭘 쓸지 고르기 |
| [소스 코드](./src) | 실제 구현 |
| [PR 작업 내역](./docs/pr-log.md) | 브랜치·PR·셀프 코멘트 기록 |
| [셀프 코멘트](./docs/self-comment.md) | PR에 남긴 셀프 리뷰 모음 |

## 매일 하는 일 (리듬)

1. 작업 브랜치를 만들고 코드·문서를 작성합니다.
2. [개발 일지](./docs/개발일지.md)에 오늘 한 덩어리를 추가하고, **어떤 문서를 썼는지** 고릅니다([규격](./docs/규격/README.md) 참고).
3. `add → commit → push → PR` 로 올리고 내 diff에 셀프 코멘트를 남깁니다.
4. 위 **개발 기록** 표에 오늘 한 줄을 추가합니다.

## 실행

```bash
cd src
dotnet run -c Release
```

---

폴더 구조와 브랜치·PR 작업 방식은 [구조-안내.md](./구조-안내.md)를 보세요.
