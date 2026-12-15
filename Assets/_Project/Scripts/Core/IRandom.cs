namespace LastArk.Core
{
    /// <summary>
    /// 게임 전체에서 사용하는 난수 공급자.
    /// 테스트에서는 시드를 고정한 구현을 넣어 결과를 재현할 수 있다.
    /// </summary>
    public interface IRandom
    {
        /// <summary>min 이상 max 미만의 정수.</summary>
        int Range(int minInclusive, int maxExclusive);

        /// <summary>0 이상 1 미만의 실수.</summary>
        float Value01();
    }
}
