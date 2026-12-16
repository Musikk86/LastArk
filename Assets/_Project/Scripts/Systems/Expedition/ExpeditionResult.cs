using LastArk.Data.Definitions;
using LastArk.Systems.Survival;

namespace LastArk.Systems.Expedition
{
    /// <summary>출정 하나가 끝난 결과 (결과 화면용).</summary>
    public sealed class ExpeditionResult
    {
        public StageDef Stage;

        /// <summary>이번 승리로 처음 클리어했는가 (위험 단계라면 이제부터 안전).</summary>
        public bool FirstClear;

        /// <summary>영웅별 무사·부상·사망.</summary>
        public SurvivalReport Survival;
    }
}
