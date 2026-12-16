# TODO

## 지금 (개발자 직접)
- [x] Phase 1 검증 (프로젝트 열기, 설정 메뉴, Play, 저장·복구, 테스트 9/9) — 2026-12-15 완료
- [ ] GitHub Desktop: File > Add local repository > `C:\Dev\LastArk` → Publish repository (Private)

- [x] Phase 2 1단계 에디터 확인 — 2026-12-15 완료 (에셋 34개, 테스트 24/24)
- [x] Phase 2 전체 에디터 확인 — 2026-12-16 완료 (화면 은퇴 확인, 테스트 49/49)

## 다음 (Claude, Phase 3 — 전투 + 생존 기본, ROADMAP.md)
- [x] 1단계: 전투 로직(화면 없이) — BattleSimulator, DamageCalculator, UnitBrain(역할 5종), 몬스터 AI, 테스트 — 2026-12-16 검증 69/69
- [x] 몬스터 수치 조정 → Phase 4 3단계에서 무직 파티 기준으로 완료 (직업이 생기는 Phase 5 이후 다시 조정)
- [x] 2단계: 생존 — 전투 불능 → 구조 타이머 → 구조 명령(지휘 포인트) → 중상/사망, 후퇴, 위험 단계 전멸 시 영구 사망·추모관 — 2026-12-16 검증 92/92
- [x] 3단계: 파티 편성(5인, 전열/후열), StageDef 2개(안전·위험), Battle Scene 표시(캡슐 + HP바), 구조·후퇴 버튼, 결과 화면, 추모관 화면 — 2026-12-16 검증 102/102, 1·2단계 클리어
- [x] Phase 3 마무리: 영구 사망 실제 확인, 메모리 할당 확인 → ROADMAP 완료 조건 5개 충족 (2026-12-16)

## 다음 (Claude, Phase 5 — 성장, ROADMAP.md)
- [x] 1단계: 무직 전투 방식·직업 적성·1차 전직 — 코드 완료, 에디터 확인 대기
- [ ] 2단계: 승급(1→4성), 승급석 획득(보스 최초 클리어 + 보스 반복 확률)
- [ ] 3단계: 재능 발견 조건·효과
- [ ] 4단계: 직업 반영 난이도 재조정(직업 파티 모의 전투), 1성 → 10단계 보스 플레이테스트
- [ ] 확인: 로그의 MissingReferenceException(TMP_FontAsset) — Play 종료 시 나는지 원인 확인

## 완료 (Phase 4 — 던전)
- [x] 1단계: 보상(골드·소환석·경험치), 레벨업, 단계 해금, 위험 표시 (2026-12-16 확인 완료)
- [x] 2단계: StageDef 10개, 몬스터 6종, 보스 2종(5·10단계, 분노 페이즈), 임무 유형 섬멸전·보스 토벌전 (2026-12-16 확인 완료)
- [x] 3단계: 난이도 조정 (balance-sim 도구, 목표 곡선) (2026-12-16 확인 완료)
- [x] Phase 4 완료 (2026-12-16, 1~5단계 실제 플레이 + 6~10단계 모의 전투. 10단계 실제 플레이는 Phase 5 플레이테스트에서)
- [x] 난이도: 무직 파티 기준 목표 승률 정하기 → BALANCE.md "난이도 목표" (2026-12-16)
- [ ] 이후: 전투 중 피해 숫자 표시(풀링), 모바일 백그라운드 전환 시 처리, 전투 기록 저장

## 완료 (Phase 2 — 영웅 시스템, 2026-12-16)
- [x] Def: OriginDef(1~3성 출신 9종), JobDef 6종(무직 포함), PersonalityDef 5종, TalentDef 10종, NameTableDef 2개, SummonRateTable 2개
- [x] HeroData / StatBlock 등 런타임 데이터 (SaveData에 heroes 추가)
- [x] HeroFactory, StatCalculator + 테스트
- [x] 2단계: SummonService(소환석 소모·보유 한도), 단순 은퇴·명예의 전당, 테스트 — 2026-12-16 에디터 검증, 41/41
- [x] 3단계: 소환·영웅 목록·상세·명예의 전당 UI — 2026-12-16 에디터 검증
- [ ] 이후: 모바일 Safe Area(노치) 대응, 영웅 수가 많아지면 재사용 스크롤

## 결정 필요
- [x] C7 영구 사망 적용 범위 — 2026-12-16 "최초 클리어 전 도전만"으로 확정

## 정리 거리
- [ ] 템플릿 기본 파일(Assets/Scenes/SampleScene, Assets/TutorialInfo, Assets/Readme.asset) — 필요 없으면 삭제 가능(개발자 확인 후)
- [ ] ArkDebugView: Phase 2 화면 설정 메뉴가 Scene에서는 제거함. 스크립트 파일(`Presentation/UI/ArkDebugView.cs`)은 ProjectSetupMenu가 아직 참조하므로 남겨 둠 — 삭제 여부는 개발자 확인 후

## 완료된 결정 (기록)
C1 · C2 · C3 · C4 · C5 · C6 · C9 · C12 · 전승 규칙 · 보유 한도 연동 · 가로 화면 · 과금 삭제 — PROGRESS.md 참고
