using System.Collections.Generic;
using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 게임의 모든 정의 데이터를 한곳에 모은 목록.
    /// 코드에서는 id(문자열)로 원하는 정의를 찾는다: database.Get&lt;JobDef&gt;("job_swordsman")
    /// </summary>
    [CreateAssetMenu(fileName = "GameDatabase", menuName = "LastArk/Game Database")]
    public sealed class GameDatabase : ScriptableObject
    {
        [Tooltip("직업, 재능, 몬스터 등 모든 정의 데이터 에셋을 여기에 넣는다.")]
        [SerializeField] private List<DefinitionBase> definitions = new List<DefinitionBase>();

        private Dictionary<string, DefinitionBase> lookup;

        public IReadOnlyList<DefinitionBase> Definitions => definitions;

        public bool TryGet<T>(string id, out T definition) where T : DefinitionBase
        {
            BuildLookupIfNeeded();
            if (id != null && lookup.TryGetValue(id, out var found) && found is T typed)
            {
                definition = typed;
                return true;
            }

            definition = null;
            return false;
        }

        /// <summary>특정 종류의 정의를 모두 모은다. 예) GetAll&lt;OriginDef&gt;() = 모든 출신</summary>
        public List<T> GetAll<T>() where T : DefinitionBase
        {
            var result = new List<T>();
            foreach (var definition in definitions)
            {
                if (definition is T typed)
                {
                    result.Add(typed);
                }
            }

            return result;
        }

#if UNITY_EDITOR
        /// <summary>에디터 도구·테스트 전용: 정의 목록을 통째로 교체한다.</summary>
        public void EditorSetDefinitions(IEnumerable<DefinitionBase> newDefinitions)
        {
            definitions = new List<DefinitionBase>(newDefinitions);
            lookup = null;
        }
#endif

        public T Get<T>(string id) where T : DefinitionBase
        {
            if (TryGet<T>(id, out var definition))
            {
                return definition;
            }

            Debug.LogError($"[GameDatabase] '{id}' ({typeof(T).Name})을(를) 찾을 수 없습니다.");
            return null;
        }

        private void BuildLookupIfNeeded()
        {
            if (lookup != null)
            {
                return;
            }

            lookup = new Dictionary<string, DefinitionBase>();
            foreach (var definition in definitions)
            {
                if (definition == null || string.IsNullOrEmpty(definition.Id))
                {
                    continue;
                }

                if (lookup.ContainsKey(definition.Id))
                {
                    Debug.LogError($"[GameDatabase] id 중복: '{definition.Id}'");
                    continue;
                }

                lookup.Add(definition.Id, definition);
            }
        }

        // Inspector에서 목록을 바꾸면 다시 만든다.
        private void OnValidate()
        {
            lookup = null;
        }
    }
}
