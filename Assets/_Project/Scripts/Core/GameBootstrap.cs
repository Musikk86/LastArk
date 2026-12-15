using System.IO;
using LastArk.Data.Definitions;
using LastArk.Systems.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastArk.Core
{
    /// <summary>
    /// 게임 시작점. Boot Scene에 하나만 둔다.
    /// 1) GameContext 생성  2) 저장 불러오기  3) 거점(Ark) Scene으로 이동
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Tooltip("모든 정의 데이터 목록 (Assets/_Project/GameData/GameDatabase.asset)")]
        [SerializeField] private GameDatabase database;

        [Tooltip("밸런스 수치 (Assets/_Project/GameData/Balance/BalanceConfig.asset)")]
        [SerializeField] private BalanceConfig balance;

        [Tooltip("부팅이 끝나면 이동할 Scene")]
        [SerializeField] private string firstScene = SceneNames.Ark;

        private void Awake()
        {
            if (GameContext.Current != null)
            {
                Destroy(gameObject);
                return;
            }

            if (database == null || balance == null)
            {
                Debug.LogError("[LastArk] GameBootstrap의 Database 또는 Balance가 비어 있습니다. " +
                               "메뉴 LastArk > Phase 1 설정 실행을 먼저 해 주세요.");
                return;
            }

            DontDestroyOnLoad(gameObject);

            var storage = new LocalFileStorage(Path.Combine(Application.persistentDataPath, "save"));
            var saveService = new SaveService(storage, new SystemClock(), SaveMigrations.All);
            var context = GameContext.Initialize(database, balance, new SeededRandom(), new SystemClock(),
                saveService);

            context.LoadGame();
            context.Save.player.bootCount++;
            context.SaveGame();

            SceneManager.LoadScene(firstScene);
        }

        // 모바일에서 앱이 백그라운드로 갈 때 저장 (강제 종료 대비)
        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                GameContext.Current?.SaveGame();
            }
        }

        private void OnApplicationQuit()
        {
            GameContext.Current?.SaveGame();
        }
    }
}
