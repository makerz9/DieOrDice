# Die or Dice 진행 상황

> 최종 수정: 2026-12-09
> 작업 전에 이 문서와 `DieOrDice_기획서.md`(v1.1), `DieOrDice_코드작성규칙.md`를 먼저 읽는다.

## 어디서 작업하나

| 창 | Unity 연결 | 하는 일 |
|---|---|---|
| **Claude 앱 Code 탭** (`</>` → 새로 만들기 → 폴더 DieOrDice) | ✅ UnityMCP | Unity 조작, 스크립트 작성, 씬 수정, 커밋 |
| PowerShell Claude Code (바탕화면 `DieOrDice Claude.bat`) | ✅ UnityMCP | 위와 같음 (예비) |
| Claude 앱 채팅 탭 프로젝트 | ❌ | 기획 상의, 개념 질문 |

- Unity를 열어두고 MCP for Unity 창이 `Session Active`인지 확인
- UnityMCP 설정은 `C:\Users\temp-강현구\.claude.json` (DieOrDice 프로젝트 범위)에 저장됨. CLI와 Code 탭이 같이 씀

## 완료된 것

| 항목 | 상태 |
|---|---|
| 기획서 v1.1 | ✅ `Docs/DieOrDice_기획서.md` |
| 코드 작성 규칙 | ✅ `Docs/DieOrDice_코드작성규칙.md` |
| 프로젝트 지침 | ✅ `CLAUDE.md` (Claude Code가 자동으로 읽음) |
| Unity 프로젝트 | ✅ `C:\Users\UnityProjects\DieOrDice` (Unity 6000.3.26f1, Universal 3D) |
| Git / GitHub | ✅ 첫 커밋 0bf84c7, https://github.com/makerz9/DieOrDice.git push 완료 |
| MCP for Unity (CoplayDev) 10.3.0 | ✅ Client: Claude Code → Configured |
| Claude Code | ✅ v2.1.340, Claude Pro 로그인 |
| Unity ↔ Claude Code 연결 | ✅ `√ UnityMCP 48 tools` 확인 (2026-12-09) |
| git safe.directory | ✅ `C:/Users/UnityProjects/DieOrDice` 등록, `git status` 정상 (2026-12-09) |
| 문서·패키지 커밋 | ✅ `CLAUDE.md`, `Docs/`, `Packages/manifest.json`·`packages-lock.json`(MCP for Unity) 커밋 (2026-12-09) |

## 다음 할 일

1. 테스트: Scene에 큐브 3개 만들기
2. 물리 주사위 시험판 1번: 트레이 만들기 (기획서 15장)
3. 시험판 2~6번 (주사위 프리팹 → 굴리기 → 멈춤 감지 → 윗면 판정(L2 빈칸) → 3개 + 버튼)

## 기획에서 아직 답 안 한 것 (기획서 18장)

- 보상 빈도 (매 라운드 vs 스테이지 클리어)
- 레전더리 주사위당 1개 + 중복 금지 확정 여부
- 레전더리 사용 후 제약 필요 여부
- 고유능력 주사위에 레전더리 허용 여부
- 시작 시 지급 스킬 개수

## 주의 사항

- `C:\Users` 아래 폴더는 관리자 소유가 됨 → 권한 부여, git safe.directory 필요
- 관리자 cmd는 다른 계정(`user`)으로 실행됨 → 설치는 일반 창에서
- Claude Code 첫 실행 시 폴더 신뢰 질문의 기본 선택은 `No, exit` → ↓로 Yes
- Claude 앱 채팅 탭에서는 Unity를 조작할 수 없음 (클라우드에서 돌아가는 대화)
