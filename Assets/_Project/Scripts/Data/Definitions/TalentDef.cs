using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 재능·특성. 소환 시에는 숨겨져 있고 훈련·전투 등으로 발견된다.
    /// 실제 효과와 발견 조건은 Phase 5(성장)에서 추가한다.
    /// </summary>
    [CreateAssetMenu(fileName = "Talent", menuName = "LastArk/Definitions/Talent (재능)")]
    public sealed class TalentDef : DefinitionBase
    {
        [Tooltip("긍정적인 재능이면 체크, 부정적인 특성이면 해제")]
        [SerializeField] private bool isPositive = true;

        [Tooltip("생성 확률 비중 (클수록 자주 나온다)")]
        [Min(0f)]
        [SerializeField] private float weight = 1f;

        public bool IsPositive => isPositive;
        public float Weight => weight;

#if UNITY_EDITOR
        public void EditorSetup(bool positive, float newWeight)
        {
            isPositive = positive;
            weight = newWeight;
        }
#endif
    }
}
