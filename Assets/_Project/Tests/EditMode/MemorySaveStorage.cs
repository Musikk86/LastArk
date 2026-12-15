using System.Collections.Generic;
using LastArk.Systems.Save;

namespace LastArk.Tests
{
    /// <summary>테스트용 저장소: 파일 대신 메모리에 저장한다. LocalFileStorage와 같은 규칙으로 동작한다.</summary>
    public sealed class MemorySaveStorage : ISaveStorage
    {
        public readonly Dictionary<string, string> Main = new Dictionary<string, string>();
        public readonly Dictionary<string, string> Backup = new Dictionary<string, string>();
        public readonly List<string> Preserved = new List<string>();

        public bool TryRead(string key, out string content) => Main.TryGetValue(key, out content);

        public bool TryReadBackup(string key, out string content) => Backup.TryGetValue(key, out content);

        public void Write(string key, string content, bool rotateBackup)
        {
            if (rotateBackup && Main.TryGetValue(key, out var previous))
            {
                Backup[key] = previous;
            }

            Main[key] = content;
        }

        public void PreserveCorrupt(string key)
        {
            if (Main.TryGetValue(key, out var content))
            {
                Preserved.Add(content);
            }
        }

        public void Delete(string key)
        {
            Main.Remove(key);
            Backup.Remove(key);
        }
    }
}
