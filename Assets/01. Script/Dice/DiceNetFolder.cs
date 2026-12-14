// ============================================================
// 파일명   : DiceNetFolder.cs
// 역할     : 전개도의 경첩들을 0.5초 동안 함께 돌려서 큐브로 접거나 다시 편다
// 소속     : Dice (주사위 시스템)
// 받는 것  : Fold(), Unfold() 호출
// 주는 것  : IsAnimating (변형 중인지)
// 의존     : 자식들의 DiceFaceHinge
// 작성     : AI (L3) / 검토: 미완료
// ============================================================
using System.Collections;
using UnityEngine;

public class DiceNetFolder : MonoBehaviour
{
    #region 인스펙터 설정
    [SerializeField] private float _duration = 0.5f;
    #endregion

    #region 내부 상태
    private DiceFaceHinge[] _hinges;
    private bool _isAnimating;
    private bool _isFolded;
    #endregion

    #region 유니티 생명주기
    private void Awake()
    {
        CacheHinges();
    }
    #endregion

    #region 공개 함수
    /// <summary>
    /// 변형 중이면 true. 이 동안에는 Fold/Unfold 요청을 무시한다.
    /// </summary>
    public bool IsAnimating => _isAnimating;

    /// <summary>
    /// 전개도를 큐브로 접는다. 이미 접혔거나 변형 중이면 무시한다.
    /// </summary>
    public void Fold()
    {
        if (_isAnimating || _isFolded)
            return;
        _isFolded = true;
        StartCoroutine(AnimateFold(0f, 1f));
    }

    /// <summary>
    /// 큐브를 전개도로 편다. 이미 펴졌거나 변형 중이면 무시한다.
    /// </summary>
    public void Unfold()
    {
        if (_isAnimating || !_isFolded)
            return;
        _isFolded = false;
        StartCoroutine(AnimateFold(1f, 0f));
    }
    #endregion

    #region 기능: 경첩 찾기
    /// <summary>
    /// 자식에 있는 경첩을 전부 찾아 저장한다.
    /// </summary>
    private void CacheHinges()
    {
        // [학습] GetComponentsInChildren<T>(): 나와 모든 자식(손자 포함)에서 T 컴포넌트를 전부 찾아 배열로 줌
        // 왜: 경첩을 인스펙터에 하나씩 연결하지 않아도 되게. Awake에서 한 번만 찾음
        _hinges = GetComponentsInChildren<DiceFaceHinge>();
    }
    #endregion

    #region 기능: 접기 애니메이션
    /// <summary>
    /// _duration 동안 접힘 정도를 from에서 to로 바꾼다. (0 = 펴짐, 1 = 접힘)
    /// </summary>
    private IEnumerator AnimateFold(float from, float to)
    {
        _isAnimating = true;
        float elapsed = 0f;

        while (elapsed < _duration)
        {
            elapsed += Time.deltaTime;
            // [학습] Mathf.Clamp01: 값을 0~1 사이로 자름. 마지막 프레임에 1을 넘지 않게 하려고
            float t = Mathf.Clamp01(elapsed / _duration);
            ApplyFoldAmount(Mathf.Lerp(from, to, t));
            // [학습] yield return null: 여기서 멈췄다가 다음 프레임에 이어서 실행
            yield return null;
        }

        // 왜: 프레임 시간이 딱 안 맞아 0.98 같은 값에서 끝날 수 있어서 마지막 값을 확실히 넣음
        ApplyFoldAmount(to);
        _isAnimating = false;
    }

    /// <summary>
    /// 모든 경첩에 같은 접힘 정도를 전달한다.
    /// </summary>
    private void ApplyFoldAmount(float amount)
    {
        foreach (DiceFaceHinge hinge in _hinges)
            hinge.SetFoldAmount(amount);
    }
    #endregion
}
