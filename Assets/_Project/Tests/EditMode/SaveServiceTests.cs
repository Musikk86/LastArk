using System.IO;
using LastArk.Data.Runtime;
using LastArk.Systems.Save;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastArk.Tests
{
    public sealed class SaveServiceTests
    {
        private const long Now = 1_800_000_000;

        private MemorySaveStorage storage;
        private FakeClock clock;

        [SetUp]
        public void SetUp()
        {
            storage = new MemorySaveStorage();
            clock = new FakeClock(Now);
        }

        [Test]
        public void Load_WhenNoSaveExists_StartsNewGame()
        {
            var service = new SaveService(storage, clock);

            var result = service.Load(out var data);

            Assert.AreEqual(LoadResult.NewGame, result);
            Assert.AreEqual(SaveData.CurrentVersion, data.version);
            Assert.AreEqual(Now, data.player.createdAtUtc);
            Assert.AreEqual(1, data.baseData.baseLevel);
        }

        [Test]
        public void SaveThenLoad_KeepsAllValues()
        {
            var service = new SaveService(storage, clock);
            service.Load(out var data);
            data.player.bootCount = 7;
            data.player.AddResource("gold", 150);
            data.baseData.baseLevel = 2;
            clock.UtcNowSeconds = Now + 60;
            service.Save(data);

            var result = new SaveService(storage, clock).Load(out var loaded);

            Assert.AreEqual(LoadResult.Loaded, result);
            Assert.AreEqual(7, loaded.player.bootCount);
            Assert.AreEqual(150, loaded.player.GetResource("gold"));
            Assert.AreEqual(2, loaded.baseData.baseLevel);
            Assert.AreEqual(Now + 60, loaded.savedAtUtc);
        }

        [Test]
        public void Load_WhenMainFileCorrupt_RecoversFromBackupAndKeepsIt()
        {
            var service = new SaveService(storage, clock);
            service.Load(out var data);
            data.player.bootCount = 1;
            service.Save(data); // 본 파일 = 1
            data.player.bootCount = 2;
            service.Save(data); // 본 파일 = 2, 백업 = 1

            storage.Main[SaveService.MainKey] = "{ 손상된 내용";
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("읽기 실패"));
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("손상"));

            var recovering = new SaveService(storage, clock);
            var result = recovering.Load(out var recovered);

            Assert.AreEqual(LoadResult.RecoveredFromBackup, result);
            Assert.AreEqual(1, recovered.player.bootCount);
            Assert.AreEqual(1, storage.Preserved.Count, "손상 파일은 지우지 않고 보관해야 한다");

            // 복구 후 저장해도 정상 백업이 손상 파일로 덮어써지면 안 된다.
            recovered.player.bootCount = 3;
            recovering.Save(recovered);
            StringAssert.Contains("\"bootCount\": 1", storage.Backup[SaveService.MainKey]);
            StringAssert.Contains("\"bootCount\": 3", storage.Main[SaveService.MainKey]);
        }

        [Test]
        public void Load_WhenEverythingCorrupt_StartsNewGame()
        {
            storage.Main[SaveService.MainKey] = "not json";
            storage.Backup[SaveService.MainKey] = "not json either";

            var result = new SaveService(storage, clock).Load(out var data);

            Assert.AreEqual(LoadResult.NewGame, result);
            Assert.IsNotNull(data.player);
        }

        [Test]
        public void Load_OldVersion_AppliesMigration()
        {
            storage.Main[SaveService.MainKey] =
                "{ \"version\": 0, \"player\": { \"playerName\": \"옛이름\" }, \"baseData\": { \"baseLevel\": 1 } }";
            var service = new SaveService(storage, clock, new ISaveMigration[] { new RenamePlayerNameMigration() });

            var result = service.Load(out var data);

            Assert.AreEqual(LoadResult.Loaded, result);
            Assert.AreEqual("옛이름", data.player.name);
            Assert.AreEqual(SaveData.CurrentVersion, data.version);
        }

        [Test]
        public void LocalFileStorage_WritesAtomicallyAndRotatesBackup()
        {
            var folder = Path.Combine(Path.GetTempPath(), "LastArkTests_" + System.Guid.NewGuid().ToString("N"));
            try
            {
                var files = new LocalFileStorage(folder);
                files.Write("save", "first", rotateBackup: true);
                files.Write("save", "second", rotateBackup: true);

                Assert.IsTrue(files.TryRead("save", out var main));
                Assert.IsTrue(files.TryReadBackup("save", out var backup));
                Assert.AreEqual("second", main);
                Assert.AreEqual("first", backup);
                Assert.IsFalse(File.Exists(Path.Combine(folder, "save.tmp")), "임시 파일이 남으면 안 된다");

                files.Write("save", "third", rotateBackup: false);
                files.TryReadBackup("save", out backup);
                Assert.AreEqual("first", backup, "rotateBackup=false면 기존 백업 유지");
            }
            finally
            {
                if (Directory.Exists(folder))
                {
                    Directory.Delete(folder, true);
                }
            }
        }

        /// <summary>테스트용 변환: 버전 0의 "playerName"을 버전 1의 "name"으로 옮긴다.</summary>
        private sealed class RenamePlayerNameMigration : ISaveMigration
        {
            public int FromVersion => 0;

            public void Apply(JObject root)
            {
                var player = (JObject)root["player"];
                player["name"] = player["playerName"];
                player.Remove("playerName");
            }
        }
    }
}
