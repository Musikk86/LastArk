using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Save
{
    /// <summary>새 게임을 시작할 때 한 번만 적용하는 초기값 (시작 자원 등).</summary>
    public static class NewGameSetup
    {
        public static void Apply(SaveData save, BalanceConfig balance)
        {
            save.player.AddResource(ResourceIds.SummonStone, balance.StartingSummonStones);
            save.player.AddResource(ResourceIds.Gold, balance.StartingGold);
        }
    }
}
