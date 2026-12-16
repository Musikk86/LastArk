# 변경 기록

## 2026-12-16 (Phase 5 3단계: 재능)
- 추가: 재능 9종의 효과(발견 전에도 적용)와 발견 조건(조건 + 30% 확률), 결과 화면 재능 발견 알림
- 변경: 전투력 표시에 재능 효과 포함
- 수정: 재능이 거의 발견되지 않던 문제 — 불운·절대감각·불굴 조건 완화, 우연한 발견 2% 추가, `balance-sim.ps1 -Talents`
- 변경: 영웅 상세 창 배치 (아래 버튼이 정보를 가리지 않게)

## 2026-12-16 (Phase 5 2단계: 승급)
- 추가: 승급(최대 레벨 + 승급석 + 골드, 무직은 2성까지, MVP 4성까지), 보스 단계 승급석 보상
- 화면: 영웅 상세 창 승급 버튼, 결과·출정 화면 승급석 표시
- 개발용 버튼: 전원 경험치 +2000

## 2026-12-16 (Phase 5 1단계: 무직 전투 방식·직업 적성·전직)
- 추가: 무직 전투 방식 4종(출정 화면에서 선택), 전투 행동 횟수로 쌓이는 직업 적성, 적성이 차면 영웅 상세 창에서 1차 전직(충성도 변화)
- 화면: 결과 화면에 적성 변화·전직 가능 알림, 출정 목록에 출신·직업 표시
- 도구: balance-sim `-Styles` (전투 방식별 행동 횟수)

## 2026-12-16 (개발용 버튼)
- "부상 모두 회복" (에디터·개발 빌드만) — 1~10단계 연속 플레이 확인용

## 2026-12-16 (Phase 4 3단계: 난이도 조정)
- 추가: Tools\balance-sim.ps1 (Unity 없이 모의 전투 승률표)
- 조정: 단계 배율, 보스 2종 HP·공격력 (BALANCE.md "난이도 목표")
- 테스트: 난이도 보고서에 목표 곡선 검사 추가. MVP 데이터 생성이 몬스터 에셋도 갱신

## 2026-12-16 (Phase 4 2단계: 단계 10개·몬스터·보스)
- 추가: MissionType, 보스 분노 페이즈, 단계별 몬스터 강화 배율, 3~10단계, 몬스터 3종·보스 2종·몬스터 스킬 5개
- 화면: 단계 목록 스크롤, 임무·보스 표시, 분노 연출
- 테스트 123개 (난이도 보고서 포함)

## 2026-12-16 (Phase 4 1단계: 보상·경험치·레벨업·해금)
- 결정: Phase 4에 레벨업 포함, 1~10단계 전부 위험 단계, 난이도 보통, 소환석은 최초 클리어 위주
- 추가: HeroLeveling, HeroExpGain, RewardReport, PartyStatus.StageLocked, StageDef 보상 필드, BalanceConfig 성장·보상 값
- 변경: stage_01 위험 단계로, 출정·결과·영웅 상세 화면에 보상·경험치 표시
- 테스트 116개, 에디터 확인 완료
- 전투 화면 할당 측정: 바이트 크기와 스파이크 판정 기준 추가

## 2026-12-16 (Phase 3 완료)
- 실제 플레이로 영구 사망 확인(2명 전사 → 추모관), 테스트 104/104
- 전투 화면 할당 측정 보완: 상태 변화 순간·시작 10프레임을 "예상된 할당"으로 분류
- ROADMAP Phase 3 완료 조건 5개 충족

## 2026-12-16 (Phase 3 3단계: 출정·전투 화면)
- 에디터 검증: 테스트 102/102, 1·2단계 실제 출정·클리어, 오류 없음
- 개발용 버튼 "클리어 기록 초기화" (에디터·개발 빌드만, 확인 창) — 영구 사망 확인용
- 메모리 할당 확인 (Profiler 창 대신): `Core/AllocationCounter`(Recorder "GC.Alloc"), 자동 테스트 BattleAllocationTests 2개(전투 500틱 할당 0회 확인 + 측정 도구 자체 확인) → 총 104개, 전투 화면이 끝날 때 Editor.log에 할당 측정 요약 기록
- 단계 데이터 StageDef, MVP 단계 2개(잿빛 들판 외곽 = 안전, 잿빛 들판 심부 = 위험), 클리어 기록 저장
- 출정 서비스: 파티 검사·전투 생성·결과 반영(최초 클리어, 부상·영구 사망)
- 거점 메뉴: 출정(파티 편성), 추모관
- Battle Scene: 캡슐 + HP바 전투 화면, 구조·후퇴·속도 버튼, 지휘 포인트, 결과 화면, 즉시 저장. 전투 중 종료 시 후퇴 처리
- 메뉴 "LastArk > Phase 3 전투 화면 설정"
- compile-check.ps1이 .NET Standard 2.1 참조 사용
- 테스트 10개 추가 (총 102개)
- 수정: "Phase 3 전투 화면 설정" 메뉴에서 MissingReferenceException(TMP_FontAsset) — Scene을 열 때 미리 불러 둔 글꼴이 메모리에서 내려가 BattleRoot에 글꼴이 비어 있었음. Scene을 연 뒤에 글꼴을 불러오도록 변경(Phase 2 화면 설정 메뉴도 같은 방식으로 보강)

## 2026-12-16 (Phase 3 2단계: 생존)
- C7 확정: 영구 사망은 위험 단계의 최초 클리어 전 도전만
- 전투: 지휘 포인트, 구조 명령, 구조 타이머 15초(위험 전투에서 넘기면 영구 사망), 후퇴 명령. 명령 이벤트가 다음 Step에 전달되도록 처리
- 전투 후 처리(SurvivalService): 무사·경상(1시간)·중상(6시간)·영구 사망 판정, 사망자는 추모관으로
- 저장 데이터: HeroData.injury, SaveData.memorial 추가 (옛 저장 파일 호환)
- 화면: 영웅 목록·상세에 부상 표시
- 테스트 23개 추가 (총 92개) — 에디터 검증 92/92 통과, 기존 저장 파일 정상

## 2026-12-16 (Phase 3 1단계 완료)
- 에디터 검증: MVP 데이터 생성(스킬·몬스터 8개 추가, 직업 전투 설정 6개 채움), 모의 전투 100회 승리 100%(평균 15.6초), EditMode 테스트 69/69

## 2026-12-16 (Phase 3 1단계: 전투 로직)
- 전투 시뮬레이터(0.1초 틱, 승리·패배·시간 초과), 역할별 AI(스킬 → 대상 → 공격/이동, 도발·회복), 피해 계산(명중·방어·치명타·무작위 폭)
- 정의 데이터: SkillDef·MonsterDef 추가, JobDef에 전투 설정(사거리·공격 종류·스킬)
- MVP 데이터: 직업 스킬 5종, 1단계 몬스터 3종. 메뉴 "Phase 2 데이터 생성" → "MVP 데이터 생성"(기존 에셋의 새 빈 필드 채움)
- 메뉴 "LastArk > 테스트 > 모의 전투 100회"
- 테스트 20개 추가 (총 69개)

## 2026-12-16 (Phase 2 완료)
- 에디터 검증: 한글 글꼴·거점 화면 표시, 화면에서 은퇴 → 명예의 전당 이동·승급석 지급, EditMode 테스트 49/49
- ROADMAP Phase 2 완료 조건 5개 모두 충족

## 2026-12-16 (Phase 2 3단계: 화면)
- 결정: 잠재력은 소환 시 대략(낮음/보통/높음)만 공개, 레벨 10에 정확한 등급 공개. 한글 글꼴 Noto Sans KR
- 거점 화면(uGUI + TextMeshPro, 코드 생성): 상단 바(자원·보유 인원·알림), 왼쪽 메뉴, 소환의 전당, 영웅 목록·상세, 명예의 전당, 확인 창
- 에디터 메뉴 "LastArk > Phase 2 화면 설정": 한글 TMP 글꼴 에셋 생성 + Ark Scene 구성
- HeroData.potentialRevealed 추가(필드 추가라 버전 1 유지), PotentialRules
- Runtime/Editor asmdef에 UI·TextMeshPro·Input System 참조, compile-check가 Library의 패키지 dll 참조
- 테스트 8개 추가 (총 49개)

## 2026-12-16 (Phase 2 2단계 완료)
- 에디터 검증: 소환·보유 한도 차단·은퇴·명예의 전당·재실행 후 유지 확인, EditMode 테스트 41/41 통과

## 2026-12-16 (Phase 2 2단계: 소환·은퇴)
- SummonService(1회/10회 소환, 보유 한도·소환석 검사, 실패 시 아무것도 바꾸지 않음), RetirementService(단순 은퇴 → 명예의 전당, 승급석 태생 × 1)
- 저장 데이터: SaveData.hallOfFame, HallOfFameEntry, PlayerData.totalSummons (필드 추가라 버전 1 유지)
- BalanceConfig: 소환 확률표 선택, 소환 비용, 여러 번 소환 횟수, 시작 자원, 은퇴 보상
- 새 게임 시작 시 소환석 10개 (NewGameSetup)
- ArkDebugView를 소환·은퇴 확인 화면으로 확장 (한국어 표시)
- 테스트 17개 추가 (총 41개)

## 2026-12-15 (Phase 2 1단계 완료)
- 에디터 검증: 정의 에셋 34개 생성, 영웅 무작위 생성 확인, EditMode 테스트 24/24 통과

## 2026-12-15 (Phase 2 1단계: 영웅 데이터·생성)
- 런타임 데이터: HeroData와 능력치(StatBlock·StatGrowth), 잠재력·성별 enum, 재능 상태, 상태 지표. SaveData에 heroes 추가(필드 추가라 버전 1 유지)
- 저장: enum을 글자로 저장(StringEnumConverter)
- 정의 데이터: 출신·직업·성격·재능·이름표·소환 확률 ScriptableObject, DefinitionBase에 표시 이름·설명 추가, GameDatabase.GetAll
- BalanceConfig: 영웅 생성·파생 능력치 계수 추가 (BALANCE.md "영웅 생성" 절)
- HeroFactory(무작위 영웅 생성, 같은 시드 = 같은 영웅), StatCalculator, WeightedRandom
- MVP 데이터(MvpDataSet): 출신 9, 직업 6, 성격 5, 재능 10, 세계 2(발모라 대륙·청운 대륙, 독자 이름), 소환 확률 2
- 에디터 메뉴: Phase 2 데이터 생성 / 데이터베이스 갱신 / 테스트 > 영웅 10명 생성해 Console 출력
- 테스트 15개 추가 (총 24개). compile-check가 게임 빌드 설정(UNITY_EDITOR 없음)도 검사

## 2026-12-15 (Phase 1 완료)
- 에디터 검증 완료: Play 부팅·저장·불러오기·손상 파일 백업 복구, EditMode 테스트 9/9 통과

## 2026-12-15 (Phase 1 수정)
- 버그 수정: "Phase 1 설정 실행" 후 Boot Scene의 GameBootstrap에 Database/Balance가 비어 Play 시 부팅이 멈추던 문제.
  원인: 새 Scene 생성 시 Unity가 막 만든 에셋을 메모리에서 내려 참조가 끊김. 해결: 마지막에 Boot Scene을 다시 열어 에셋을 새로 불러와 연결(기존 Scene도 메뉴 재실행으로 복구)
- 에디터 로그 위치 정정: 프로젝트 `Logs\Editor.log`

## 2026-12-15 (Phase 1)
- Unity 프로젝트 `C:\Dev\LastArk` 생성 (Unity 6.6, Universal 3D 템플릿), Git 저장소 초기화, .gitignore
- 패키지 추가: Newtonsoft Json 3.2.2, Test Framework 1.8.0
- 어셈블리: LastArk.Runtime / LastArk.Editor(네임스페이스 LastArk.EditorTools) / LastArk.Tests.EditMode
- 핵심 코드: GameContext, GameBootstrap, SeededRandom, SystemClock, GameDatabase, BalanceConfig, SaveData
- 저장: SaveService(본 파일 → 백업 → 새 게임 순 불러오기, 손상 파일 보관, 버전 변환), LocalFileStorage(임시 파일 기록 후 교체)
- 에디터 메뉴 "LastArk > Phase 1 설정 실행": 폴더·에셋·Scene·빌드 목록·가로 화면 자동 설정
- 에디터에서 Play 시 항상 Boot Scene부터 시작
- EditMode 테스트 9개, Tools/compile-check.ps1

## 2026-12-15
- 원본 기획안 정리 → GAME_DESIGN.md
- 기획 검토 보고서 작성 → DESIGN_REVIEW.md (모순 14건, 추가 설계 항목, MVP-0/MVP-1 분할 제안)
- 아키텍처·데이터 구조·로드맵·밸런스 초안 작성
- 로드맵 조정: 생존(구조·영구 사망) 기본 기능을 Phase 3(전투)로 앞당김
- 결정 C6: 파티 전멸 시 쓰러진 영웅 전원 영구 사망 (원안 유지)
- 결정: 과금 요소(유료 재화·월정액·시즌 패스·유료 상품) 전체 삭제
- 결정 C1: 직업 구조를 무직 → 1차 5종 평면 → 상위 직업으로 통일, "전사" 단계 삭제
- 결정 C2: 전직은 조건 충족 후 플레이어 승인, 희망 직업 시스템 추가(BALANCE.md에 충성도 수치 초안)
- 결정 C3: 출전 인원 구간을 지역 구간(10단계 단위)에 맞춤
- 결정 C4: 태생 등급과 잠재력 역할 분리, 승급 비용은 태생과 무관하게 동일
- 결정 C5: MVP 소환 확률 1성 55% / 2성 33% / 3성 12%
- 결정 C9: 상태 지표를 피로도·스트레스·충성도 3종으로 축소(정신력은 WIL 파생, 만족도 보류)
- 결정 C12: 은퇴 + 명예의 전당 + 영웅 합성(전승) 시스템 추가 — 단순 은퇴는 Phase 2, 합성은 Phase 6. HallOfFameEntry 데이터, RetirementService·InheritanceService 추가
- 결정: 전승 규칙·초기 수치를 초안대로 확정
- 결정: 영웅 보유 한도 = 거점 수용 인원 (BalanceConfig 테스트용 덮어쓰기 값 추가)
- 결정: 화면 방향 가로, UI 기준 해상도 1920×1080
