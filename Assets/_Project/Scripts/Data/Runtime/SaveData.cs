using System;
using System.Collections.Generic;

namespace LastArk.Data.Runtime
{
    /// <summary>
    /// 저장 파일의 최상위 구조. 필드 구성은 Docs/DATA_SCHEMA.md를 따른다.
    /// 필드 이름을 바꾸거나 지울 때는 CurrentVersion을 올리고 SaveMigrations에 변환 코드를 추가한다.
    /// (새 필드를 "추가"만 할 때는 옛 저장 파일에 없으면 기본값이 들어가므로 버전을 올리지 않아도 된다.)
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;

        /// <summary>마지막 저장 시각 (UTC Unix 초). 오프라인 시간 계산의 기준.</summary>
        public long savedAtUtc;

        public PlayerData player = new PlayerData();
        public BaseData baseData = new BaseData();

        /// <summary>보유 중인(살아 있는) 영웅.</summary>
        public List<HeroData> heroes = new List<HeroData>();

        /// <summary>명예의 전당: 은퇴한 영웅 기록.</summary>
        public List<HallOfFameEntry> hallOfFame = new List<HallOfFameEntry>();

        /// <summary>추모관: 영구 사망한 영웅 기록.</summary>
        public List<MemorialEntry> memorial = new List<MemorialEntry>();

        /// <summary>한 번이라도 클리어한 단계 (StageDef id). C7: 여기 있는 위험 단계는 영구 사망 없음.</summary>
        public List<string> clearedStageIds = new List<string>();

        public static SaveData CreateNew(long nowUtc)
        {
            var data = new SaveData();
            data.player.createdAtUtc = nowUtc;
            data.savedAtUtc = nowUtc;
            return data;
        }
    }
}
