using System.Collections.Generic;
using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 출신(이전 직업): 농부, 광부, 기사 등. 태생 등급과 초기 능력치 분배를 결정한다.
    /// </summary>
    [CreateAssetMenu(fileName = "Origin", menuName = "LastArk/Definitions/Origin (출신)")]
    public sealed class OriginDef : DefinitionBase
    {
        [Tooltip("태생 등급 (1~5성)")]
        [Range(1, 5)]
        [SerializeField] private int birthStar = 1;

        [Tooltip("초기 능력치 분배 비중")]
        [SerializeField] private StatWeights statWeights = new StatWeights();

        [Tooltip("소환 직후 직업. 비워 두면 무직(job_none)")]
        [SerializeField] private string startingJobId;

        [Tooltip("희망 직업 후보 (JobDef id). 이 중 1~2개가 희망 직업이 된다")]
        [SerializeField] private List<string> preferredJobIds = new List<string>();

        public int BirthStar => birthStar;
        public StatWeights StatWeights => statWeights;
        public string StartingJobId => startingJobId;
        public IReadOnlyList<string> PreferredJobIds => preferredJobIds;

#if UNITY_EDITOR
        public void EditorSetup(int star, StatWeights weights, string startJob, params string[] preferredJobs)
        {
            birthStar = star;
            statWeights = weights;
            startingJobId = startJob;
            preferredJobIds = new List<string>(preferredJobs);
        }
#endif
    }
}
