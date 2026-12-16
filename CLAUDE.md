# CLAUDE.md — LAST ARK (라스트 아크: 최후의 방주)

영웅 수집형 전략 시뮬레이션 방치 RPG. 중세 다크 판타지, 애니풍 3D, 2.5D 쿼터뷰, 실시간 자동 전투 + 전술 명령, **영구 사망**과 **자율 행동**이 핵심.

## 작업 시작 전 반드시 읽을 문서
1. `Docs/PROGRESS.md` — 현재 단계와 미결정 사항
2. `Docs/TODO.md` — 다음 작업
3. 작업 영역에 따라: `Docs/ARCHITECTURE.md`, `Docs/DATA_SCHEMA.md`, `Docs/BALANCE.md`, `Docs/GAME_DESIGN.md`, `Docs/DESIGN_REVIEW.md`
작업을 마치면 PROGRESS / TODO / CHANGELOG(및 바뀐 설계 문서)를 갱신한다.

## 개발자
- 1인, Unity·프로그래밍 초보. 하루 8시간+. 예산 약 220만 원.
- Unity 6.6 (`6000.6.12f1`), C#, Visual Studio, GitHub Desktop(명령줄 git 없음), Blender.
- 초기 플랫폼 Windows PC → Android → iOS. 서버 없음, 로컬 저장.
- 화면: **가로 고정**, UI 기준 해상도 1920×1080, PC·모바일 UI 공용.

## 소통 규칙
- 모든 답변은 **한국어**. 전문 용어는 쉽게 풀어서 설명.
- Unity 에디터 작업은 **메뉴 경로와 클릭 순서**까지, Inspector 연결 항목은 빠짐없이.
- 파일을 만들면 **파일명과 경로**를 알려준다. 직접 수정 가능한 파일은 직접 수정한다.
- 기능 하나 구현 후 **테스트 방법**을 제공하고, 확인 후 다음 단계로.
- 무조건 동의하지 말고 개발 현실성·게임성 기준으로 판단, 비용이 큰 기능은 대안 제시.
- 기존 파일을 임의로 삭제하거나 프로젝트를 초기화하지 않는다.

## 코드 규칙
- 정의 데이터 = ScriptableObject (`Assets/_Project/GameData`), 런타임 데이터 = `[Serializable]` C# 클래스 + Newtonsoft JSON 저장.
- 게임 로직은 순수 C# 서비스(`Scripts/Systems`), MonoBehaviour는 화면·입력·부트스트랩만(`Scripts/Presentation`).
- 영웅은 GUID `id`로 관리. 정의 데이터는 `{종류}_{이름}` 문자열 키로 참조.
- 밸런스 수치 하드코딩 금지 → `BalanceConfig` 등.
- 난수는 `IRandom`, 시간은 `IClock`으로 주입(테스트 가능하게).
- 저장: `SaveData.version`, tmp→교체, `.bak` 백업. 필드 이름 변경/삭제 시 마이그레이션 작성.
- 불필요한 `Update()` 금지(이벤트 기반 UI), 전투 루프에서 할당 최소화, 반복 생성 객체는 풀링.
- 네임스페이스: `LastArk.Core`, `LastArk.Data.*`, `LastArk.Systems.*`, `LastArk.Presentation.*`, `LastArk.EditorTools`(에디터 전용, `Editor`라는 이름은 UnityEditor.Editor와 충돌하므로 사용 금지)

## 작업 환경 메모 (Claude용)
- 명령줄 git 없음 → GitHub Desktop 내장 git: `%LOCALAPPDATA%\GitHubDesktop\app-*\resources\app\git\cmd\git.exe`
- Claude는 Unity 에디터를 명령줄로 실행할 수 없음(라이선스). 코드 수정 후 `powershell -File Tools\compile-check.ps1`로 컴파일 확인, 실제 실행·테스트는 개발자에게 절차 안내
- Unity 에디터 로그: **`Logs\Editor.log`** (프로젝트 폴더 안. Unity 6.6은 `%LOCALAPPDATA%\Unity\Editor\Editor.log`가 아니라 여기에 기록). 개발자가 에디터를 연 뒤 Console 대신 이 파일로 오류 확인
- 게임 저장 위치(에디터): `%USERPROFILE%\AppData\LocalLow\DefaultCompany\LAST ARK\save\` (productName "LAST ARK" 기준)
- 난이도 확인: `powershell -File Tools\balance-sim.ps1 [-Battles 20] [-SeedSet 0]` — Unity 없이 단계×레벨 승률표 (게임 코드 + `Tools\BalanceSim\UnityStubs.cs`를 .NET으로 실행). Unity의 StageDifficultyReportTests와 같은 결과. `-Styles`는 전투 방식별 행동 횟수, `-Talents`는 재능 발견 조건 달성률. 전투·데이터 코드에 새 Unity API를 쓰면 스텁에 추가해야 함
- 한 파일 한 클래스, 파일명 = 클래스명.

## 절대 원칙 (게임 설계)
- 게임 내 과금 요소 없음(유료 재화·패스·유료 상품 금지). 부활 불가.
- 위험 던전에서 파티 전멸 시 쓰러진 영웅 전원 영구 사망. 오프라인·PvP·파밍·훈련에서는 영구 사망 없음.
- 태생 등급과 잠재력은 독립. 저태생도 최강이 될 수 있어야 한다.
- 생성형 AI API를 실시간으로 쓰지 않는다(자율 행동은 Utility AI).
- 원작(픽 미 업!)의 고유 명칭·캐릭터·대사·스토리·디자인 사용 금지.
