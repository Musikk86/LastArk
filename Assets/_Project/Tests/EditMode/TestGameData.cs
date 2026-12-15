using System;
using System.Collections.Generic;
using LastArk.Data.Definitions;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LastArk.Tests
{
    /// <summary>테스트용: MVP 데이터를 파일 없이 메모리에 만든다. 사용 후 Dispose로 정리.</summary>
    public sealed class TestGameData : IDisposable
    {
        public GameDatabase Database { get; }
        public BalanceConfig Balance { get; }

        // 테스트가 데이터베이스 목록을 바꿔도 처음 만든 것은 모두 정리하도록 따로 기억한다
        private readonly List<DefinitionBase> created;

        public TestGameData()
        {
            created = MvpDataSet.CreateAll();
            Database = ScriptableObject.CreateInstance<GameDatabase>();
            Database.EditorSetDefinitions(created);
            Balance = ScriptableObject.CreateInstance<BalanceConfig>();
        }

        public void Dispose()
        {
            foreach (var definition in created)
            {
                Object.DestroyImmediate(definition);
            }

            Object.DestroyImmediate(Database);
            Object.DestroyImmediate(Balance);
        }
    }
}
