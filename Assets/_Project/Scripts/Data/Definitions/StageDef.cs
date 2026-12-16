using System.Collections.Generic;
using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 던전 단계 하나. 출전 인원, 위험 여부, 등장 몬스터를 정한다.
    /// 위험 단계(dangerous)는 최초 클리어 전까지 영구 사망이 있다 (C7).
    /// 해금: 1번 단계는 처음부터, 그 뒤는 바로 앞 번호 단계를 클리어하면 열린다 (ExpeditionService.IsUnlocked).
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

        [Tooltip("임무 유형: 섬멸전 / 보스 토벌전")]
        [SerializeField] private MissionType missionType = MissionType.Annihilation;

        [Header("몬스터 강화 배율 (보스에는 적용하지 않음)")]
        [Min(0.1f)] [SerializeField] private float monsterHpMultiplier = 1f;
        [Min(0.1f)] [SerializeField] private float monsterAttackMultiplier = 1f;

        [Header("보상 (Phase 4) — 지급 규칙은 ExpeditionService.GiveRewards")]
        [Tooltip("승리할 때마다 출전 영웅 한 명당 경험치 (전사자 제외)")]
        [Min(0)] [SerializeField] private int expReward = 50;

        [Tooltip("승리할 때마다 받는 골드")]
        [Min(0)] [SerializeField] private int goldReward = 20;

        [Tooltip("최초 클리어 추가 골드")]
        [Min(0)] [SerializeField] private int firstClearGold = 50;

        [Tooltip("최초 클리어 소환석 (일반 2~3, 보스 5)")]
        [Min(0)] [SerializeField] private int firstClearSummonStones = 2;

        [Header("승급석 (Phase 5 2단계) — 보스 단계에만")]
        [Tooltip("최초 클리어 승급석")]
        [Min(0)] [SerializeField] private int firstClearAscensionStones;

        [Tooltip("반복 클리어에서 승급석 1개가 나올 확률")]
        [Range(0f, 1f)] [SerializeField] private float repeatAscensionStoneChance;

        public int FirstClearAscensionStones => firstClearAscensionStones;
        public float RepeatAscensionStoneChance => repeatAscensionStoneChance;

        public int StageNumber => stageNumber;
        public bool Dangerous => dangerous;
        public int PartySize => partySize;
        public IReadOnlyList<string> MonsterIds => monsterIds;
        public MissionType MissionType => missionType;
        public float MonsterHpMultiplier => monsterHpMultiplier;
        public float MonsterAttackMultiplier => monsterAttackMultiplier;
        public int ExpReward => expReward;
        public int GoldReward => goldReward;
        public int FirstClearGold => firstClearGold;
        public int FirstClearSummonStones => firstClearSummonStones;

#if UNITY_EDITOR
        public void EditorSetup(int number, bool isDangerous, int size, params string[] monsters)
        {
            stageNumber = number;
            dangerous = isDangerous;
            partySize = size;
            monsterIds = new List<string>(monsters);
        }

        public void EditorSetMission(MissionType type, float hpMultiplier, float attackMultiplier)
        {
            missionType = type;
            monsterHpMultiplier = hpMultiplier;
            monsterAttackMultiplier = attackMultiplier;
        }

        public void EditorSetRewards(int exp, int gold, int firstGold, int firstStones)
        {
            expReward = exp;
            goldReward = gold;
            firstClearGold = firstGold;
            firstClearSummonStones = firstStones;
        }

        public void EditorSetAscensionStones(int firstClear, float repeatChance)
        {
            firstClearAscensionStones = firstClear;
            repeatAscensionStoneChance = repeatChance;
        }
#endif
    }
}
