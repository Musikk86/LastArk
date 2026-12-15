namespace LastArk.Systems.Save
{
    public enum LoadResult
    {
        /// <summary>저장 파일이 없거나 모두 손상되어 새 게임을 시작했다.</summary>
        NewGame,

        /// <summary>정상적으로 불러왔다.</summary>
        Loaded,

        /// <summary>본 파일이 손상되어 백업에서 복구했다.</summary>
        RecoveredFromBackup
    }
}
