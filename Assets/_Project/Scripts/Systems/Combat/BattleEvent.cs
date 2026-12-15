namespace LastArk.Systems.Combat
{
    /// <summary>
    /// 전투 중 일어난 일 하나. 전투 화면이 피해 숫자·효과를 그릴 때, 행동 기록을 남길 때 쓴다.
    /// 할당을 줄이려고 구조체(struct)로 만든다.
    /// </summary>
    public readonly struct BattleEvent
    {
        public readonly float Time;
        public readonly BattleEventType Type;
        public readonly int Source;   // BattleUnit.Index (없으면 -1)
        public readonly int Target;   // BattleUnit.Index (없으면 -1)
        public readonly int Amount;
        public readonly bool Critical;

        public BattleEvent(float time, BattleEventType type, int source, int target, int amount = 0,
            bool critical = false)
        {
            Time = time;
            Type = type;
            Source = source;
            Target = target;
            Amount = amount;
            Critical = critical;
        }
    }
}
