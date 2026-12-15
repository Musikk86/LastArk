using LastArk.Systems.Combat;

namespace LastArk.Systems.Survival
{
    /// <summary>
    /// 영구 사망·부상 규칙 (C6·C7). 순수 함수라 테스트하기 쉽다.
    /// </summary>
    public static class SurvivalRules
    {
        /// <summary>
        /// C7: 위험 단계를 아직 한 번도 클리어하지 못했을 때만 영구 사망이 있다.
        /// 한 번 클리어한 단계는 안전 (반복 사냥·방치 가능).
        /// </summary>
        public static bool IsLethal(bool stageIsDangerous, bool stageFirstCleared)
        {
            return stageIsDangerous && !stageFirstCleared;
        }

        /// <summary>
        /// 전투가 끝난 시점의 유닛 상태로 영웅의 결과를 정한다.
        /// - 서 있음 → 무사
        /// - 구조됨 → 위험: 중상 / 안전: 경상
        /// - 쓰러진 채 승리 → 위험: 중상 (승리 후 수습) / 안전: 경상
        /// - 쓰러진 채 전멸·시간 초과·후퇴 → 위험: 영구 사망 (C6) / 안전: 경상
        /// - 구조 시간 초과로 이미 사망 → 영구 사망
        /// </summary>
        public static HeroFate DecideFate(BattleUnit unit, BattleOutcome outcome, bool lethal)
        {
            switch (unit.State)
            {
                case UnitState.Active:
                    return HeroFate.Unharmed;
                case UnitState.Dead:
                    return lethal ? HeroFate.Died : HeroFate.LightInjury;
                case UnitState.Rescued:
                    return lethal ? HeroFate.HeavyInjury : HeroFate.LightInjury;
                default: // Downed
                    if (!lethal)
                    {
                        return HeroFate.LightInjury;
                    }

                    return outcome == BattleOutcome.Victory ? HeroFate.HeavyInjury : HeroFate.Died;
            }
        }
    }
}
