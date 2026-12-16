using System.Collections.Generic;
using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 던전 단계 하나. 출전 인원, 위험 여부, 등장 몬스터를 정한다.
    /// 위험 단계(dangerous)는 최초 클리어 전까지 영구 사망이 있다 (C7). 보상·해금 조건은 Phase 4.
    /// </summary>
    [CreateAssetMenu(fileName = "Stage", menuName = "LastArk/Definitions/Stage (단계)")]
    public sealed class StageDef : DefinitionBase
    {
        [Tooltip("화면에 보이는 단계 번호 (목록 정렬에도 사용)")]
        [Min(1)] [SerializeField] private int stageNumber = 1;

        [Tooltip("위험 단계: 최초 클리어 전 도전에서 구조하지 못한 영웅은 영구 사망")]
        [SerializeField] private bool dangerous;

        [Tooltip("최대 출전 인원 (C3: 1~10단계 5명)")]
        [Min(1)] [SerializeField] private int partySize = 5;

        [Tooltip("등장 몬스터 (MonsterDef id). 같은 id를 여러 번 넣으면 여러 마리")]
        [SerializeField] private List<string> monsterIds = new List<string>();

        public int StageNumber => stageNumber;
        public bool Dangerous => dangerous;
        public int PartySize => partySize;
        public IReadOnlyList<string> MonsterIds => monsterIds;

#if UNITY_EDITOR
        public void EditorSetup(int number, bool isDangerous, int size, params string[] monsters)
        {
            stageNumber = number;
            dangerous = isDangerous;
            partySize = size;
            monsterIds = new List<string>(monsters);
        }
#endif
    }
}
