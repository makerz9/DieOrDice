// ============================================================
// 파일명   : DiceNetTestInput.cs
// 역할     : 테스트용으로 Q를 누르면 전개도를 접고 E를 누르면 편다
// 소속     : Dice (주사위 시스템, 테스트용)
// 받는 것  : 키보드 Q / E
// 주는 것  : DiceNetFolder.Fold(), Unfold() 호출
// 의존     : DiceNetFolder, Input System
// 작성     : AI (L3) / 검토: 미완료
// ============================================================
using UnityEngine;
using UnityEngine.InputSystem;

public class DiceNetTestInput : MonoBehaviour
{
    #region 인스펙터 설정
    [SerializeField] private DiceNetFolder _folder;
    #endregion

    #region 유니티 생명주기
    private void Update()
    {
        ReadKeys();
    }
    #endregion

    #region 기능: 키 입력
    /// <summary>
    /// 이번 프레임에 Q나 E가 눌렸으면 접기/펴기를 요청한다.
    /// </summary>
    private void ReadKeys()
    {
        // 왜: 프로젝트 입력 설정이 Input System 전용이라 예전 Input.GetKeyDown은 에러가 남
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        // 왜: 변형 중 입력 막기는 DiceNetFolder가 직접 하므로 여기서는 요청만 보냄
        if (keyboard.qKey.wasPressedThisFrame)
            _folder.Fold();
        else if (keyboard.eKey.wasPressedThisFrame)
            _folder.Unfold();
    }
    #endregion
}
