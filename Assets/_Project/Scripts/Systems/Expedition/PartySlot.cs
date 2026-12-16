using LastArk.Systems.Combat;

namespace LastArk.Systems.Expedition
{
    /// <summary>파티 편성 한 칸: 어느 영웅을 전열/후열 중 어디에 세우는가.</summary>
    public sealed class PartySlot
    {
        public string HeroId;
        public BattleRow Row;

        public PartySlot(string heroId, BattleRow row)
        {
            HeroId = heroId;
            Row = row;
        }
    }
}
