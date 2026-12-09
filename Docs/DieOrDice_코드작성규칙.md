# Die or Dice 코드 작성 규칙

> AI(MCP 포함)와 사람 모두 이 규칙을 따른다.
> AI는 코드를 작성하거나 수정할 때마다 이 파일을 먼저 확인한다.

---

## 1. 파일 헤더 (모든 스크립트 최상단)

```csharp
// ============================================================
// 파일명   : DiceRoller.cs
// 역할     : 주사위 하나에 힘과 회전을 줘서 굴린다
// 소속     : Dice (주사위 시스템)
// 받는 것  : RollDice() 호출
// 주는 것  : OnRollStarted 이벤트
// 의존     : Rigidbody
// 작성     : AI (L3) / 검토: 미완료
// ============================================================
```

| 항목 | 쓰는 법 |
|---|---|
| 역할 | 이 스크립트가 하는 일 **한 문장**. 두 문장이 필요하면 스크립트를 나눌 신호 |
| 소속 | 시스템 이름: Dice / Skill / Slot / Combat / AI / Presenter / UI / Game |
| 받는 것 | 다른 스크립트가 이 스크립트에 주는 값이나 호출 |
| 주는 것 | 이 스크립트가 밖으로 내보내는 값이나 이벤트 |
| 의존 | 꼭 필요한 컴포넌트나 다른 스크립트 |
| 작성 | 사람 / AI (L2·L3·L4) + 검토 완료 여부 |

"받는 것 / 주는 것"이 시스템 사이의 **이음매**다. 이음매가 바뀌면 반드시 알린다.

---

## 2. 클래스 내부 순서와 region

아래 순서를 지키고, 비어 있는 region은 만들지 않는다.

```csharp
public class DiceRoller : MonoBehaviour
{
    #region 인스펙터 설정
    #endregion

    #region 내부 상태
    #endregion

    #region 이벤트
    #endregion

    #region 유니티 생명주기
    #endregion

    #region 공개 함수
    #endregion

    #region 기능: (기능 이름)
    #endregion
}
```

| region | 들어가는 것 |
|---|---|
| 인스펙터 설정 | `[SerializeField] private` 변수 (조정할 수치, 참조) |
| 내부 상태 | 실행 중 바뀌는 private 변수 |
| 이벤트 | `event`, `Action` 선언 |
| 유니티 생명주기 | `Awake`, `Start`, `Update`, `OnEnable` 등 |
| 공개 함수 | 다른 스크립트가 호출하는 public 함수 |
| 기능: OOO | 내부 함수를 **기능 단위로** 묶음 (예: `기능: 멈춤 감지`, `기능: 윗면 판정`) |

---

## 3. 함수 분리 규칙

- **함수 하나 = 일 하나.** 함수 이름을 "~하고 ~한다"로 지어야 하면 나눈다
- 함수 길이는 **30줄 이하**를 목표로
- `Update`, `Start` 같은 생명주기 함수는 **다른 함수를 부르기만** 하고 직접 로직을 넣지 않는다

```csharp
// ❌ Before
void Update()
{
    if (_isRolling)
    {
        // 멈췄는지 검사하는 코드 15줄...
        // 윗면을 판정하는 코드 20줄...
    }
}

// ✅ After
void Update()
{
    if (_isRolling)
        CheckStopped();
}
```

---

## 4. 주석 규칙

**① 모든 함수 위에 `///` 요약 주석** (IDE에서 마우스를 올리면 보임)

```csharp
/// <summary>
/// 주사위가 완전히 멈췄는지 확인하고, 멈췄으면 윗면을 판정한다.
/// </summary>
/// <returns>멈췄으면 true</returns>
private bool CheckStopped() { ... }
```

**② 줄 주석은 "무엇"보다 "왜"**
- "무엇"은 함수 이름과 변수 이름으로 드러나게 짓는다
- 주석은 **왜 이렇게 했는지, 왜 이 값인지**를 쓴다

```csharp
// ❌ 무엇: 속도를 확인한다
// ✅ 왜:   속도가 0이 아니어도 거의 멈춘 상태로 오래 흔들릴 수 있어서 임계값으로 판정
if (_rb.linearVelocity.sqrMagnitude < StopThreshold)
```

**③ 처음 쓰는 Unity API나 수학에는 학습용 설명**

```csharp
// [학습] Vector3.Dot(a, b): 두 방향이 얼마나 같은지 -1 ~ 1로 알려줌
//        1 = 완전히 같은 방향, 0 = 직각, -1 = 정반대
float dot = Vector3.Dot(worldDir, Vector3.up);
```

---

## 5. 이름 규칙

| 대상 | 규칙 | 예시 |
|---|---|---|
| 클래스, 함수, 프로퍼티 | PascalCase | `DiceRoller`, `RollDice()` |
| private 변수 | `_` + camelCase | `_rigidbody`, `_isRolling` |
| 지역 변수, 매개변수 | camelCase | `faceIndex` |
| 상수 | PascalCase | `MaxDiceCount` |
| bool | is / has / can 으로 시작 | `_isRolling`, `hasLegendary` |
| 이벤트 | On + 과거형/현재형 | `OnRollStarted`, `OnRollFinished` |

---

## 6. 금지 사항

- 인스펙터에 보여야 하는 값을 `public` 필드로 만들기 → `[SerializeField] private` 사용
- 코드 안에 숫자 직접 쓰기 (매직 넘버) → `[SerializeField]`나 데이터 에셋으로
- ScriptableObject에 실행 중 바뀌는 상태 저장 → `SkillInstance` 같은 일반 클래스에 저장
- 스크립트 하나가 여러 역할 맡기 (예: 굴리기 + 판정 + UI 표시)
- `Update` 안에서 `GetComponent`, `Find` 호출 → `Awake`에서 미리 저장
- 다른 시스템의 내부 변수를 직접 수정 → 공개 함수나 이벤트로만

---

## 7. AI 작업 후 보고 형식

AI는 작업이 끝나면 아래 형식으로 보고한다.

```
[만든/수정한 파일]
- DiceRoller.cs (새로 만듦)

[함수 목록]
- RollDice(): 힘과 회전을 줘서 굴림 시작
- CheckStopped(): 멈춤 확인

[이음매 변화]
- 없음 / 있음: (무엇이 바뀌었는지)

[사람이 확인할 것]
- Play 후 주사위가 트레이 밖으로 나가지 않는지
- 인스펙터의 RollForce 값 조정 필요
```

---

## 8. 작업 단계 (L1~L4)

| 단계 | 방식 | 대상 |
|---|---|---|
| L2 빈칸 | AI가 뼈대, 핵심 줄은 사람이 채움 | 윗면 판정, 전투 4단계, SkillData/SkillInstance, Decider |
| L3 리뷰 | AI가 작성, 사람이 설명할 수 있어야 통과 | 그 외 게임 로직 |
| L4 위임 | AI가 전부, 사람은 결과 확인 | 에디터 세팅, UI 연결, 에셋 생성 |

L2 대상은 AI가 완성 코드를 쓰지 않고 빈칸(`/* TODO: ___ */`)으로 남긴다.
