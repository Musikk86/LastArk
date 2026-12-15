using System;
using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Runtime;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace LastArk.Systems.Save
{
    /// <summary>
    /// 저장/불러오기 담당.
    /// 불러오기 순서: 본 파일 → (손상 시) 백업 → (모두 실패 시) 새 게임
    /// 오래된 버전의 저장은 ISaveMigration으로 변환한 뒤 읽는다.
    /// </summary>
    public sealed class SaveService
    {
        public const string MainKey = "save";

        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            // 기본값으로 채워진 목록/사전에 저장 내용이 "합쳐지지" 않고 교체되도록 한다.
            ObjectCreationHandling = ObjectCreationHandling.Replace,
            // 열거형(성별, 잠재력 등)을 숫자가 아닌 글자("Male", "SS")로 저장한다.
            // 나중에 열거형 순서가 바뀌어도 저장 파일이 깨지지 않는다.
            Converters = { new Newtonsoft.Json.Converters.StringEnumConverter() }
        };

        private readonly ISaveStorage storage;
        private readonly IClock clock;
        private readonly Dictionary<int, ISaveMigration> migrations = new Dictionary<int, ISaveMigration>();

        // 현재 본 파일이 정상인지. 정상일 때만 저장 시 백업으로 옮긴다(손상 파일이 백업을 덮어쓰지 않도록).
        private bool mainFileIsValid;

        public SaveService(ISaveStorage storage, IClock clock, IEnumerable<ISaveMigration> saveMigrations = null)
        {
            this.storage = storage;
            this.clock = clock;

            if (saveMigrations == null)
            {
                return;
            }

            foreach (var migration in saveMigrations)
            {
                migrations.Add(migration.FromVersion, migration);
            }
        }

        public LoadResult Load(out SaveData data)
        {
            mainFileIsValid = false;

            if (storage.TryRead(MainKey, out var mainJson))
            {
                if (TryParse(mainJson, out data))
                {
                    mainFileIsValid = true;
                    return LoadResult.Loaded;
                }

                Debug.LogWarning("[SaveService] 저장 파일이 손상되었습니다. 손상 파일을 보관하고 백업을 확인합니다.");
                storage.PreserveCorrupt(MainKey);
            }

            if (storage.TryReadBackup(MainKey, out var backupJson) && TryParse(backupJson, out data))
            {
                return LoadResult.RecoveredFromBackup;
            }

            data = SaveData.CreateNew(clock.UtcNowSeconds);
            return LoadResult.NewGame;
        }

        public void Save(SaveData data)
        {
            data.version = SaveData.CurrentVersion;
            data.savedAtUtc = clock.UtcNowSeconds;

            var json = JsonConvert.SerializeObject(data, Settings);
            storage.Write(MainKey, json, mainFileIsValid);
            mainFileIsValid = true;
        }

        private bool TryParse(string json, out SaveData data)
        {
            try
            {
                var root = JObject.Parse(json);
                ApplyMigrations(root);
                data = root.ToObject<SaveData>(JsonSerializer.Create(Settings));
                return data != null && data.player != null && data.baseData != null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[SaveService] 읽기 실패: {exception.Message}");
                data = null;
                return false;
            }
        }

        private void ApplyMigrations(JObject root)
        {
            var version = root.Value<int?>("version") ?? 0;

            if (version > SaveData.CurrentVersion)
            {
                throw new InvalidOperationException(
                    $"이 게임보다 새로운 버전의 저장 파일입니다 (파일 {version}, 게임 {SaveData.CurrentVersion}).");
            }

            while (version < SaveData.CurrentVersion)
            {
                if (!migrations.TryGetValue(version, out var migration))
                {
                    throw new InvalidOperationException($"버전 {version} → {version + 1} 변환 규칙이 없습니다.");
                }

                migration.Apply(root);
                version++;
                root["version"] = version;
            }
        }
    }
}
