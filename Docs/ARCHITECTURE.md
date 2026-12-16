# LAST ARK 시스템·코드 구조 (v0.1)

## 1. 설계 원칙 (초보자용 요약)

| 원칙 | 쉬운 설명 |
|---|---|
| **정의 데이터 / 런타임 데이터 분리** | "검사 직업이란 무엇인가"(모든 유저 공통, 고정) = **정의(Definition)** → ScriptableObject. "내 영웅 철수의 현재 HP"(유저마다 다름, 저장됨) = **런타임 데이터** → 일반 C# 클래스 + JSON 저장 |
| **로직 / 화면 분리** | 계산(데미지, 소환, 성장)은 MonoBehaviour가 아닌 **순수 C# 클래스**에 둔다. 화면(UI, 3D 표시)은 결과만 보여준다. → 테스트가 쉽고, 나중에 서버로 옮기기 쉽다 |
| **ID로 연결** | 영웅은 GUID 문자열 ID, 정의 데이터는 `"job_swordsman"` 같은 문자열 키로 참조. 저장 파일에 객체 대신 ID만 저장 |
| **수치는 데이터에** | 확률·공식 계수·경험치 곡선은 BalanceConfig(ScriptableObject)에. 코드에 숫자를 박지 않는다 |
| **랜덤은 주입** | `IRandom` 인터페이스로 난수를 받아 테스트 시 결과를 고정할 수 있게 한다 |
| **저장소는 교체 가능** | `ISaveStorage` 인터페이스 → 지금은 로컬 파일, 나중에 클라우드 구현체로 교체 |

**용어**
- ScriptableObject: Unity에서 데이터를 담는 파일(.asset). Inspector에서 값을 편집할 수 있다.
- MonoBehaviour: GameObject에 붙는 스크립트. 화면·입력·Unity 기능이 필요할 때만 사용.
- 인터페이스(interface): "이런 기능이 있어야 한다"는 약속. 구현을 바꿔 끼울 수 있게 해준다.

## 2. 권장 폴더 구조

```
Assets/
└─ _Project/                     ← 우리 파일은 전부 여기 (에셋스토어 파일과 섞이지 않게)
   ├─ Scripts/
   │  ├─ Core/                   부트스트랩, GameContext, 이벤트, IRandom, 시간
   │  ├─ Data/
   │  │  ├─ Definitions/         ScriptableObject 클래스 (JobDef, TalentDef …)
   │  │  └─ Runtime/             저장되는 데이터 클래스 (HeroData, SaveData …)
   │  ├─ Systems/
   │  │  ├─ Heroes/              HeroFactory, StatCalculator
   │  │  ├─ Summon/              SummonService
   │  │  ├─ Combat/              BattleSimulator, DamageCalculator, UnitBrain, Commands
   │  │  ├─ Dungeon/             StageService, 보상
   │  │  ├─ Growth/              경험치, 훈련, 숙련도, 승급, 재능 발견
   │  │  ├─ Survival/            구조, 부상, 사망, 추모관
   │  │  ├─ Base/                건물, 수용 인원
   │  │  ├─ Behavior/            Utility AI 자율 행동, 행동 기록
   │  │  ├─ Offline/             오프라인 시간 계산
   │  │  └─ Save/                SaveService, ISaveStorage, 마이그레이션
   │  ├─ Presentation/
   │  │  ├─ UI/                  화면별 UI 스크립트 (HeroListView …)
   │  │  └─ Battle/              전투 화면 표시 (BattleUnitView …)
   │  └─ Editor/                 에디터 전용 도구 (빌드에 포함 안 됨, 네임스페이스 LastArk.EditorTools)
   ├─ GameData/                  ScriptableObject 에셋(.asset) 파일
   │  ├─ Balance/  Jobs/  Personalities/  Talents/  Skills/
   │  ├─ Monsters/ Stages/ Items/ Buildings/ Names/
   │  └─ GameDatabase.asset      모든 정의 데이터 목록
   ├─ Scenes/                    Boot, Ark(거점), Battle
   ├─ Prefabs/                   UI/, Units/, Effects/
   ├─ Art/                       Models/, Materials/, Textures/, Animations/, UI/
   ├─ Audio/
   └─ Tests/
      └─ EditMode/               로직 자동 테스트
Assets/ThirdParty/               외부·무료 에셋 (출처·라이선스 기록)
```

**Scene 구성 (MVP)**
- `Boot`: 데이터 로드, 저장 불러오기, 오프라인 계산 → Ark로 이동
- `Ark`: 거점 메인 화면 + 모든 메뉴 UI(영웅, 소환, 파티, 던전 선택, 추모관)
- `Battle`: 전투만 담당. 끝나면 결과를 GameContext에 넘기고 Ark로 복귀

## 3. 시스템 구조

```
            ┌────────────── GameContext (게임 전체에 1개) ──────────────┐
            │  GameDatabase(정의)   SaveData(런타임)   IRandom  IClock   │
            │  Services: Summon, Hero, Party, Battle, Growth, Survival, │
            │            Base, Behavior, Offline, Save                  │
            └───────────────────────────────────────────────────────────┘
                 ▲ 호출                               │ 이벤트(C# event)
  Presentation (MonoBehaviour: UI, 전투 표시)  ◀──────┘
```

- **GameContext**: 게임 시작 시 Boot Scene의 `GameBootstrap`(MonoBehaviour)이 만들고, `DontDestroyOnLoad`로 유지. 각 서비스는 생성자로 필요한 것을 받는다(복잡한 DI 프레임워크는 쓰지 않음).
- **이벤트**: 서비스가 `OnHeroSummoned`, `OnHeroDied` 같은 C# event를 발행 → UI가 구독해 갱신. 매 프레임 Update로 확인하지 않는다.

## 4. 주요 클래스

### 4.1 정의 데이터 (ScriptableObject, `Data/Definitions`)
| 클래스 | 역할 |
|---|---|
| `GameDatabase` | 모든 Def 목록 보관, `Get<T>(id)` 조회 |
| `BalanceConfig` | 능력치 공식 계수, 레벨 곡선, 구조 제한 시간 등 |
| `SummonRateTable` | 태생 등급 확률표 (MVP용/정식용 별도 에셋) |
| `OriginDef` | 이전 직업(농부, 기사…), 태생 등급, 능력치 범위, 초기 스킬 |
| `JobDef` | 직업, 능력치 보정, 기본/스킬 목록, 전직 조건, 전투 역할(탱커/딜러/힐러) |
| `PersonalityDef` | 성격, 행동 점수 보정치, 전투 성향 보정 |
| `TalentDef` | 재능/특성, 효과 목록, 발견 조건, 숨김 여부, 긍정/부정 |
| `SkillDef` | 쿨타임, 사거리, 대상 규칙, 효과 목록 |
| `MonsterDef` | 몬스터 능력치, 스킬, AI 성향, 보스 페이즈 |
| `StageDef` | 단계 번호, 지역, 웨이브/몬스터 배치, 임무 유형, 승리/실패 조건, 영구 사망 여부, 보상 |
| `ItemDef` | 장비 부위, 등급, 능력치 |
| `BuildingDef` | 건물 레벨별 효과·비용 |
| `NameTableDef` | 출신 세계/국가별 이름 풀 |

### 4.2 런타임 데이터 (`[Serializable]` C# 클래스, `Data/Runtime`) → DATA_SCHEMA.md 참고
`SaveData`, `PlayerData`, `HeroData`, `StatBlock`, `HeroCondition`, `TalentState`, `ProficiencyEntry`, `PartyData`, `InventoryData`, `ItemInstance`, `BaseData`, `RelationshipData`, `MemorialEntry`, `LogEntry`, `DungeonProgress`

### 4.3 서비스 (순수 C#, `Systems`)
| 클래스 | 주요 기능 |
|---|---|
| `HeroFactory` | 태생 등급 → 출신 → 이름·나이·능력치·성장률·잠재력·성격·재능 생성 |
| `SummonService` | 소환석 차감, 확률 추첨, 보유 한도 검사, HeroFactory 호출 |
| `StatCalculator` | 기본 능력치 + 레벨 + 직업 + 장비 + 재능 → 파생 능력치 (static, 순수 함수) |
| `PartyService` | 편성, 출전 가능 검사(부상·사망·피로) |
| `BattleSimulator` | 전투 1틱 진행(이동·타겟·공격·스킬·사망 판정). 화면과 분리 |
| `UnitBrain` | 유닛별 AI: 직업 역할 + 성격 보정으로 행동 선택 |
| `DamageCalculator` | 명중·회피·치명타·방어 계산 (순수 함수) |
| `TacticalCommandService` | 지휘 포인트, 명령 수행/거부 판정 |
| `StageService` | 단계 해금, 보상 지급, 최초 클리어 기록 |
| `GrowthService` | 경험치·레벨업, 훈련, 숙련도, 승급, 재능 발견 체크 |
| `SurvivalService` | 전투 불능 → 구조 타이머 → 중상/사망 처리 |
| `MemorialService` | 사망 영웅 기록 생성, 장비 회수 |
| `RetirementService` | 은퇴 처리, 명예의 전당 기록, 보상 지급 |
| `InheritanceService` | 영웅 합성(전승): 계승자·전승자 검증, 전수 계산, 사제 관계 기록 |
| `InjuryService` | 부상 회복(의무실 레벨 반영, 시간 기반) |
| `BehaviorService` | Utility AI: 행동 후보별 점수 = 욕구 × 성격 보정 → 최고점 선택, 틱 단위 진행 |
| `OfflineService` | 마지막 저장 시각과 현재 시각 차이(최대 12h) → 같은 틱 로직을 빠르게 반복해 결과 요약 |
| `SaveService` | 저장/불러오기, 백업, 버전 마이그레이션 |

### 4.4 화면 (MonoBehaviour, `Presentation`)
**현재 방식 (Phase 2, MVP)**: uGUI + TextMeshPro. 프리팹 없이 코드로 화면을 만든다 — `ArkUiRoot`(Ark Scene의 ArkUI 오브젝트, 한글 글꼴만 Inspector 연결)가 Canvas(1920×1080, Match 0.5)·EventSystem(InputSystemUIInputModule)·상단 바·왼쪽 메뉴·각 화면을 생성. 부품 생성은 `UiFactory`, 색·글자 크기는 `UiTheme`, 영웅 정보 글자 변환은 `HeroFormat`. 서비스 이벤트(HeroesSummoned, HeroRetired)로 갱신. UI 아트가 들어오는 단계에서 프리팹 방식으로 옮길지 결정.
한글 글꼴: Noto Sans KR(OFL 라이선스) → TMP 동적 글꼴 에셋 `Art/Fonts/NotoSansKR SDF.asset` (메뉴 LastArk > Phase 2 화면 설정).

`GameBootstrap`, `ArkUiRoot`, `TopBarView`, `ConfirmDialog`, `HeroListView`, `HeroDetailView`, `SummonView`, `HallOfFameView`, `PartyEditView`, `StageSelectView`, `BattleView`(BattleSimulator 결과를 그림), `BattleUnitView`(유닛 1명 표시, 오브젝트 풀링), `BattleHudView`(명령 버튼, 구조 타이머), `MemorialView`, `BaseView`

## 5. 전투 구조
**Phase 3 1단계 구현 (`Systems/Combat`)**: `BattleSimulator`(틱 진행·승패) → 매 틱 각 유닛이 `UnitBrain.Think`로 행동 선택(스킬 → 공격 대상 → 공격/이동) → `DamageCalculator`로 판정. 유닛은 `BattleUnit`(영웅·몬스터 공용, `BattleUnitFactory`로 생성). 일어난 일은 `StepEvents`(`BattleEvent` 구조체)로 화면에 전달. 아군·적을 번갈아 행동시킨다. 전투 불능 영웅은 `Downed` 상태로 남고 구조·사망은 2단계.

**Phase 3 2단계 구현 (생존)**: `BattleSimulator`에 지휘 포인트·`TryRescue`(구조 명령)·`Retreat`(후퇴)·구조 타이머 추가. 전투 규칙은 `BattleRules.Lethal`(위험 전투 여부, `SurvivalRules.IsLethal`로 결정). 유닛 상태: Active → Downed → Rescued(구조) / Dead(시간 초과). 전투가 끝나면 `Systems/Survival/SurvivalService.Apply`가 `SurvivalRules.DecideFate`로 영웅별 결과(무사·경상·중상·사망)를 정해 `HeroData.injury`와 `SaveData.memorial`(추모관)에 반영하고 `SurvivalReport`를 돌려준다.

**Phase 3 3단계 구현 (출정·전투 화면)**:
- `Systems/Expedition/ExpeditionService`: 단계 목록, `IsLethal`(C7), `CheckParty`, `Start` → `BattleSession`(단계 + BattleSimulator), `Finish` → `ExpeditionResult`(최초 클리어 기록 + SurvivalService.Apply). 한 세션은 한 번만 반영.
- 장면 전환: 거점 `ExpeditionView`가 `GameContext.ActiveBattle`에 세션을 넣고 Battle Scene을 연다 → `Presentation/Battle/BattleSceneRoot`가 꺼내 진행 → 끝나면 Finish + **즉시 저장** → 결과 화면 → 거점(`ArkUiRoot.NextTab`으로 출정 탭).
- 전투 화면: `BattleUnitVisual`(캡슐·HP바·구조 시간), `BattleHeroCard`(아래 카드·구조 버튼), `BattleResultPanel`. 매 프레임 할당을 피하려고 값이 바뀔 때만 글자를 고치고, 숫자는 `TMP_Text.SetText(형식, float)`를 쓴다.
- 전투 도중 게임 종료(OnApplicationQuit) = 후퇴로 처리하고 저장 (위험 단계에서 종료로 사망 회피 방지). 모바일의 백그라운드 전환 처리는 Android 단계에서.
- `BattleSimulator`가 고정 간격(예: 0.1초)으로 논리 틱을 진행 → `BattleView`는 결과를 보간해 표시.
- 장점: 화면 없이 테스트 가능, 같은 로직으로 **오프라인 반복 사냥 결과 계산**과 **추후 비동기 PvP 서버 검증**에 재사용.
- 처음에는 Unity 물리/NavMesh 없이 2D 평면 좌표 이동으로 단순하게 구현.

## 6. 저장 구조
- 형식: JSON (Newtonsoft Json 패키지 `com.unity.nuget.newtonsoft-json` — Unity 공식, 무료. 기본 JsonUtility는 Dictionary를 저장하지 못함)
- 위치: `Application.persistentDataPath/save/`
- 파일: `save.json`(현재), `save.bak`(직전 정상본). 저장 시 `save.tmp`에 먼저 쓰고 성공하면 교체 → 저장 중 꺼져도 손상 방지.
- `SaveData.version` 정수. 불러올 때 version이 낮으면 `ISaveMigration`을 순서대로 적용.
- `ISaveStorage` 인터페이스: `LocalFileStorage`(지금) / `CloudStorage`(나중).

## 7. 성능 원칙
- UI는 이벤트 기반 갱신, `Update()`는 전투·연출에만.
- 전투 유닛·데미지 숫자·이펙트는 오브젝트 풀링.
- 전투 틱에서 `new List`, LINQ, 문자열 결합 최소화.
- 영웅 목록 UI는 보유 수가 늘면 재사용 스크롤(가상화) 적용.

## 8. 어셈블리
- `LastArk.Runtime.asmdef` (Scripts 폴더), `LastArk.Editor.asmdef`, `LastArk.Tests.EditMode.asmdef`
- asmdef: 스크립트를 묶음으로 나눠 컴파일을 빠르게 하고 테스트가 게임 코드를 참조할 수 있게 하는 설정 파일.
