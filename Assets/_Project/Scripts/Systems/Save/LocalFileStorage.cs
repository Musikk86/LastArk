using System;
using System.IO;
using System.Text;

namespace LastArk.Systems.Save
{
    /// <summary>
    /// 기기 내부 폴더에 JSON 파일로 저장한다.
    /// 파일: {key}.json(현재), {key}.bak(직전 정상본), {key}.tmp(기록 중 임시 파일)
    /// </summary>
    public sealed class LocalFileStorage : ISaveStorage
    {
        private static readonly Encoding Utf8NoBom = new UTF8Encoding(false);

        public string Directory { get; }

        public LocalFileStorage(string directory)
        {
            Directory = directory;
            System.IO.Directory.CreateDirectory(directory);
        }

        public bool TryRead(string key, out string content)
        {
            return TryReadFile(MainPath(key), out content);
        }

        public bool TryReadBackup(string key, out string content)
        {
            return TryReadFile(BackupPath(key), out content);
        }

        public void Write(string key, string content, bool rotateBackup)
        {
            var mainPath = MainPath(key);
            var tempPath = TempPath(key);

            // 1) 임시 파일에 먼저 완전히 기록한다.
            File.WriteAllText(tempPath, content, Utf8NoBom);

            // 2) 기록이 끝난 뒤에 본 파일과 교체한다.
            if (File.Exists(mainPath) && rotateBackup)
            {
                File.Replace(tempPath, mainPath, BackupPath(key));
                return;
            }

            if (File.Exists(mainPath))
            {
                File.Delete(mainPath);
            }

            File.Move(tempPath, mainPath);
        }

        public void PreserveCorrupt(string key)
        {
            var mainPath = MainPath(key);
            if (!File.Exists(mainPath))
            {
                return;
            }

            var stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            File.Copy(mainPath, Path.Combine(Directory, $"{key}.corrupt-{stamp}.json"), true);
        }

        public void Delete(string key)
        {
            DeleteIfExists(MainPath(key));
            DeleteIfExists(BackupPath(key));
            DeleteIfExists(TempPath(key));
        }

        private string MainPath(string key) => Path.Combine(Directory, key + ".json");
        private string BackupPath(string key) => Path.Combine(Directory, key + ".bak");
        private string TempPath(string key) => Path.Combine(Directory, key + ".tmp");

        private static bool TryReadFile(string path, out string content)
        {
            if (!File.Exists(path))
            {
                content = null;
                return false;
            }

            content = File.ReadAllText(path, Utf8NoBom);
            return true;
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
