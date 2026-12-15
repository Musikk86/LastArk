namespace LastArk.Systems.Combat
{
    /// <summary>전투 하나에 적용되는 규칙.</summary>
    public sealed class BattleRules
    {
        /// <summary>
        /// 위험 전투 여부 = 영구 사망이 일어날 수 있는가.
        /// C7: 위험 단계의 최초 클리어 전 도전일 때만 true (SurvivalRules.IsLethal).
        /// </summary>
        public bool Lethal;

        public static BattleRules Safe => new BattleRules { Lethal = false };
        public static BattleRules Dangerous => new BattleRules { Lethal = true };
    }
}
