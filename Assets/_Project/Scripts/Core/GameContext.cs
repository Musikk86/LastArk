using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Expedition;
using LastArk.Systems.Heroes;
using LastArk.Systems.Save;
using LastArk.Systems.Summon;
using LastArk.Systems.Survival;
using UnityEngine;

namespace LastArk.Core
{
    /// <summary>
    /// 게임 전체에 하나만 존재하는 "공용 보관함".
    /// 정의 데이터(GameDatabase), 저장 데이터(SaveData), 각종 서비스를 담는다.
    /// Boot Scene의 GameBootstrap이 만들고, 다른 스크립트는 GameContext.Current로 접근한다.
    /// </summary>
    public sealed class GameContext
    {
        public static GameContext Current { get; private set; }

        public GameDatabase Database { get; }
        public BalanceConfig Balance { get; }
        public IRandom Random { get; }
        public IClock Clock { get; }
        public SaveService SaveService { get; }

        /// <summary>현재 플레이 중인 저장 데이터.</summary>
        public SaveData Save { get; private set; }

        /// <summary>마지막 불러오기 결과 (새 게임 / 정상 / 백업 복구).</summary>
        public LoadResult LastLoadResult { get; private set; }

        /// <summary>소환 (LoadGame 이후 사용 가능).</summary>
        public SummonService Summon { get; private set; }

        /// <summary>은퇴 (LoadGame 이후 사용 가능).</summary>
        public RetirementService Retirement { get; private set; }

        /// <summary>승급 (LoadGame 이후 사용 가능).</summary>
        public AscensionService Ascension { get; private set; }

        /// <summary>전투 후 부상·영구 사망 처리 (LoadGame 이후 사용 가능).</summary>
        public SurvivalService Survival { get; private set; }

        /// <summary>출정: 단계·파티 편성·전투 생성·결과 반영 (LoadGame 이후 사용 가능).</summary>
        public ExpeditionService Expedition { get; private set; }

        /// <summary>
        /// 진행 중인 출정. 거점 화면이 만들어 넣고 전투 화면(Battle Scene)이 꺼내 쓴다.
        /// 결과를 반영하고 거점으로 돌아갈 때 비운다.
        /// </summary>
        public BattleSession ActiveBattle { get; set; }

        private GameContext(GameDatabase database, BalanceConfig balance, IRandom random, IClock clock,
            SaveService saveService)
        {
            Database = database;
            Balance = balance;
            Random = random;
            Clock = clock;
            SaveService = saveService;
        }

        public static GameContext Initialize(GameDatabase database, BalanceConfig balance, IRandom random,
            IClock clock, SaveService saveService)
        {
            Current = new GameContext(database, balance, random, clock, saveService);
            return Current;
        }

        public void LoadGame()
        {
            LastLoadResult = SaveService.Load(out var data);
            Save = data;
            if (LastLoadResult == LoadResult.NewGame)
            {
                NewGameSetup.Apply(Save, Balance);
            }

            // 서비스는 지금 불러온 저장 데이터를 대상으로 동작한다
            Summon = new SummonService(Database, Balance, Random, Clock, Save);
            Retirement = new RetirementService(Balance, Clock, Save);
            Ascension = new AscensionService(Database, Balance, Save);
            Survival = new SurvivalService(Balance, Clock, Save);
            Expedition = new ExpeditionService(Database, Balance, Random, Save, Survival);
            ActiveBattle = null;
            Debug.Log($"[LastArk] 불러오기 결과: {LastLoadResult} (영웅 {Save.heroes.Count}명)");
        }

        public void SaveGame()
        {
            if (Save == null)
            {
                return;
            }

            SaveService.Save(Save);
        }

        /// <summary>
        /// Unity 에디터에서 Play를 반복할 때 이전 실행의 값이 남지 않도록 초기화한다.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Current = null;
        }
    }
}
