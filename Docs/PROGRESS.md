# 개발 진행 상황

**마지막 갱신**: 2026-12-16
**현재 단계**: **Phase 5 성장 — 3단계(재능) 코드 완료, 에디터 확인 대기** (1·2단계 완료 2026-12-16) (Phase 4 완료 2026-12-16)
- 진행 순서: 1단계 무직 전투 방식·직업 적성·전직 → 2단계 승급(1→4성)·승급석 → 3단계 재능 발견·효과 → 4단계 직업 반영 난이도 재조정·플레이테스트

## Phase 5 3단계 (2026-12-16 코드 작성)
- [x] TalentDef 발견 조건(TalentTrigger)·확률·효과 필드, 재능 10종 데이터 (대장장이의 손은 Phase 6)
- [x] 효과: StatCalculator(HP·공격력·치명타·대기만성, database를 넘길 때), 전투(회피·불굴·구조 시간·지휘 포인트), 적성 보너스
- [x] 발견: TalentDiscovery + BattleRecord, 출정 결과에 반영, 결과 화면 "재능 발견!" / "특성 발견…"
- [x] 전투력 표시(출정·영웅 목록·명예의 전당·상세)에도 재능 효과 포함
- [x] 테스트 TalentTests 9개 (합계 150개 예상), 모의 전투 목표 곡선 유지
- [ ] 에디터 확인 (MVP 데이터 생성 → 테스트 → 플레이로 재능 발견)

## Phase 5 2단계 (2026-12-16 코드 작성)
- [x] AscensionService(조건: 최대 레벨·승급석·골드, 2→3성부터 직업 필요, MVP 4성까지), GameContext.Ascension
- [x] StageDef 승급석(최초·반복 확률): 5단계 5개, 10단계 8개, 반복 35%
- [x] 화면: 영웅 상세 창 승급 버튼·상태 줄, 결과 화면 승급석·"최대 (승급 필요)", 출정 화면 승급석 안내
- [x] 테스트 AscensionTests 8개 (합계 141개 예상)
- [x] 에디터 확인 일부 (2026-12-16): 데이터 생성(갱신 2), 테스트 141/141, 5단계 반복에서 승급석 3→4 (반복 확률 지급 확인)
- [x] 실제 승급 확인 (2026-12-16, 개발용 버튼 '전원 경험치 +2000' 사용): 한한결(검사)·강미령(무직) 1→2성, Lv10 유지·경험치 0, 승급석 4→0, 골드 2670→2070 (300 × 2). 오류 0

## Phase 5 1단계 (2026-12-16 코드 작성)
- [x] FightStyle(근접·원거리·마법·치유), HeroData.fightStyle·jobAptitude, JobDef 적성 설정, 스킬 "응급 처치"
- [x] 전투: 무직 전투 방식 적용(BattleUnitFactory), 행동 횟수 기록(명중·피격·치유)
- [x] JobAptitude(적성 쌓기, 전투당 상한), JobChangeService(전직 조건·충성도 C2), 출정 결과에 적성 반영
- [x] 화면: 출정 화면 전투 방식 버튼, 영웅 상세 창 적성 표·전직 버튼, 결과 화면 적성 줄·"전직 가능!"
- [x] 테스트 JobAptitudeTests 10개 (합계 133개 예상), balance-sim `-Styles`
- [x] 에디터 확인 (2026-12-16): 데이터 생성(새 파일 1 + 갱신 5), 테스트 133/133, 플레이로 전직 1명(서이현 → 검사, 희망 직업 충성도 50→60)
- 관찰: 반복 사냥(Lv8로 낮은 단계)에서 근접 적성이 검사 약 145 / 방패기사 약 35~87로 검사 쪽이 빠르게 참. 마법 약 78. 4단계 플레이테스트에서 1회 점수 조정 검토

## Phase 4 마무리 플레이 (2026-12-16)
- 1~5단계 클리어(5단계 보스 포함), 전투 33회, 새 사망 0명, 영웅 10명(Lv3~7), 골드 1850, 소환석 32
- 관찰: 5단계를 깰 때 주력 5명이 Lv7 — 적정 레벨(Lv5)보다 높게 키우고 도전함 (반복 사냥 후 안전하게 도전하는 흐름)
- 전투 화면 할당 측정: 모두 "정상 (스파이크 없음)", 예상 밖 할당 프레임 0.5~0.8%. 바이트 크기는 Unity(Mono)에서 측정 불가로 나옴 — 횟수 기준으로 판정

## Phase 4 3단계 (2026-12-16)
- [x] `Tools\balance-sim.ps1` + `Tools\BalanceSim\` (Unity 없이 모의 전투, Unity 보고서와 결과 일치 확인)
- [x] 난이도 목표: N단계 적정 레벨 = LvN, 적정 레벨 승률 60% 이상, 2레벨 아래 60% 이하 (BALANCE.md "난이도 목표")
- [x] 조정: 2·3·6~10단계 배율, 근위대장 HP 1400→1100·공격 22→21, 기사왕 HP 3200→1600·공격 34→22
- [x] StageDifficultyReportTests: Lv1~10 전체 + 목표 곡선 검사, MVP 데이터 생성 메뉴가 몬스터 에셋도 코드 값으로 갱신
- [x] 에디터 확인 (2026-12-16): MVP 데이터 생성(갱신 9개 = 단계 7 + 보스 2), Test Runner 123/123 (목표 곡선 검사 통과)
- 참고: Unity 결과와 balance-sim 결과가 몇 칸에서 5%p(20전 중 1전) 다름 (예: 10단계 Lv10 Unity 70% / 도구 75%). 실행 환경(Mono와 .NET)의 소수 계산 차이로 보임 — 경향은 같으므로 조정용으로 충분, 최종 판정은 Unity 테스트

## Phase 4 2단계 (2026-12-16 코드 작성)
- [x] MissionType(섬멸전·보스 토벌전), BattleRules.WinOnBossDefeat
- [x] 보스 분노 페이즈: MonsterDef enrage 필드, BattleUnit 분노 상태, BattleEventType.Enraged (HP 50%↓ 한 번)
- [x] StageDef 몬스터 강화 배율(보스 미적용), BattleUnitFactory.FromMonster 배율 인자
- [x] 데이터: 단계 10개(몰락한 왕국), 일반 몬스터 6종(+망령 기사·주술사·마녀), 보스 2종, 몬스터 스킬 5개
- [x] 화면: 단계 목록 스크롤(고른 단계로 자동 이동), 임무 유형·[보스] 표시, 분노 시 보스가 커지고 붉어짐, 사건 기록(분노·토벌)
- [x] 테스트: BossAndStageDataTests 6개, StageDifficultyReportTests 1개(단계×레벨 승률표) → 총 123개, compile-check 통과
- [x] 에디터 확인 (2026-12-16): 새 정의 18개 생성(총 62개), Test Runner 123/123, Play 오류 없음. 이번 확인에서는 전투 기록 없음(2단계 실제 출정은 3단계 확인 때)
- 난이도 보고서 첫 결과 (무직 1성×3+2성×2, 20전, 구조 없음):

| 단계 | Lv1 | Lv3 | Lv5 | Lv7 | Lv10 |
|---|---|---|---|---|---|
| 1~3 | 100 | 100 | 100 | 100 | 100 |
| 4 | 10 | 65 | 100 | 100 | 100 |
| 5 보스 | 0 | 0 | 50 | 100 | 100 |
| 6 | 0 | 50 | 95 | 100 | 100 |
| 7 | 0 | 5 | 60 | 100 | 100 |
| 8 | 0 | 5 | 40 | 95 | 100 |
| 9 | 0 | 0 | 0 | 0 | 95 |
| 10 보스 | 0 | 0 | 0 | 0 | 0 |

→ 문제: 1~3단계 너무 쉬움(차이 없음), 6단계가 5단계 보스보다 쉬움, 9단계 급격히 어려움, 10단계 보스는 Lv10에도 0%

## Phase 4 1단계 (2026-12-16 코드 작성)
- [x] BalanceConfig: 등급별 최대 레벨, 경험치 곡선, 패배 경험치 비율 25%, 반복 클리어 소환석 확률 10%
- [x] `HeroLeveling` (최대 레벨·필요 경험치·경험치 추가와 연속 레벨업)
- [x] StageDef 보상 필드(경험치·골드·최초 클리어 골드·소환석), stage_01도 위험 단계로 변경
- [x] ExpeditionService: 단계 해금(앞 단계 클리어), PartyStatus.StageLocked, 보상 지급(GiveRewards), 다음 단계 해금 알림
- [x] MVP 데이터 생성 메뉴: 기존 단계 에셋이 코드와 다르면 코드 값으로 덮어씀
- [x] 화면: 출정(잠긴 단계·보상 안내), 결과(보상·레벨 변화·해금), 영웅 상세(레벨 / 최대, 경험치)
- [x] 테스트: ExpeditionServiceTests 갱신(11개), HeroLevelingTests 5개, ExpeditionRewardTests 6개 → 총 116개, compile-check 통과
- [x] 에디터 확인 (2026-12-16): MVP 데이터 생성으로 단계 2개 갱신(stage_01 위험·보상 값), Test Runner 116/116, 1단계 최초 클리어 + 반복 클리어 → 출전 5명 Lv2(경험치 70 = 60+60−50), cleared stage_01, 오류 없음
- [x] 전투 화면 할당 측정에 바이트 크기와 스파이크 기준(예상 밖 할당 프레임 1% 이하, 한 프레임 2KB 이하) 추가. 직전 측정: 예상 밖 할당 프레임 0.3~0.5% — TextMeshPro 내부 글자 버퍼 확장 같은 1회성 작은 할당으로 판단
- 1단계: 전투 로직 (BattleSimulator·UnitBrain·DamageCalculator, 스킬 5·몬스터 3) ✅ (2026-12-16)
- 2단계: 생존 (구조 타이머·구조 명령·중상/사망·후퇴·추모관) ✅ (2026-12-16)
- 3단계: 파티 편성·전투 화면(구조·후퇴 버튼 포함)·결과 화면·추모관 화면 ✅ (2026-12-16)
- ROADMAP Phase 3 완료 조건 5개 모두 충족

## Phase 3 3단계 (2026-12-16 코드 작성)
- [x] StageDef + MVP 단계 2개 (1단계 안전, 2단계 위험), SaveData.clearedStageIds
- [x] ExpeditionService (단계 목록·C7 위험 판단·파티 검사·전투 생성·결과 반영 1회), GameContext.Expedition / ActiveBattle
- [x] 거점 메뉴 추가: 출정(단계 선택·영웅 선택·전열/후열·위험 경고), 추모관
- [x] Battle Scene 화면: 캡슐 + HP바, 아래 영웅 카드와 구조 버튼(위험 전투만), 지휘 포인트·남은 시간·속도(×1/×2/×4)·후퇴(확인 창, 열려 있는 동안 일시정지), 사건 기록, 결과 화면, 끝나면 즉시 저장
- [x] 전투 도중 게임 종료 = 후퇴 처리 후 저장
- [x] 메뉴 LastArk > Phase 3 전투 화면 설정 (Battle Scene에 BattleRoot 배치·글꼴 연결)
- [x] compile-check.ps1: 기본 참조를 프로젝트 설정과 같은 .NET Standard 2.1로 변경 (Unity와 같은 판정 — TextMeshPro SetText 모호성 오류를 잡아냄)
- [x] 테스트 10개 추가(ExpeditionServiceTests) → 총 102개, compile-check 통과
- [x] 에디터 확인 (2026-12-16): 단계 2개 생성(정의 44개), 전투 화면 설정(글꼴 연결 — 메뉴 순서 버그 수정 후), Test Runner 102/102, Play 오류 없음
- [x] 실제 플레이: 1단계·2단계 모두 클리어(clearedStageIds 2개), 경상 4명(1시간), 사망 0명. 무직 1성 5명 vs 1단계 = 승리 17.1초(테스트)
- [x] 영구 사망 실제 확인 (클리어 기록 초기화 후 2단계): 1성 2명 전사 → 영웅 10→8명, 추모관 2명(stage_02, deathCause battle)
- [x] 메모리 할당: Test Runner 104/104 (전투 계산 500틱 할당 0회). 전투 화면 약 2,800프레임 중 할당 프레임 12~14개(0.5%, 프레임당 최대 9회) — 모두 상태 변화(쓰러짐·전사·구조 시간 글자, 새 한글 글자 첫 표시) 순간의 작은 할당, 스파이크 없음. 측정 분류를 보완해 이런 순간은 "예상된 할당"으로 집계

## Phase 3 2단계 (2026-12-16 코드 작성)
- [x] C7 확정·문서화: 영구 사망은 위험 단계의 최초 클리어 전 도전만
- [x] 데이터: HeroData.injury(InjuryState), SaveData.memorial(MemorialEntry), BalanceConfig 생존 값 8개
- [x] 전투: 지휘 포인트(시작 5, 10초당 +1, 최대 10), 구조 명령(2포인트, 가장 가까운 아군이 달려감), 구조 타이머 15초(위험 전투에서 넘기면 사망), 후퇴
- [x] 전투 후 처리: SurvivalRules(IsLethal·DecideFate), SurvivalService(부상 기록·사망자 추모관 이동·출전 가능 여부)
- [x] 화면: 영웅 목록에 [중상]/[경상] 표시, 영웅 상세 "상태"에 부상과 남은 시간
- [x] 테스트 23개 추가(RescueTests 7, SurvivalServiceTests 16) → 총 92개, compile-check 통과
- [x] 에디터 확인 (2026-12-16): Test Runner 92/92, 기존 저장 파일 정상 불러오기(영웅 10명, injury 필드 추가 저장, 추모관 0명), 오류 없음

## Phase 3 1단계 (2026-12-16 코드 작성)
- [x] 정의 데이터: SkillDef, MonsterDef, DamageType·SkillEffect·SkillTarget, JobDef 전투 설정(사거리·공격 종류·스킬)
- [x] MVP 데이터: 스킬 5(강타·도발·조준 사격·화염구·치유), 몬스터 3(잿빛 구울·늑대·궁병). 메뉴 이름 "MVP 데이터 생성"으로 변경, 기존 직업 에셋의 전투 설정 자동 채움
- [x] BalanceConfig 전투·피해 공식 값
- [x] DamageCalculator, BattleUnit/BattleUnitFactory, UnitBrain(역할별 + 도발·회복), BattleSimulator(틱·승패·이벤트)
- [x] 메뉴 LastArk > 테스트 > 모의 전투 100회
- [x] 테스트 20개 추가(DamageCalculatorTests 8, BattleSimulatorTests 12) → 총 69개, compile-check 통과
- [x] 에디터 확인 (2026-12-16): MVP 데이터 생성(새 파일 8, 직업 전투 설정 채움 6, 정의 42개 등록), 모의 전투 100회 = 승리 100 / 평균 15.6초 / 평균 생존 4.6명 / 계산 20ms, Test Runner 69/69

이전 단계: **Phase 2 영웅 시스템 완료 (2026-12-16)**
- 1단계: 데이터·영웅 생성 ✅ (2026-12-15)
- 2단계: 소환·저장 (SummonService, 보유 한도, 단순 은퇴, 명예의 전당) ✅ (2026-12-16)
- 3단계: 화면 (소환, 목록, 상세, 명예의 전당) ✅ (2026-12-16)

## 환경
- 프로젝트 위치: `C:\Dev\LastArk` (Unity 6.6 `6000.6.12f1`, Universal 3D 템플릿)
- Unity 6.3 (`6000.3.30f1`)도 설치됨 (다른 프로젝트 `wuxiaidleRPG`용, LAST ARK와 무관)
- Git: 로컬 저장소(main) 생성, 첫 커밋 완료. GitHub 원격 저장소는 아직 없음 → GitHub Desktop으로 Publish 필요
- 명령줄 git 없음. Claude는 GitHub Desktop 내장 git 사용
- Unity 라이선스: 명령줄 실행 시 "No valid Unity Editor license"로 종료됨 (Personal 라이선스는 batchmode 불가, Hub 로그인 필요). 에디터 실행·테스트는 개발자가 Unity Hub에서 진행
- 컴파일 확인: `Tools\compile-check.ps1` (Unity 없이 컴파일 오류만 확인)

## 완료
- [x] 기획 검토 (Docs/DESIGN_REVIEW.md) 및 미결정 사항 확정
- [x] 문서 세트 작성
- [x] Unity 프로젝트 생성 (템플릿 압축 해제까지. 첫 Import는 에디터에서 진행)
- [x] Phase 1 코드: GameContext, GameBootstrap, SeededRandom, SystemClock, GameDatabase, BalanceConfig,
      SaveData/PlayerData/BaseData, SaveService(원자적 저장·백업·손상 파일 보관·버전 변환), LocalFileStorage,
      ArkDebugView(임시 확인 화면), 에디터 메뉴 "LastArk > Phase 1 설정 실행", Play 시 Boot부터 시작
- [x] EditMode 테스트 9개 작성 (SaveServiceTests 6, CoreTests 3)
- [x] compile-check.ps1로 Runtime/Editor/Tests 컴파일 오류 0 확인

## Phase 2 1단계 (2026-12-15 코드 작성)
- [x] 런타임 데이터: HeroData, StatBlock, StatGrowth, Potential, Gender, TalentState, HeroCondition, SaveData.heroes
- [x] 정의 데이터: OriginDef, JobDef, PersonalityDef, TalentDef, NameTableDef, SummonRateTable (+ DefinitionBase에 표시 이름·설명)
- [x] BalanceConfig: 잠재력·능력치 합계·성장·나이·성격/재능 개수·충성도·파생 능력치 계수
- [x] HeroFactory(영웅 생성), StatCalculator(능력치·전투력), WeightedRandom
- [x] 에디터 메뉴: Phase 2 데이터 생성 / 데이터베이스 갱신 / 테스트 > 영웅 10명 생성
- [x] 테스트 추가: HeroFactoryTests 12개(값 3개 포함), StatCalculatorTests 3개 → 총 24개
- [x] compile-check: 게임 빌드·에디터·테스트 모두 오류 0
- [x] 에디터 확인 (2026-12-15): 정의 에셋 34개 생성·등록, 재실행 시 34개 건너뜀(덮어쓰기 없음), Console에 영웅 10명 정상 출력, Test Runner 24/24 통과

## Phase 2 2단계 (2026-12-16 코드 작성)
- [x] SummonService: 보유 한도 → 소환석 → 등급 추첨 → 생성, 실패 시 변경 없음, HeroesSummoned 이벤트
- [x] RetirementService: 명예의 전당 기록 + 승급석(태생 × 1), 사망 영웅 은퇴 불가, HeroRetired 이벤트
- [x] HallOfFameEntry, SaveData.hallOfFame, PlayerData.totalSummons·TrySpendResource, ResourceIds
- [x] 새 게임 시작 자원(소환석 10) — NewGameSetup
- [x] 확인 화면(ArkDebugView): 자원·보유 인원 표시, 소환석 +10, 1회/10회 소환, 영웅 목록·은퇴(확인 단계), 명예의 전당. 소환·은퇴 즉시 저장
- [x] 테스트 17개 추가 (SummonServiceTests 10, RetirementServiceTests 7) → 총 41개, compile-check 통과
- [x] 에디터 확인 (2026-12-16): 10회 소환 → 한도 10/10에서 1회 소환 차단(소환석 유지) → 1성 은퇴(승급석 +1, 명예의 전당 1명) → 빈자리에 1회 소환 성공 → 재실행 후 유지(save.json: 영웅 10, 전당 1, 누적 소환 11, 소환석 9). OnGUI 오류 없음. Test Runner 41/41

### ROADMAP Phase 2 완료 조건 현황
- [x] 소환 등급 비율이 설정 확률 ±2% 이내 (테스트, 10000회)
- [x] 같은 시드 → 같은 영웅 (테스트)
- [x] 보유 한도 초과 소환 차단 + 은퇴 안내 (확인 화면 메시지)
- [x] 은퇴한 영웅이 목록에서 빠지고 명예의 전당에 기록
- [x] 저장 후 재실행해도 영웅 데이터 동일
- [x] 3단계: 소환 화면(1회/10회)·영웅 목록·영웅 상세·명예의 전당 화면

## Phase 2 3단계 (2026-12-16 코드 작성)
- [x] 결정: 잠재력 대략 공개(낮음/보통/높음 → 레벨 10에 정확한 등급), 한글 글꼴 Noto Sans KR
- [x] PotentialRules·PotentialBand, HeroData.potentialRevealed, BalanceConfig 공개 레벨·경계
- [x] 화면(uGUI + TextMeshPro, 코드 생성): ArkUiRoot, TopBarView, 왼쪽 메뉴, SummonView(확률 안내·1회/10회·결과 카드 연출·한도 안내), HeroListView(정렬 3종), HeroDetailView(정보·능력치·성격·발견된 재능·상태·은퇴 확인), HallOfFameView(읽기 전용 상세), ConfirmDialog, 개발용 버튼(에디터·개발 빌드만)
- [x] 에디터 메뉴: LastArk > Phase 2 화면 설정 (글꼴 에셋 생성, Ark Scene에 ArkUI 배치, ArkDebugView 오브젝트 제거)
- [x] asmdef 참조 추가(UnityEngine.UI, Unity.TextMeshPro, Unity.InputSystem), compile-check에 패키지 dll 참조
- [x] 테스트 8개 추가(PotentialRulesTests) → 총 49개, compile-check 통과
- [x] 개발자 준비 (2026-12-16): TMP Essential Resources, Noto Sans KR(Regular + OFL.txt), 메뉴 실행 → 글꼴 에셋 생성·ArkUI 배치·ArkDebugView 제거, Play 오류 0, Test Runner 49/49
- [x] 저장 파일로 확인: 개발용 소환석 +10 동작, 한도(10/10)에서 소환 차단 시 소환석 유지
- [x] 새 화면에서 은퇴 (2026-12-16): 2성 영웅 은퇴 → 영웅 9명, 명예의 전당 2명, 승급석 1→3. 오류 0
- [x] 한글 표시·화면 조작: 개발자가 화면으로 소환·정렬·상세·은퇴를 진행, 문제 보고 없음

## Phase 1 완료 조건 (ROADMAP.md) — 2026-12-15 검증
- [x] Unity Hub에서 프로젝트 열기 → 컴파일 오류 0 (Logs\Editor.log 확인, 2026-12-15)
- [x] 메뉴 LastArk > Phase 1 설정 실행 → Scene 3개·에셋 2개 생성 확인
- [x] 수정된 메뉴로 재실행 → Boot의 GameBootstrap에 Database/Balance 연결 확인 (Boot.unity에 GUID 연결됨)
- [x] Play 시 Boot → Ark 이동, Boot count 증가 (로그: NewGame → Loaded → Loaded)
- [x] 재실행 시 값 유지 (save.json: bootCount 3, gold 400, save.bak 생성 확인)
- [x] save.json 손상 시 백업 복구 (로그: RecoveredFromBackup, bootCount 3→4, 손상 파일 save.corrupt-*.json으로 보관)
- [x] Test Runner EditMode 테스트 9/9 통과 (TestResults.xml)
- [ ] GitHub에 Publish

## 확정된 결정
- 2026-12-15 C6: 전멸 시 쓰러진 영웅 전원 영구 사망 (보완: 무료 후퇴, 예상 생존율 표시)
- 2026-12-15 과금 요소 전체 삭제
- 2026-12-15 C1: 직업 구조 = 무직 → 1차 5종 평면 → 상위 직업 ("전사" 단계 없음)
- 2026-12-15 C2: 전직 = 조건 충족 → 플레이어 승인, 희망 직업과 다르면 충성도 감소
- 2026-12-15 C3: 출전 인원 구간을 지역 구간에 맞춤 (1~10: 5명, 11~30: 10명 …)
- 2026-12-15 C4: 태생 = 초기 능력치·스킬, 잠재력 = 성장률. 승급 비용 동일(저태생 할인 없음)
- 2026-12-15 C5: MVP 소환 확률 1성 55 / 2성 33 / 3성 12
- 2026-12-15 C9: 상태 지표 = 피로도·스트레스·충성도 3종
- 2026-12-15 C12: 은퇴 + 명예의 전당 + 영웅 합성(전승, 계승자·전승자 지정). 전승 규칙·초기 수치 확정
- 2026-12-15 보유 한도 = 거점 수용 인원 (Lv1 10명, Lv2 20명 = MVP 최대)
- 2026-12-15 화면 방향: 가로 (기준 1920×1080)
- 2026-12-16 잠재력 공개: 소환 시 대략(낮음/보통/높음), 레벨 10에 정확한 등급
- 2026-12-16 C7: 영구 사망은 위험 단계의 "최초 클리어 전 도전"에만 적용. 한 번 깬 단계는 안전(반복 사냥 가능)
- 2026-12-16 Phase 4 범위: 던전 10단계 + **경험치·레벨업을 앞당겨 포함** (등급별 최대 레벨). 무직→1차 전직은 Phase 4에 넣지 않음
- 2026-12-16 1~10단계 **전부 위험 단계** (최초 클리어 전까지 영구 사망)
- 2026-12-16 난이도 "보통": 1~2단계는 Lv1 파티로 대부분 승리, 5단계 보스는 Lv5 전후, 10단계 보스는 Lv9~10 무직 파티로 이길 만함
- 2026-12-16 소환석: 최초 클리어 위주 지급 (일반 단계 2~3개, 보스 5개). 반복 사냥은 골드·경험치 위주

- 2026-12-16 Phase 5 범위: 전직·승급·재능. **무기 숙련도는 장비가 생기는 Phase 6으로 미룸**
- 2026-12-16 전직 조건 = **전투 경험(직업 적성)**: 무직 영웅은 출정 화면에서 전투 방식 4가지(근접·원거리·마법·치유)를 고르고, 전투 행동으로 적성이 쌓인다. 근접 = 가한 피해→검사 / 받은 피해→방패기사, 원거리→궁수, 마법→마법사, 치유→성직자. 적성이 기준을 넘으면 "전직 가능" → 플레이어 승인 (C2 충성도 규칙 그대로)
- 2026-12-16 무직의 원거리·마법·치유는 **약한 흉내** (직업이 있는 영웅의 절반 정도 효과) — 전직하면 확실히 강해짐
- 2026-12-16 승급석 획득: 보스 단계 최초 클리어(여러 개) + 보스 반복 클리어(낮은 확률) + 은퇴 보상(기존)

## 미결정 사항
- **유료 재화 도입 여부** (2026-12-16 개발자 언급: "틀이 다 잡히면 유료 재화 등을 넣을 예정"). 현재 절대 원칙 "게임 내 과금 없음"과 충돌 → 도입 전 원칙 자체를 다시 정해야 함. 그때까지는 과금 없이 설계하되, 재화 지급 코드는 한곳(보상 표)에 모아 나중에 바꾸기 쉽게 둔다
