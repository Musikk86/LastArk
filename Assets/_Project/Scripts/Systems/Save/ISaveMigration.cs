using Newtonsoft.Json.Linq;

namespace LastArk.Systems.Save
{
    /// <summary>
    /// 오래된 저장 파일을 새 형식으로 바꾸는 변환 규칙.
    /// 예) 버전 1 → 2에서 필드 이름이 바뀌면, FromVersion = 1인 변환을 만들어 이름을 옮긴다.
    /// </summary>
    public interface ISaveMigration
    {
        /// <summary>이 변환이 적용되는 저장 버전. 적용 후 버전은 FromVersion + 1이 된다.</summary>
        int FromVersion { get; }

        void Apply(JObject root);
    }
}
