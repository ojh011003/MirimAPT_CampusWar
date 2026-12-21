# 전체 구현 체크리스트

초기 점검은 main 50b778b 저장 파일 기준이다. 이후 메인 메뉴 관련 행은 Unity 6000.7.1f1 URP Play Mode 검증 결과를 반영했다.

상태 표기: `[x]` 완료(현재 대상에서 구현·연결 및 동작 검증), `[~]` 부분 완료, `[ ]` 미구현, `[?]` 검증 필요, `[-]` 후순위.

## 기준과 주요 발견

- `ProjectSettings/EditorBuildSettings.asset`에 MainMenu → MirimV4 → SampleScene 순으로 등록했다. 메뉴에서 순찰 진입까지 확인했다. 다른 항목의 시작 씬 관련 미검증 설명은 초기 점검 당시 기록이다.
- 원격 `origin/codex/a-start`는 main과 별도이며 단계 3으로 표시되어 있다. 그 브랜치의 변경은 이 체크아웃에 적용되지 않았다. 해당 작업의 로컬 미커밋 파일은 볼 수 없으므로 관련 항목은 미구현 확정 대신 검증 필요로 분류했다.
- 담당은 TEAM_PLAN 기준 A=게임 통합, B=환경 아트, C=캐릭터 아트로 썼다. 세션/커밋의 실제 작성자와 현재 개인 로컬 상태는 확인할 수 없다.

## 플레이어 시스템

근거 파일: `Assets/Game/Player/Patrol.cs` (`Patrol`), `Assets/Game/Player/FirstPersonGuard.cs` (`FirstPersonGuard`), `Assets/Game/Core/GameSignals.cs`. 씬 내 연결과 현재 빌드 실행은 미검증.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| WASD 이동 | [?] | A | `Patrol.Update`에 입력·CharacterController 코드 존재. 활성 시작 씬에는 플레이어 없음. 플레이 가능한 씬에 연결해 왕복 검증. |
| 마우스 시점 조작 | [?] | A | `Patrol.Update`에 마우스 delta와 pitch 제한 존재. 실제 시점 동작 미검증. |
| E 상호작용 | [?] | A | Raycast 대상·행동 전송 코드 있음. 현재 시작 씬 연결 미확인. |
| F 손전등 ON/OFF | [?] | A | `Patrol`이 Spot Light 생성·F 토글. 씬 실행 검증 미실시. |
| 벽 및 오브젝트 충돌 | [?] | A/B | CharacterController·맵 자산 존재. 현재 시작 씬에서 충돌 미검증. |
| 대화 중 이동 및 시점 제어 | [?] | A | `NightShift`가 `GameSignals.LockInput` 호출. UI와 플레이어가 같은 씬에서 잠금·복구하는지 미검증. |
| 상호작용 가능 대상 표시 | [?] | A | Patrol `OnGUI`에 조준·대상 안내 있음. 실제 대상별 표시 미검증. |

## 맵 및 환경

관련 경로: `Assets/Scenes/MirimV4.unity`, `Assets/World/MirimV4.prefab`, `Assets/World/Models/`, `Assets/World/Patrol01/`, `Assets/World/Sort01/`, `Assets/World/Interiors01/`, `Assets/World/Opening/`, `Assets/World/Exterior01/`, `Assets/EnvironmentArt/`. MirimV4 통합 검증은 STATE에 일부 기록되어 있으나 현재 첫 씬은 MainMenu.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| 아파트 외부 | [~] | B | V4 메시·Exterior01 자산 및 STATE의 렌더 기록 존재. 현 빌드 시작 씬과 통합되지 않음; 현재 실행 설정에서 검증 필요. |
| 경비실 | [x] | A/B | Assets/Scenes/MirimV4.unity, Assets/World/GuardFinish01. MainMenuPreview URP Play에서 경비실 외관·내부 31개 렌더러, 추가 충돌체 0, CCTV 6개 출력과 의자 CanSit 확인. ArtSource/GuardFinish01/After1.png. Desk02 소품 교체 후 ArtSource/Desk02/Validate.cs로 Shop·Intercom 판정 확인. 부적 구매와 실제 키 조작은 별도 검증. |
| 아파트 복도 | [?] | A/B | V4/Interior 자산 존재. 실제 플레이 이동 경로로 미검증. |
| 놀이터 | [?] | B | 외부 시설·충돌 기록 일부 있음. 활성 씬에서 시야·충돌 미검증. |
| 지하 주차장 | [?] | A/B | V4와 Garage 모델 및 차 키 민원 코드 존재. 시작부터 정상 도착·복귀 검증 필요. |
| 기계실 | [?] | A/B | 공간·문·상태 코드/에셋 존재. 현재 빌드 씬에서 진입·연출 미검증. |
| 차량 및 차 키 배치 | [?] | A/B | 차량 프리팹과 V4 맵 기록 존재. 키 가시성·탐색 플레이 미검증. Assets/World/CarKey01/MirimCarKey.prefab 독립 제작, 미리보기에서 재질 10개 확인. 요청대로 씬 미배치. |
| 택배 상자 배치 | [x] | A/B | Assets/World/Desk02/Resources/DeskParcel.prefab, Assets/Game/Interaction/V4ShiftStations.cs. MainMenuPreview MirimV4 Play에서 책상 상자 렌더 및 조준 시 PickupParcel 판정 확인. 배달 민원 완주와 빌드는 미검증. |
| 조명 및 야간 환경 | [?] | A/B | `PatrolWeather`, `Monsoon`, 조명 자산 존재. STATE는 통합 플레이 검증 중단을 기록. 현재 시작 씬 렌더 미검증. |
| NPC 스폰 위치 | [?] | A | `ShiftEscort`, 리소스 설정 존재. 런타임 씬 배치 미검증. |
| NPC 이동 경로 | [?] | A | waypoint 이동 코드와 STATE의 사본 Play Mode 기록 있음. 현재 활성 시작 씬에서 미검증. |
| 맵 충돌 및 이동 검증 | [?] | A/B | MirimV4·DummyDemo 사본에 대한 기존 왕복/충돌 기록 일부 있음. 현재 build scene과 최신 상태 기준 재검증 필요. |

## 캐릭터 모델링

관련 경로: `Assets/ActorArt/Prefabs/`, `ArtSource/Actors/`, `Assets/Game/Player/GuardAppearance.cs`, `Assets/Game/NPC/EscortModels.cs`.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| 아저씨 모델 | [?] | C | Resident 프리팹/원본 존재. 게임 내 아저씨 인스턴스와 모델 연결을 현재 씬에서 확인하지 못함. |
| 할머니 모델 | [?] | C | ResidentGrandmother 프리팹 및 에셋 존재. 현재 빌드 씬 적용 여부 미검증. |
| 귀신 본체 모델 | [?] | C | GhostRevealed 프리팹과 원본/QA 기록 존재. 게임 Reveal 연결은 미검증. |
| 의상 및 텍스처 | [?] | C | 모델 원본·재질·맵 및 비교 렌더 존재. 현재 씬 렌더/임포트 상태 재검증 필요. |
| 리깅 | [?] | C | STATE의 별도 URP 검사 기록은 있으나 현 씬·현 임포트 설정 검증은 아님. |
| Idle 애니메이션 | [?] | C | 원본/QA 애니메이션 검사 자료 있음. 실제 주민 인스턴스 연결 미검증. |
| 걷기 애니메이션 | [?] | C | 원본/QA 자료 있음. `ShiftEscort` Animator 연결과 실제 플레이 미검증. |
| Unity 임포트 | [?] | C | 프리팹·FBX 추적됨. 현재 Unity 편집기 임포트/콘솔 상태는 이번에 열지 않아 확인 불가. |
| 캐릭터별 프리팹 | [~] | C | Guard, Resident, ResidentAlt, ResidentGrandmother, GhostDisguised, GhostRevealed 존재. 각 캐릭터의 게임 씬 연결 및 빌드 포함은 미확인. |

## NPC 행동 시스템

관련 코드: `Assets/Game/NPC/ResidentRoutine.cs`, `ResidentRoutineSettings.cs`, `ShiftEscort.cs`, `Assets/Game/Core/NightShift.cs`.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| 주민별 등장 조건 | [?] | A | ShiftEscort/상태 전환 코드 존재. 시작 씬 내 조건별 실동작 미검증. |
| 주민별 퇴장 조건 | [?] | A | Dismiss/귀가 경로 코드 존재. 씬에서 잔류·중복 생성 여부 미검증. |
| 민원인과 일반 주민 상태 구분 | [?] | A | `Mission`, `ShiftStage`, `ResidentRoutine` 존재. 전체 상태 연결 미검증. |
| 일반 주민 일상 상호작용 | [?] | A | Greet/Talk와 반복 대사 코드·STATE 기록 존재. 현 빌드 실행 미검증. |
| 민원인 목적지 이동 | [?] | A | ShiftEscort waypoint 이동 코드 및 사본 검사 기록 존재. 현 빌드 미검증. |
| 플레이어 동행 여부 확인 | [?] | A | NearPlayer/AtDoor/AtDelivery 코드 존재. 최신 씬 실제 흐름 미검증. |
| 플레이어가 멀어지면 대기 | [?] | A | waiting 상태·STATE의 뒤처짐 검증 기록. 현재 빌드에서 미검증. |
| 민원 완료 후 행동 전환 | [?] | A | 상태 적용 후 Follow/Dismiss 코드 있음. 빌드 시작 씬 흐름 미검증. |
| 귀신 위장 상태 | [?] | A/C | GhostDisguised 자산·민원 코드 존재. 현재 씬 연결 미검증. |
| 귀신 본체 전환 및 소멸 | [?] | A/C | VFX와 프리팹, Cue/상태 코드 존재. 게임 씬의 완전한 전환·소멸 미검증. |

## 대화 시스템

관련 파일은 Assets/Game/UI/Dialogue, Assets/World/Resources/DialogueVoices.asset, Assets/Game/Core/NightShift.cs 및 ShiftCanvas.cs다. Unity Play Mode 검사 결과는 Logs/DialogueQA.txt와 Docs/STATE.md에 기록했다. TTS 제작은 후순위다.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| 상황별 대사 스크립트 총합본 연동 | [ ] | A | 기획 초안은 있으나 총합본을 런타임 데이터와 연결한 증거 없음. |
| 캐릭터별 대사 데이터 | [~] | A | DialogueSet 구조와 NightShift 내 일부 하드코딩 대사 존재. 실제 키별 ScriptableObject 데이터/호출 연결 미확인. |
| 상황별 대사 출력 | [?] | A | UI 및 대사 코드 존재. 시작 씬에서 표시 확인 미실시. |
| 일상 대화 | [?] | A | ResidentRoutine.Talk 및 NightShift 일상 문장 존재. 현재 빌드 미검증. |
| 민원 접수 및 진행 대사 | [?] | A | 택배·아저씨 민원 문장 코드 존재. 전체 단계별 동작 미검증. |
| 반복 상호작용 대사 | [?] | A | 일상 반복 및 상태 가드 코드 존재. 연타·재호출 미검증. |
| 타이핑 효과 | [x] | A | ShiftCanvas와 DialoguePlayback에서 할머니 인터폰 4자 → 41자, 문장부호 지연 확인. |
| 임시 띠리리리 효과음 | [x] | A | DialoguePlayback의 절차 합성음 2~3자 간격, 공백·쉼표 무음, 완료·스킵 정지 확인. |
| 캐릭터별 효과음 피치 | [x] | A | DialogueVoices.asset 5종 피치·변동 및 차 키 아저씨와 주민 동일 프로필 확인. |
| 대사 스킵 및 다음 대사 | [x] | A | NightShift 가상 E 두 단계, 동일 프레임 중복 방지, 버튼 콜백과 택배 수령 전환 확인. |
| 추후 TTS AudioClip 교체 구조 | [x] | A | DialogueVoices.recordings에 런타임 합성 시험 클립 등록, 우선 재생과 스킵, 미등록 대체 통과. |

## 민원 시스템

관련 코드: `Assets/Game/Core/NightShift.cs`, `NightShiftState.cs`, `Assets/Game/NPC/ShiftEscort.cs`; 검증 보조: `Assets/Game/Editor/Tests/ValidateNightShift.cs`.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| 민원 발생 및 접수 | [?] | A | Intercom/Spawn 상태 경로 코드 존재. 활성 씬 연결 미검증. |
| 민원 수락 및 거절 | [~] | A | 단계별 입력 제한은 있음. 명시적 수락/거절 UI와 전체 복구 경로는 미확인. |
| 민원 진행 상태 관리 | [?] | A | NightShiftState stage/missions 구현. 관련 기존 검사 기록 있으나 현 시작 씬 미검증. |
| 택배 민원 | [?] | A | 수령·배달·보상 코드 및 STATE의 사본 검사 기록 존재. 현재 빌드 미검증. |
| 차 키 분실 민원 | [?] | A | 주민 유도·기계실·퇴마 흐름 코드 존재. 현재 활성 씬 완주 미검증. |
| 민원 완료 조건 | [?] | A | Apply/EndCarKey 상태 판정 존재. 통합 종료 경로 미검증. |
| 민원 실패 및 중단 처리 | [?] | A | EndCarKey/timeout 경로 존재. 결과·재접수 규칙 검증 필요. |
| 민원 중복 발생 방지 | [?] | A | 단계·전이 프레임 guard 존재. 반복 입력 전체 검증 필요. |
| 민원 완료 보상 지급 | [?] | A | Normal mission에 100 지급 코드 있음. 한 번만 지급·실제 UI 표시 미검증. |

## 코인 및 부적 시스템

관련 코드: `Assets/Game/Core/NightShiftState.cs`, `NightShift.cs`, `ShiftCanvas.cs`.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| 코인 보유량 관리 | [?] | A | State.Coins 존재. 현 실행에서 초기값·HUD 미검증. |
| 민원 완료 시 코인 지급 | [?] | A | Reward=100 및 완료 코드 존재. 연타 방지·실행 검증 필요. |
| 경비실 부적 구매 | [?] | A | CharmPrice=100, Shop 처리 있음. 현 씬 상호작용 미검증. |
| 코인 부족 처리 | [?] | A | InsufficientCoins 반환/UI 문구 있음. 플레이 검증 미실시. |
| 부적 보유량 관리 | [?] | A | Charms 상태 존재. 화면 및 재시작 검증 필요. |
| 부적 사용 및 소모 | [?] | A | UseCharm 코드 존재. 정상·귀신 각각의 씬 판정 미검증. |
| 부적 사용 가능 대상 판정 | [?] | A | 단계 상태 검사 존재. 정상 주민/귀신 오판 플레이 미검증. |

## 귀신 및 퇴마 시스템

관련 코드: `NightShift.cs`, `NightShiftState.cs`, `ShiftEscort.cs`, `Assets/Game/HorrorEvents/Effects/NightVFX.cs`, `Assets/ActorArt/Prefabs/`.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| 차 키 단서 | [?] | A | KeySeen enum/민원 자산 있음. 현재 코드의 실제 키 시선 판정 및 대사 연동을 확인할 필요. |
| 그림자 이상 단서 | [?] | A | 관련 환경/렌더 자산은 있으나 현재 씬 판정 검증 미확인. |
| 발소리 이상 단서 | [?] | A | 합성 발소리 자료 및 zone 신호 존재. 귀신/주민 비교 플레이 미검증. |
| 대사 모순 단서 | [?] | A | NightShift 차 키 대사의 층수 불일치 존재. 플레이어가 관찰 가능한 흐름으로 미검증. |
| 기계실 유도 | [?] | A | ShiftEscort 경로 코드 및 사본 기록. 활성 빌드 미검증. |
| 귀신 정체 공개 | [?] | A | Reveal cue/state 코드와 VFX 데모 존재. 실제 게임 연결 미검증. |
| 귀신 모델 전환 | [?] | A/C | GhostDisguised/Revealed 프리팹·검사 기록 있음. 최신 통합 씬에서 전환 미검증. |
| 정체 공개 전 퇴마 | [?] | A | FindCarKey 단계 UseCharm 처리 있음. 실제 입력·보상·결말 미검증. |
| 정체 공개 후 퇴마 | [?] | A | Assets/Game/HorrorEvents/MachineRoom의 MachineRoomScare와 ExorcismChallenge. 입력 판정 단위 검사 통과. 변신 이후 물리 입력과 카메라는 미검증. |
| R 및 방향키 대응 타이머 | [~] | A | DECISIONS의 최신 규칙을 적용. MissionRegression에서 R 입력 1초, 방향키 8개 2초의 경계와 순서, 오입력 검사 통과. 실시간 화면과 키 입력은 미검증. |
| 퇴마 성공 및 귀신 소멸 | [?] | A | Exorcised cue 및 VFX 기능 존재. 전체 장면에서 소멸 완료 미검증. |
| 대응 실패 시 사망 | [?] | A | Expired→Death/Result 코드 있음. 실제 시간 초과 및 사망 결과 미검증. |
| 전체 귀신 퇴마 여부 확인 | [ ] | A | 상태는 Exorcisms 수를 보유하지만 전체 민원 집계/클리어 판정 증거 없음. |

## UI 및 UX

관련 코드: `Assets/Game/UI/ShiftCanvas.cs`, `NightShift.cs`, `Assets/Game/Player/Patrol.cs`. UI는 런타임 생성 코드이나 현 시작 씬 연결은 확인되지 않음.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| 메인 메뉴 | [x] | A | `Assets/Scenes/MainMenu.unity`, `Assets/Game/UI/MainMenuController.cs` 및 `Assets/World/Resources/MirimNightTitle.png`. 4K 렌더, 제목 고정, 반투명 버튼 강조, 순찰 HUD 미표시와 종료 버튼의 Play Mode 종료 확인. `Logs/NightTitle.png`. 게임 시작 시 Opening.cs의 방문 프롤로그 자동 요청 추가. 컴파일 확인, 버튼 입력 재검증 대기. |
| 게임 시작 버튼 | [x] | A | `Assets/Game/UI/MainMenuController.cs`에서 MirimV4 순찰 진입, 메뉴 제거와 인터폰 HUD 활성 확인. `Logs/MenuProbe.txt`. |
| 조작법 안내 | [?] | A | Patrol의 시작 힌트 문자열 존재. 실제 빌드 노출·가독성 미검증. |
| 조준점 | [?] | A | Patrol.OnGUI에 조준점 코드 있음. 현재 시작 씬에는 플레이어 없음. |
| 상호작용 안내 | [?] | A | Patrol.OnGUI 대상별 안내 코드 있음. 실제 연결 미검증. |
| 대화창 및 화자 이름 | [x] | A | MirimV4 할머니 · 택배 민원 렌더 확인. Logs/DialogueTyping.png. |
| 현재 민원 목표 | [?] | A | NightShift HUD 상태별 텍스트 존재. 미검증. |
| 보유 코인 표시 | [?] | A | NightShift.Stats/HUD 존재. 미검증. |
| 보유 부적 표시 | [?] | A | NightShift.Stats/HUD 존재. 미검증. |
| 퇴마 대응 시간 표시 | [?] | A | Timer UI 호출 있음. 실제 표시 미검증. |
| 일시정지 메뉴 | [~] | A | Assets/Game/UI/PauseMenu.cs, NightShift.cs, Editor/ShiftPlaySmoke.cs. 분리 브랜치 MirimV4 Play에서 Escape 호출로 정지와 재개, 시간 배율 0과 1, 재개 프레임 입력 차단 확인. 물리 키와 마우스 입력, 블러, 메인 메뉴 복귀는 추가 검증 필요. |
| 메인 메뉴 설정 슬라이더 | [x] | A | `Assets/Game/UI/MainMenuController.cs`에서 감도 드래그, 음량 68%, 뒤로, 순찰 진입 후 메뉴 재로드 시 저장값과 AudioListener.volume 확인. `Logs/MenuSliders.png`. |
| 결과 화면 | [?] | A | NightShift Result 페이지 구현. 빌드 씬에서 결과 도달 미검증. |
| 다시 시작 및 종료 | [~] | A | 결과에서 씬 재로드 코드 있음. 종료 버튼은 확인되지 않음; 독립 실행 재시작 검증 필요. |

## 사운드 및 공포 연출

관련 경로: `Assets/Game/Audio/PatrolAmbience.cs`, `Assets/World/Opening/`, `Assets/Weather01/`, `Assets/NightVFX/`, `ArtSource/Audio01/`. 게임 전체 사운드 재생 검수 증거는 제한적.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| 아파트 야간 환경음 | [?] | A | 합성 소스·PatrolAmbience 존재. 최신 빌드에서 루프·음량 미검증. |
| 플레이어 발소리 | [?] | A | 합성 발소리 자료와 런타임 코드 일부 존재. 실제 표면별 재생 미검증. |
| 주민 발소리 | [?] | A | 합성 자료 존재. 주민 동행 중 재생·믹스 미검증. |
| 손전등 효과음 | [ ] | A | F 토글은 있으나 소리 연결 확인 안 됨. |
| 상호작용 효과음 | [ ] | A | 동작 Cue와 효과음 재생 연결 증거 없음. |
| 부적 사용 효과음 | [?] | A | NightVFX Cue 존재. 오디오 재생 연결 및 청취 검증 필요. |
| 귀신 등장 효과음 | [?] | A | 오프닝 음원/연출 코드 존재. 민원 Reveal에 연결됐는지 미검증. |
| 귀신 소멸 효과음 | [?] | A | 합성/VFX 자산 존재. 게임 연결·청취 미검증. |
| 조명 깜빡임 | [x] | A/B | Assets/Game/HorrorEvents/Environment/GuardLamp.cs, Assets/Game/HorrorEvents/Environment/PatrolWeather.cs. MirimV4 URP Play에서 약한 관 0.824→0.478, 정상 관 3.2 유지, 모의 전원 차단 시 두 관 0. ArtSource/GuardLamp01/Validate.cs 및 After0.png. |
| 공간별 리버브 | [ ] | A | Audio Reverb Zone 등 실제 연결을 확인하지 못함. |
| 사망 연출 | [?] | A | Death Cue/Opening 계열 연출 존재. 민원 타임아웃 연결·실행 미검증. |

## 게임 진행 및 엔딩

관련 코드: `Assets/Game/Core/NightShift.cs`, `NightShiftState.cs`, `Assets/Game/Player/Patrol.cs`.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| 게임 시작 초기화 | [?] | A | 상태 객체 기본값 및 GameSignals 구독 초기화 존재. 시작 씬·재시작 검사 필요. |
| 민원 발생 순서 관리 | [?] | A | Parcel→Resident→CarKey 상태 순서 구현. 현 빌드 완주 미검증. |
| 게임 진행 상태 관리 | [?] | A | NightShiftState 구현. 현재 시작 씬 연결 미확인. |
| 클리어 조건 판정 | [ ] | A | 코드에는 퇴마/결과는 있으나 정상 업무 포함 전체 클리어 판정 증거가 부족함. |
| 사망 조건 판정 | [?] | A | 제한 시간, 오입력 실패와 EndCarKey(false)의 종료 상태는 따로 검증. 실제 공격과 결과 표시 연결은 미검증. |
| 정상 엔딩 | [ ] | A | 결과 화면은 있으나 승리 구분 및 전체 클리어 도달 확인 없음. |
| 사망 엔딩 | [?] | A | Result 화면의 사망 문구·Death cue 존재. 플레이 미검증. |
| 재시작 시 데이터 초기화 | [?] | A | 씬 reload 코드 사용. 실제 재시작 및 상태 초기화 미검증. |

## 통합 및 빌드

근거: `ProjectSettings/EditorBuildSettings.asset`, `Assets/Scenes/SampleScene.unity`, `Assets/Scenes/MirimV4.unity`, `Assets/Scenes/DummyDemo.unity`, `Docs/STATE.md`, `TEAM_PLAN.md`.

| 항목 | 상태 | 담당 | 실제 검증 및 미완료 사유 / 추가 작업 |
|---|---|---|---|
| 캐릭터와 맵 통합 | [?] | A/B/C | 통합 자산/씬과 과거 검사 기록 존재. 전체 캐릭터 연결 미검증. |
| 플레이어와 NPC 상호작용 연결 | [?] | A | 입력/주민/상태 코드 존재. 현 시작 씬에 연결 안 됨. |
| 민원과 대화 연결 | [?] | A | Assets/Game/Missions의 Parcel, Resident, CarKey에서 민원별 규칙과 대화 처리 분리. Play에서 택배 감사 화면 입력 잠금 확인. 전체 대사 및 실제 동행 미검증. |
| 코인 및 부적 연동 | [~] | A | Assets/Game/Editor/Tests/ShiftPlaySmoke.cs에서 배달 보상 100, 책상 구매 후 부적 1, 차 키 퇴마 1 확인. Apply 직접 호출로 거리 판정과 물리 입력은 생략. |
| 귀신 및 엔딩 연동 | [?] | A | VFX·상태 코드 존재. 정상/사망 전체 경로 미검증. |
| 처음부터 엔딩까지 플레이 테스트 | [ ] | A | MainMenu에서 순찰 진입까지만 확인. |
| 진행 불가 버그 확인 | [ ] | A | 현재 빌드 대상에 대한 종단 플레이 시험 미실시. |
| 콘솔 오류 확인 | [?] | A | 과거 SearchDatabase 예외는 FinalModulesPlay에서 재현되지 않음. 실외 빗소리 필터 생성 순서 수정 후 연결 검사 통과. 장시간 수동 플레이는 미검증. |
| Windows 빌드 | [x] | A | Assets/Game/Editor/Tests/ShiftRegression.cs에서 MainMenu, MirimV4 포함 Windows x64 빌드 성공. 모듈화 버전 전체 플레이는 미검증. |
| 다른 PC에서 빌드 실행 확인 | [ ] | A | 확인 기록 없음. |
| 시연 영상 촬영 | [ ] | A | 게임 완주 시연 영상 기록 없음. |
| 최종 기획서 정리 | [~] | A | Docs 기획·시나리오 문서는 존재하나 코드/씬과 차이 정리 미완료. |
| 제출 | [-] | A | 현재 요청 범위의 구현 대상에서 제외; 사용자가 출품 작업으로 지정하지 않음. |

## 후순위 구현

각 항목은 사용자 지정대로 후순위로 집계했다.

| 항목 | 상태 | 담당 | 경로/검증 및 다음 작업 |
|---|---|---|---|
| 아줌마 캐릭터 및 민원 | [-] | A/C | 현재 요구 범위 밖. |
| 정상 주민 오인 퇴마 | [-] | A | CASE에는 제안 규칙이 있으나 후순위 지정 유지. |
| 감봉 시스템 | [-] | A | 설계 제안만 존재. |
| 해고 시스템 | [-] | A | 설계 제안만 존재. |
| 주민 자유 배회 | [-] | A | 일부 할머니 일상 루틴 기록이 있으나 전체 자유 배회는 후순위 취급. |
| OpenAI TTS 캐릭터별 더빙 | [-] | A | Tools/Voice 샘플은 있으나 완성 더빙은 후순위. |
| 귀신 및 민원 추가 | [-] | A | 시나리오 기획은 있지만 추가 구현은 후순위. |
| 단서 랜덤화 | [-] | A | 기획 제안만 존재. |
| 추가 공포 연출 | [-] | A | 현재 요청 목록 외 확장은 후순위. |

## 집계 및 우선순위

집계는 위 필수 기능 표의 항목만 대상으로 하며 후순위 9개를 제외한다. `[x]`만 완료로 세고, 부분 완료·검증 필요는 구현률 분자에 넣지 않는다. 이 체크리스트의 기능 행 기준 집계는 다음과 같다.

| 분류 | 항목 수 |
|---|---:|
| 필수 기능 전체 | 123 |
| 완료 `[x]` | 13 |
| 부분 완료 `[~]` | 9 |
| 미구현 `[ ]` | 11 |
| 검증 필요 `[?]` | 90 |
| 후순위 `[-]` | 9 |
| 필수 기능 구현률 | 10.57% (13 ÷ 123) |

### 우선순위 TOP 5

1. A: Windows 빌드에서 메뉴를 열고 게임 종료로 프로세스가 닫히는지 확인한다.
2. A: 현재 기준 씬에서 초기화부터 택배·상점·주민·차 키·퇴마/중단·결과·재시작까지 실제 Play Mode 종단 경로를 검증한다.
3. A/B: 기준 맵의 충돌·이동·기계실/차 키/택배 상호작용·NPC 경로를 한 씬에서 회귀 검증한다.
4. A/C: 주민·귀신 외형, Animator, Reveal 교체 및 대사/상태 이벤트의 씬 참조를 확인한다.
5. A: 기준 씬만 포함한 최신 Windows 빌드를 만들고 오류/경고 및 편집기 밖 실행을 확인한다.

### 팀원별 남은 작업

- A(게임/통합): Inspector·이벤트 연결 확인, 종단 Play Mode 및 회귀 검증, 현재 상태로 Windows 빌드, 대화 데이터 연결과 전체 클리어 판정 확인.
- B(환경/소품): 통합 기준 씬에서 외부·경비실·복도·놀이터·주차장·기계실 외형과 충돌/키·택배 위치를 확인하고 누락을 보완. 이번 체크아웃만으로 B 로컬 작업 진행 상태는 확정할 수 없음.
- C(캐릭터): 통합 기준 씬에서 주민/귀신 프리팹·재질·리깅·Idle/Walk·본체 교체를 확인. 이번 체크아웃만으로 C 로컬 작업 진행 상태는 확정할 수 없음.

## 점검 한계 및 재개 한 가지

Unity MCP 도구를 사용할 수 없었고 편집기 상태·Inspector의 미저장 값은 확인하지 않았다. 이번 점검은 현재 `main` 체크아웃의 저장 파일만 대상으로 했으며 별도 팀원 clone/worktree, 원격 브랜치의 미푸시 커밋, Unity Play Mode, 콘솔, 빌드 실행은 확인하지 않았다. 따라서 해당 기능은 미구현으로 단정하지 않고 검증 필요로 분류했다.

다음 한 가지는 MainMenu에서 시작해 순찰을 완주하는 것이다.
