using System.Collections.Generic;
using LastArk.Systems.Heroes;

namespace LastArk.Systems.Expedition
{
    /// <summary>결과 화면용: 영웅 한 명이 받은 경험치와 레벨 변화.</summary>
    public sealed class HeroExpGain
    {
        public string HeroId;
        public string Name;
        public long Exp;
        public int LevelBefore;
        public int LevelAfter;

        /// <summary>최대 레벨이라 경험치를 더 쌓지 못함 (승급 필요, Phase 5).</summary>
        public bool AtMaxLevel;

        public bool LeveledUp => LevelAfter > LevelBefore;

        /// <summary>무직 영웅이 이번 전투로 쌓은 직업 적성 (없으면 빈 목록).</summary>
        public List<AptitudeGain> Aptitude = new List<AptitudeGain>();

        /// <summary>이번 전투로 새로 발견한 재능 (TalentDef id).</summary>
        public List<string> DiscoveredTalentIds = new List<string>();
    }
}
