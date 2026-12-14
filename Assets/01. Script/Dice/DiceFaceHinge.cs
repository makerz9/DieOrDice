// ============================================================
// 파일명   : DiceFaceHinge.cs
// 역할     : 경첩 하나를 접힘 정도(0~1)에 맞는 각도로 돌린다
// 소속     : Dice (주사위 시스템)
// 받는 것  : SetFoldAmount(0~1) 호출
// 주는 것  : 없음
// 의존     : 없음 (이 오브젝트의 Transform)
// 작성     : AI (L3) / 검토: 미완료
// ============================================================
using UnityEngine;

public class DiceFaceHinge : MonoBehaviour
{
    #region 인스펙터 설정
    // 왜: 경첩마다 접히는 방향이 달라서 다 접혔을 때 각도를 경첩이 직접 가짐
    [SerializeField] private Vector3 _foldedEuler;
    #endregion

    #region 공개 함수
    /// <summary>
    /// 접힘 정도에 맞게 경첩을 돌린다. 0 = 펴짐, 1 = 다 접힘.
    /// </summary>
    public void SetFoldAmount(float amount)
    {
        // [학습] Quaternion.Euler: 각도(x, y, z)를 Unity 회전값으로 바꿈
        // [학습] Quaternion.Slerp(a, b, t): a 회전에서 b 회전으로 t(0~1)만큼 부드럽게 이동
        Quaternion folded = Quaternion.Euler(_foldedEuler);
        transform.localRotation = Quaternion.Slerp(Quaternion.identity, folded, amount);
    }
    #endregion
}
