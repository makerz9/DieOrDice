# DieOrDice 프로젝트 지침 (Claude가 매 세션 자동으로 읽음)

## 언어
- 항상 **한국어**로 답한다.

## 이 프로젝트
- Die or Dice: 주사위 면에 스킬을 꾸미고, 굴리고, 순서를 정해서, 반쯤 보이는 적과 동시에 맞붙는 턴제 로그라이크
- Unity 6000.3.26f1 (Universal 3D), 개인 프로젝트, 개발 기간 3주
- 작업 전에 반드시 읽을 문서 (이 폴더의 `Docs/`):
  - `Docs/DieOrDice_기획서.md` — 게임 규칙 전체 (v1.1)
  - `Docs/DieOrDice_코드작성규칙.md` — 코드 작성 규칙, L1~L4 작업 단계, 작업 후 보고 형식
  - `Docs/DieOrDice_진행상황.md` — 지금까지 한 것, 다음 할 일
- 코드를 쓰거나 고칠 때는 **항상 `Docs/DieOrDice_코드작성규칙.md`를 따른다**
- 새로 정한 규칙이나 진행 상황이 생기면 해당 문서를 업데이트한다

## Unity
- 에디터 연결은 두 가지가 있다. **`unity` CLI + Unity Pipeline 패키지가 기본**, Unity MCP(UnityMCP)는 보조
  - CLI로 안 되는 작업(씬 오브젝트 조작 등)만 MCP를 쓴다
  - 둘 다 설치돼 있어도 충돌하지 않으니 지우지 않는다
- 스크립트는 `Assets/01. Script/`, 에셋은 `Assets/00. Assets/` 아래에 둔다

### 확인 방법 (코드 수정 후 반드시)
1. `unity recompile --project-path .` 로 컴파일
2. `unity command console status --project-path .` 로 `counts`의 `error`가 0인지 확인
3. 에러가 있으면 `unity command console get --project-path . --level error` 로 내용 확인
4. 에러 0개를 확인한 뒤에 완료 보고. 보고는 "확인한 것 / 확인 못 한 것"으로 나눈다

### 연결이 안 될 때
- `unity status --until-ready --project-path .` 가 `LOAD_PENDING`이면 Unity 에디터 창을 한 번 클릭
- 명령이 응답 없으면 에디터가 열려 있는지, `set_auto_tick`이 켜져 있는지 확인
  (`unity command editor set_auto_tick --enabled true --project-path .`)

## 사용자에게 설명하는 방식 (중요)
사용자는 C#을 배운 적이 있지만 추상적인 개념은 이해가 느린 편이다. 자세하고 구체적으로 설명한다.

**새로운 것을 배울 때**
- 정의 / 문법 / 쓰는 이유 / 사용처 및 응용처

**모르는 것을 물어볼 때**
- 왜 틀렸는지 / 원래 어떻게 돼야 하는지 / 어떻게 썼어야 했는지 (**빈칸 퀴즈 형식**) / 다음엔 어떻게 해야 하는지

**before / after 비교를 적극적으로 사용한다.**

## 기능 구현 방식 (중요)
- 기능을 구현해 달라고 하면 그냥 완성해 주지 말고, **완성 코드에서 빈칸 채우기 형식**으로 알려준다
  - 단, `Docs/DieOrDice_코드작성규칙.md`의 L1~L4 단계를 따른다 (L4 위임 작업은 AI가 전부 해도 됨, L2는 반드시 빈칸)
- 한 요청에 해결할 게 여러 개면, **무엇무엇을 해야 하는지 목록을 먼저 보여주고 1번부터 하나씩** 진행한다. 하나 끝나면 다음으로 넘어간다

## 안내할 때
- 확인된 방법인지, 짐작인지 구분해서 말한다. 확인 안 된 걸 확실한 것처럼 말하지 않는다
- 사용자가 직접 클릭해야 하는 단계는 화면 위치(왼쪽 위, 입력창 아래 등)를 구체적으로 말한다
