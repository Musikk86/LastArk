using System;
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

        public TestGameData()
        {
            Database = ScriptableObject.CreateInstance<GameDatabase>();
            Database.EditorSetDefinitions(MvpDataSet.CreateAll());
            Balance = ScriptableObject.CreateInstance<BalanceConfig>();
        }

        public void Dispose()
        {
            foreach (var definition in Database.Definitions)
            {
                Object.DestroyImmediate(definition);
            }

            Object.DestroyImmediate(Database);
            Object.DestroyImmediate(Balance);
        }
    }
}
