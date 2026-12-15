# 변경 기록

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
