namespace LastArk.Systems.Combat
{
    /// <summary>UnitBrain이 고른 이번 틱의 행동.</summary>
    public readonly struct BattleAction
    {
        public readonly BattleActionType Type;
        public readonly BattleUnit Target;

        /// <summary>이동할 때 대상과 유지할 거리 (사거리).</summary>
        public readonly float Range;

        public BattleAction(BattleActionType type, BattleUnit target, float range = 0f)
        {
            Type = type;
            Target = target;
            Range = range;
        }

        public static BattleAction Idle => new BattleAction(BattleActionType.None, null);
    }
}
