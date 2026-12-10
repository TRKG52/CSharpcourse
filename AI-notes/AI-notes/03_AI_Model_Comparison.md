[← 이전: 02. 토큰 절약 전략](./02_Token_Optimization_Strategies.md) | [AI Notes 목록](./README.md)

---

# 03. 주요 AI 모델 비교 (Google Gemini · Anthropic Claude · OpenAI)

> **학습 목표:** Google Gemini, Anthropic Claude, OpenAI 계열 모델이 컨텍스트 창 크기, 프롬프트 캐싱, 토큰 측정 방식, 추론 특성에서 어떤 설계 차이를 가지는지 비교한다.

---

## 1. 컨텍스트 창(Context Window)과 실질 유효 범위

공식 스펙상의 최대 컨텍스트 크기("Claimed Context")와, 실제로 긴 문서 속에서 여러 정보를 정확히 찾아내는 실질 유효 범위("Effective Context")에는 차이가 있다.

| 제공사 | 대표 컨텍스트 크기 | 실질 유효 범위 및 특징 | 주의사항 |
| :--- | :--- | :--- | :--- |
| **Google Gemini** | **1M ~ 2M 토큰** | 초장문 컨텍스트에서 다중 정보 검색(Multi-needle Recall) 유지력이 강점으로 꼽히며, 텍스트·이미지·영상 등 멀티모달 처리에 유리 | 특정 임계치(예: 200K 초과 구간)에서 **롱 컨텍스트 차등 과금(Long-Context Pricing)**이 적용될 수 있음 |
| **Anthropic Claude** | 최대 **1M 토큰** *(모던 플래그십 기준)* | 구조적 추론, 복잡한 지침 준수, 긴 에이전트 루프(코딩·리팩토링) 정확도가 높음. 다만 500K 초과 구간에서는 회수율이 다소 하락할 수 있음 | 명시적 캐싱으로 비용을 크게 낮출 수 있으나, 대용량 입력 시 캐시 쓰기/유지 전략이 중요 |
| **OpenAI (GPT)** | **400K ~ 1M 토큰** *(모델별 상이)* | 128K ~ 500K 이하에서 매우 높은 정확도와 안정적인 함수/도구 호출(Tool Calling) · 구조화 출력(Structured Output) 제공. 500K 이상에서는 리콜 저하 경향 | 플래그십 모델에서도 특정 토큰 임계치(예: 272K 초과 등) 도달 시 입력·출력 단가 2배 할증 등 롱 컨텍스트 구간 주의 필요 |

---

## 2. 프롬프트 캐싱(Prompt Caching) 방식 비교

장문 코드베이스나 시스템 프롬프트를 반복 전송할 때 비용·지연을 가장 크게 줄여주는 기능이 **프롬프트 캐싱**이며, 세 회사의 접근 방식이 뚜렷하게 다르다.

| 비교 항목 | Google Gemini | Anthropic Claude | OpenAI |
| :--- | :--- | :--- | :--- |
| **캐싱 방식** | **Implicit(자동) + Explicit(명시적 리소스)** 모두 지원 | **Explicit Breakpoints** (`cache_control: {"type": "ephemeral"}`로 경계 직접 지정) | **Automatic (Implicit)** (별도 설정 없이 일정 길이 이상 동일 Prefix 자동 캐싱) |
| **입력 비용 할인** | 일반 입력 대비 **약 75% 수준 할인** *(Explicit 캐시는 시간당 보관 비용 병행)* | 캐시 읽기 토큰 **최대 90% 할인** *(최초 캐시 쓰기 시 소폭 할증)* | 캐시 적중 입력 토큰 **약 50% 할인** |
| **기본 유효 시간 (TTL)** | 기본 **1시간** (연장·커스텀 가능) | 기본 **5분** (캐시 적중 시마다 자동 갱신) | 짧은 기본 TTL (보통 **5~10분** 내외) |
| **개발자 제어권** | 중~상 (자동 스트리밍 + 명시적 캐시 객체 관리) | 높음 (어디까지 캐싱할지 세밀하게 제어) | 낮음 (설정 불필요, 백엔드 휴리스틱에 의존) |

---

## 3. 토큰 카운팅 및 API 사용량 확인 방식

```text
OpenAI    ──▶ tiktoken(클라이언트 사전 계산) + usage.input_tokens_details.cached_tokens
Claude    ──▶ cache_creation_input_tokens / cache_read_input_tokens / input_tokens
Gemini    ──▶ usageMetadata (promptTokenCount / cachedContentTokenCount)
```

* **OpenAI (`tiktoken`):** 오픈소스 토크나이저 라이브러리로 API 호출 전 로컬에서 정확한 토큰 수를 미리 계산할 수 있다.
* **Anthropic Claude:** 응답 메타데이터에 일반 입력·캐시 생성·캐시 읽기 토큰이 분리되어 있어 캐시 효율을 정밀하게 감사(Audit)하기 좋다.
* **Google Gemini:** `usageMetadata`의 전체 프롬프트 토큰(`promptTokenCount`)에서 캐시된 토큰(`cachedContentTokenCount`)을 빼면 순수 신규 입력 토큰을 계산할 수 있다.
* **한국어·코드 공통 특성:** 세 모델 모두 영어 위주 BPE/SentencePiece 기반 어휘 사전을 쓰기 때문에, **한국어 텍스트는 영어 대비 같은 내용이라도 더 많은 토큰**을 소비하는 경향이 있다(어휘 사전 크기가 큰 최신 토크나이저일수록 격차가 완화됨).

---

## 💡 핵심 요약 (Key Takeaways)

1. **초장문 문서·멀티모달(영상/이미지/대규모 코드베이스)** 처리와 긴 캐시 TTL이 중요하면 **Gemini** 계열이 강점을 가진다.
2. **복잡한 다단계 코딩·지침 준수**와 **최대 90% 수준의 명시적 캐시 제어**가 필요하면 **Claude** 계열이 유리하다.
3. **별도 설정 없는 자동 캐싱**과 **안정적인 도구 호출·구조화 출력 생태계**가 필요하면 **OpenAI** 계열이 적합하다.

---

## 📝 오늘의 메모 / 트러블슈팅

* 어떤 모델을 쓰더라도 **"필요한 컨텍스트만 정확히 남기기"**와 **"정적 프롬프트 앞배치(캐시 적중)"**가 토큰·비용 절감에서 가장 효과가 큰 공통 원칙이다.
* 실제 API 서비스에 연동할 때는 각 제공사의 공식 가격표(Price Table)와 최신 모델 스펙(컨텍스트 한도, 할증 임계치)을 배포 시점에 반드시 다시 확인해야 한다.

---

## 🔗 참고 자료

- [01. AI는 언제, 얼마나 토큰을 사용하는가?](./01_When_And_How_Tokens_Are_Used.md)
- [02. AI 토큰 절약 실전 전략](./02_Token_Optimization_Strategies.md)
- [Google AI - Gemini API Context Caching](https://ai.google.dev/gemini-api/docs/caching)
- [Anthropic - Prompt Caching](https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching)
- [OpenAI - Prompt Caching](https://platform.openai.com/docs/guides/prompt-caching)
