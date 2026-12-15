using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 태생 등급별 소환 확률표. MVP용(1~3성)과 정식용(1~5성)을 별도 에셋으로 둔다 (C5).
    /// 값은 확률(%)이며 합계가 100이 아니어도 비율로 계산한다.
    /// </summary>
    [CreateAssetMenu(fileName = "SummonRateTable", menuName = "LastArk/Definitions/Summon Rate Table (소환 확률)")]
    public sealed class SummonRateTable : DefinitionBase
    {
        [Tooltip("1성부터 순서대로 확률(%). 예) MVP: 55, 33, 12")]
        [SerializeField] private float[] starRates = { 55f, 33f, 12f };

        /// <summary>index 0 = 1성.</summary>
        public float[] StarRates => starRates;

#if UNITY_EDITOR
        public void EditorSetup(params float[] rates)
        {
            starRates = rates;
        }
#endif
    }
}
