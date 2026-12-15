using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 밸런스 수치 모음. 코드에 숫자를 직접 쓰지 않고 여기서 관리한다.
    /// 값을 바꾸면 Docs/BALANCE.md도 함께 갱신한다.
    /// </summary>
    [CreateAssetMenu(fileName = "BalanceConfig", menuName = "LastArk/Balance Config")]
    public sealed class BalanceConfig : ScriptableObject
    {
        [Header("영웅 보유 한도 (= 거점 수용 인원)")]
        [Tooltip("거점 Lv1부터 순서대로. 기본값: 10, 20, 40, 70, 100, 150, 200")]
        [SerializeField] private int[] heroCapByBaseLevel = { 10, 20, 40, 70, 100, 150, 200 };

        [Tooltip("테스트용 덮어쓰기. 0이면 사용하지 않는다.")]
        [SerializeField] private int heroCapOverride;

        [Header("오프라인")]
        [Tooltip("오프라인 보상 최대 시간")]
        [SerializeField] private float offlineMaxHours = 12f;

        [Header("행동 기록")]
        [Tooltip("영웅별로 보관할 일반 기록 최대 개수 (중요 기록은 제외)")]
        [SerializeField] private int logMaxEntriesPerHero = 100;

        public float OfflineMaxHours => offlineMaxHours;
        public int LogMaxEntriesPerHero => logMaxEntriesPerHero;

        /// <summary>거점 레벨에 따른 영웅 보유 한도.</summary>
        public int GetHeroCap(int baseLevel)
        {
            if (heroCapOverride > 0)
            {
                return heroCapOverride;
            }

            if (heroCapByBaseLevel == null || heroCapByBaseLevel.Length == 0)
            {
                return 0;
            }

            var index = Mathf.Clamp(baseLevel - 1, 0, heroCapByBaseLevel.Length - 1);
            return heroCapByBaseLevel[index];
        }

        /// <summary>테스트 코드 전용: 덮어쓰기 값을 설정한다.</summary>
        public void SetHeroCapOverrideForTests(int value)
        {
            heroCapOverride = value;
        }
    }
}
