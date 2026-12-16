using LastArk.Data.Definitions;
using LastArk.Systems.Combat;

namespace LastArk.Systems.Expedition
{
    /// <summary>
    /// 진행 중인 출정 하나. 거점 화면에서 만들어 GameContext.ActiveBattle에 넣으면
    /// 전투 화면(Battle Scene)이 꺼내 진행하고, 끝나면 ExpeditionService.Finish로 결과를 반영한다.
    /// </summary>
    public sealed class BattleSession
    {
        public BattleSession(StageDef stage, BattleSimulator battle)
        {
            Stage = stage;
            Battle = battle;
        }

        public StageDef Stage { get; }
        public BattleSimulator Battle { get; }

        /// <summary>Finish가 끝나면 채워진다 (두 번 반영되지 않게).</summary>
        public ExpeditionResult Result { get; internal set; }

        public bool IsResolved => Result != null;
    }
}
