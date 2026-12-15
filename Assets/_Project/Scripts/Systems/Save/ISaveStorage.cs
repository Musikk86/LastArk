namespace LastArk.Systems.Save
{
    /// <summary>
    /// 저장 데이터를 실제로 어디에 두는지 담당한다.
    /// 지금은 로컬 파일(LocalFileStorage), 나중에 클라우드 구현으로 교체할 수 있다.
    /// </summary>
    public interface ISaveStorage
    {
        bool TryRead(string key, out string content);

        bool TryReadBackup(string key, out string content);

        /// <summary>
        /// 내용을 안전하게 기록한다(쓰는 도중 꺼져도 기존 파일이 깨지지 않도록).
        /// rotateBackup이 true면 기존 본 파일을 백업으로 옮기고, false면 기존 백업을 그대로 둔다.
        /// </summary>
        void Write(string key, string content, bool rotateBackup);

        /// <summary>읽을 수 없는 본 파일을 지우지 않고 별도 이름으로 보관한다(수동 복구용).</summary>
        void PreserveCorrupt(string key);

        void Delete(string key);
    }
}
