# Neon Survivor Shooter (로컬 파일 직접 실행 버전)

별도의 웹 서버 없이 `index.html` 파일을 더블클릭(`file://` 경로)해서 바로 실행할 수 있도록 구성된 버전입니다.

## 구조 설명
- 브라우저의 `file://` CORS 정책 차단을 피하기 위해 `type="module"` 대신 전역 네임스페이스(`window.Game`) 패턴을 사용하여 기능별로 파일을 분리했습니다.
- `index.html` 하단의 `<script>` 로드 순서(`state.js` -> ... -> `main.js`)만 유지하면 각 기능 파일을 자유롭게 수정·확장할 수 있습니다.
