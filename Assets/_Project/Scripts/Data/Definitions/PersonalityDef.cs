using System.Collections.Generic;
using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 성격. 자율 행동(Phase 7)과 전투 성향, 충성도 변화(C2)에 영향을 준다.
    /// 서로 반대되는 성격(성실함 ↔ 게으름)은 함께 생성되지 않는다.
    /// </summary>
    [CreateAssetMenu(fileName = "Personality", menuName = "LastArk/Definitions/Personality (성격)")]
    public sealed class PersonalityDef : DefinitionBase
    {
        [Tooltip("생성 확률 비중 (클수록 자주 나온다)")]
        [Min(0f)]
        [SerializeField] private float weight = 1f;

        [Tooltip("함께 가질 수 없는 성격 (PersonalityDef id)")]
        [SerializeField] private List<string> exclusiveWithIds = new List<string>();

        public float Weight => weight;
        public IReadOnlyList<string> ExclusiveWithIds => exclusiveWithIds;

#if UNITY_EDITOR
        public void EditorSetup(float newWeight, params string[] exclusiveWith)
        {
            weight = newWeight;
            exclusiveWithIds = new List<string>(exclusiveWith);
        }
#endif
    }
}
