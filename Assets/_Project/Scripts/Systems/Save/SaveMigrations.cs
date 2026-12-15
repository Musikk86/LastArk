using System.Collections.Generic;

namespace LastArk.Systems.Save
{
    /// <summary>
    /// 게임에서 사용하는 모든 저장 변환 규칙 목록.
    /// SaveData.CurrentVersion을 올릴 때마다 여기에 변환을 하나씩 추가한다.
    /// </summary>
    public static class SaveMigrations
    {
        public static IReadOnlyList<ISaveMigration> All { get; } = new ISaveMigration[]
        {
            // 아직 없음 (현재 버전 1)
        };
    }
}
