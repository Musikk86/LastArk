using System;
using System.Collections.Generic;

namespace LastArk.Data.Runtime
{
    /// <summary>
    /// 영웅 한 명의 저장 데이터. 같은 이름의 영웅도 id(GUID)가 다르면 서로 다른 개체다.
    /// 필드 설명은 Docs/DATA_SCHEMA.md 참고.
    /// </summary>
    [Serializable]
    public sealed class HeroData
    {
        // 식별
        public string id;
        public string name;
        public Gender gender;
        public int age;
        public string originWorldId;  // 출신 세계 (NameTableDef id)
        public string originCountry;  // 출신 국가 (표시용 이름)
        public string originId;       // 이전 직업 (OriginDef id)
        public string jobId;          // 현재 직업 (JobDef id)

        // 등급·성장
        public int birthStar;
        public int currentStar;
        public int level = 1;
        public long exp;
        public Potential potential;

        /// <summary>정확한 잠재력이 공개되었는지. 레벨 조건 외의 공개 수단(감정 등)이 생기면 이 값을 켠다.</summary>
        public bool potentialRevealed;

        // 능력치
        public StatBlock baseStats = new StatBlock();
        public StatGrowth growthRates = new StatGrowth();
        public StatBlock trainingBonus = new StatBlock();

        // 개성
        public List<string> personalityIds = new List<string>();
        public List<TalentState> talents = new List<TalentState>();
        public List<string> desiredJobIds = new List<string>(); // 희망 직업 (C2)

        // 전직 (Phase 5)
        public FightStyle fightStyle;                                                // 무직일 때의 전투 방식
        public Dictionary<string, int> jobAptitude = new Dictionary<string, int>();  // 직업 id → 적성 점수

        // 상태
        public HeroCondition condition = new HeroCondition();
        public InjuryState injury = new InjuryState();
        public bool isAlive = true;

        // 기록
        public long summonedAtUtc;
        public long deathAtUtc;
        public string deathCause;
    }
}
