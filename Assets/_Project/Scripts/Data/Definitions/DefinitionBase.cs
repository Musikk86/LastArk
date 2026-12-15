using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 모든 정의 데이터(직업, 재능, 몬스터 …)의 공통 부모.
    /// id는 "job_swordsman"처럼 {종류}_{영문 이름} 규칙을 따른다 (Docs/DATA_SCHEMA.md).
    /// </summary>
    public abstract class DefinitionBase : ScriptableObject
    {
        [Tooltip("고유 키. 저장 파일에 이 값이 기록되므로 한번 정하면 바꾸지 않는다.")]
        [SerializeField] private string id;

        public string Id => id;
    }
}
