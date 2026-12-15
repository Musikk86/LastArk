using System;

namespace LastArk.Data.Runtime
{
    /// <summary>
    /// 저장 파일의 최상위 구조. 필드 구성은 Docs/DATA_SCHEMA.md를 따른다.
    /// 필드 이름을 바꾸거나 지울 때는 CurrentVersion을 올리고 SaveMigrations에 변환 코드를 추가한다.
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

        public static SaveData CreateNew(long nowUtc)
        {
            var data = new SaveData();
            data.player.createdAtUtc = nowUtc;
            data.savedAtUtc = nowUtc;
            return data;
        }
    }
}
