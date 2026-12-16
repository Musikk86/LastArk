# LAST ARK 데이터 구조 (v0.1)

> 런타임(저장) 데이터 정의입니다. 필드 추가는 자유롭지만 **이름 변경·삭제 시 SaveData.version을 올리고 마이그레이션을 작성**합니다.
> `id`로 끝나는 문자열은 GameDatabase의 정의 데이터 키입니다.

## SaveData (저장 파일 최상위)
| 필드 | 타입 | 설명 |
|---|---|---|
| version | int | 저장 형식 버전 (시작 1) |
| savedAtUtc | long | 마지막 저장 시각(Unix 초, UTC) — 오프라인 계산 기준 |
| player | PlayerData | |
| heroes | List&lt;HeroData&gt; | 생존 영웅 |
| memorial | List&lt;MemorialEntry&gt; | 사망 영웅 (HeroData 스냅샷 포함) |
| hallOfFame | List&lt;HallOfFameEntry&gt; | 은퇴 영웅 (HeroData 스냅샷 포함) |
| memorial | List&lt;MemorialEntry&gt; | 추모관: 영구 사망 영웅 (Phase 3 2단계) |
| clearedStageIds | List&lt;string&gt; | 한 번이라도 클리어한 단계 id. C7: 여기 있는 위험 단계는 영구 사망 없음 (Phase 3 3단계) |
| parties | List&lt;PartyData&gt; | |
| inventory | InventoryData | |
| baseData | BaseData | |
| relationships | List&lt;RelationshipData&gt; | (MVP-1 이후) |
| dungeon | DungeonProgress | |
| rngSeed | int | 선택: 재현성 |

## PlayerData
`name`, `createdAtUtc`, `resources: Dictionary<string,long>` (키: `gold`, `summon_stone`, `ascension_stone` …), `commandPoints`, `totalSummons`, `flags: List<string>`(튜토리얼 등)

## HeroData
| 그룹 | 필드 | 타입 | 비고 |
|---|---|---|---|
| 식별 | id | string | GUID |
| | name, gender, age | string, enum, int | |
| | originWorldId, originCountry | string | 세계 = NameTableDef id, 국가 = 표시 이름 |
| | originId | string | 이전 직업 (OriginDef) |
| | jobId | string | 현재 직업 (JobDef), 기본 `job_none` |
| | appearance | AppearanceData | 체형·얼굴·피부·헤어·색·의상 파츠 id |
| 등급 | birthStar | int 1~5 | 태생 |
| | currentStar | int 1~7 | |
| | level, exp | int, long | |
| | potential | enum F~SSS | |
| | potentialRevealed | bool | 정확한 잠재력 공개 여부 (레벨 조건 외 공개 수단용, 기본 false) |
| 능력치 | baseStats | StatBlock | STR AGI VIT INT SEN WIL LUK (현재 기본값) |
| | growthRates | StatBlock(float) | 레벨당 성장 |
| | trainingBonus | StatBlock | 훈련으로 얻은 추가치 |
| 개성 | personalityIds | List&lt;string&gt; | 1~3개 |
| | desiredJobIds | List&lt;string&gt; | 희망 직업 1~2개 (C2) |
| | fightStyle | FightStyle | 무직일 때 전투 방식 Melee/Ranged/Magic/Heal (Phase 5, 기본 Melee) |
| | jobAptitude | Dictionary&lt;string,int&gt; | 직업 id → 적성 점수 (Phase 5). 전직 후에도 기록으로 남김 |
| | talents | List&lt;TalentState&gt; | `talentId`, `discovered`(bool), `discoveredAtUtc` |
| | skillIds | List&lt;string&gt; | |
| | proficiencies | List&lt;ProficiencyEntry&gt; | `weaponType`, `value` |
| 장비 | equipment | Dictionary&lt;EquipSlot,string&gt; | ItemInstance id |
| 상태 | condition | HeroCondition | 아래 |
| 부상 | injury | InjuryState | `severity`(None/Light 경상/Heavy 중상), `recoverAtUtc`(회복 시각). 회복 시각 전에는 출전 불가 |
| | currentActivity | string | 자율 행동 id |
| | injury | InjuryState | `severity`(None/Light/Heavy), `recoverAtUtc` |
| | isAlive | bool | |
| 기록 | stats | CombatRecord | 출전 수, 처치 수, 구조한 횟수, 최초 클리어 목록 |
| | log | List&lt;LogEntry&gt; | 최근 N개(BalanceConfig) + `important` 표시는 영구 |
| | summonedAtUtc | long | |
| 전승 | inheritedAtStars | List&lt;int&gt; | 전승을 받은 등급 기록(등급당 1회 제한) |
| | mentorHeroIds | List&lt;string&gt; | 이 영웅에게 전승한 영웅 id |
| | deathAtUtc, deathCause | long, string | 사망 시 |

## HeroCondition (MVP, C9 확정: 3종)
`hp`(던전 밖에서는 최대치로 회복), `fatigue` 0~100, `stress` 0~100, `loyalty` 0~100
(MVP 이후: `satisfaction`, 정신 상태 등)

## 기타
- **StatBlock**: `str, agi, vit, intel, sen, wil, luk` (int 또는 float 버전 2종). `int` 키워드 충돌로 INT는 `intel`.
- **PartyData**: `id`, `name`, `slots: List<PartySlot>` (`heroId`, `row` Front/Back)
- **ItemInstance**: `id`(GUID), `itemDefId`, `grade`, `enhanceLevel`, `extraOptions`
- **InventoryData**: `items: List<ItemInstance>`, `capacity`
- **BaseData**: `baseLevel`, `buildings: List<BuildingState>` (`buildingId`, `level`, `assignedHeroIds`)
- **RelationshipData**: `heroIdA`, `heroIdB`(항상 A&lt;B 정렬), `affinity`, `trust`, `type`
- **MemorialEntry**: `hero: HeroData`(사망 시점 복사본), `stageId`, `epitaph`, `partyMemberIds`
- **HallOfFameEntry**: `hero: HeroData`(은퇴 시점 복사본), `retiredAtUtc`, `successorHeroId`(전승 시, 없으면 빈 값), `inheritedItems: List<string>`(전수된 항목 요약)
- **LogEntry**: `timeUtc`, `type`(enum), `textKey`, `args: List<string>`, `important` — 문장 대신 텍스트 키+인자 저장(용량·현지화)
- **DungeonProgress**: `highestClearedStage`, `firstClearedStageIds`

## 저장 형식 메모
- enum(성별·잠재력 등)은 숫자가 아니라 글자로 저장한다 (`"potential": "SS"`). 순서를 바꿔도 저장 파일이 깨지지 않는다.
- 자원 키는 `ResourceIds`(gold, summon_stone, ascension_stone). PlayerData `totalSummons` 구현(Phase 2).
- **MemorialEntry**: `hero: HeroData`(사망 시점, isAlive=false·deathAtUtc·deathCause="battle"), `stageId`, `diedAtUtc`, `partyMemberIds`(함께 출전한 영웅), `epitaph`(추모 문구, 선택)
- Phase 3 2단계: `HeroData.injury`, `SaveData.memorial` 추가 — 필드 추가만이라 마이그레이션 없음(옛 저장 파일은 기본값으로 불러옴, 테스트로 확인), version 1 유지
- SaveData `hallOfFame` 구현(Phase 2 2단계). HallOfFameEntry의 `successorHeroId`·`inheritedItems`는 Phase 6 전승에서 사용.
- Phase 2 1단계 구현 상태: HeroData는 식별·등급·능력치·개성·상태(condition)·isAlive·summonedAtUtc·사망 정보까지 구현. appearance·skillIds·proficiencies·equipment·injury·기록·전승 필드는 해당 Phase에서 추가.

## 정의 데이터 (ScriptableObject, `Assets/_Project/GameData/`)
공통(DefinitionBase): `id`, `displayName`, `description`
| 종류 | 폴더 | 주요 필드 |
|---|---|---|
| OriginDef 출신 | Origins | `birthStar`, `statWeights`(7종 비중), `startingJobId`, `preferredJobIds` |
| JobDef 직업 | Jobs | `role`(None/Tank/Melee/Ranged/Caster/Healer), `tier`(0 무직, 1 1차, 2+ 상위), 전투: `attackRange`, `damageType`(Physical/Magic), `skillId`, 전직 적성(Phase 5): `aptitudeStyle`, `aptitudeMetric`(HitsLanded/HitsReceived/Heals), `aptitudePerAction`, `aptitudeRequired` |
| SkillDef 스킬 | Skills | `effect`(Damage/Heal/Taunt), `target`(CurrentEnemy/EnemyLowestHp/AllyLowestHpRatio/Self), `damageType`, `cooldown`, `range`, `power`, `areaRadius`, `duration` |
| StageDef 단계 | Stages | `stageNumber`, `dangerous`(위험 단계: 최초 클리어 전 영구 사망), `partySize`, `monsterIds`(같은 id 여러 번 = 여러 마리), `missionType`(Annihilation 섬멸 / BossHunt 보스 토벌), `monsterHpMultiplier`·`monsterAttackMultiplier`(일반 몬스터만), `expReward`(승리 시 영웅당), `goldReward`(승리 시), `firstClearGold`, `firstClearSummonStones`. 해금 = 앞 번호 단계 클리어(저장 필드 없음, clearedStageIds로 판단) |
| MonsterDef 몬스터 | Monsters | `role`, `isBoss`, `maxHp`, `attack`, `damageType`, `physicalDefense`, `magicDefense`, `attackInterval`, `attackRange`, `moveSpeed`, `accuracy`, `evasion`, `critChance`, `skillId`, 보스 페이즈 `enrageHpRatio`(0 = 없음)·`enrageAttackMultiplier`·`enrageIntervalMultiplier`·`enrageSkillId` |
| PersonalityDef 성격 | Personalities | `weight`, `exclusiveWithIds`(함께 가질 수 없는 성격) |
| TalentDef 재능 | Talents | `isPositive`, `weight`, 발견(Phase 5): `discoveryTrigger`(TalentTrigger), `triggerThreshold`, `discoveryChance`, 효과: `maxHpRatio`, `physicalAttackRatio`, `magicAttackRatio`, `critChanceBonus`, `evasionBonus`, `lowHpAttackRatio`/`lowHpThreshold`, `rescueTimeBonus`, `commandPointsBonus`, `aptitudeRatio`/`aptitudeJobIds`, `lateGrowthFromLevel`/`lateGrowthMultiplier` |
| NameTableDef 이름표 | Names | 세계 하나: `countries`, `maleNames`, `femaleNames`, `familyNames`, `familyNameFirst` |
| SummonRateTable 소환 확률 | Summon | `starRates`(1성부터 %) — `summon_mvp`, `summon_standard` |

MVP 기본값은 `MvpDataSet.cs`에 있고, 메뉴 **LastArk > MVP 데이터 생성**으로 에셋이 만들어진다(이미 있는 파일은 덮어쓰지 않고, 나중에 추가된 빈 필드만 채움 — 예: Phase 2에 만든 직업의 전투 설정). 에셋을 추가·삭제하면 **LastArk > 데이터베이스 갱신**.

## 정의 데이터 ID 규칙
`{종류}_{영문소문자}` — 예: `job_swordsman`, `talent_sword_genius`, `pers_diligent`, `stage_001`, `mon_fallen_knight`, `item_iron_sword`
