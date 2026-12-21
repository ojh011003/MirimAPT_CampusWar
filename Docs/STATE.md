# 작업 현황

이 파일은 여러 세션이 공유하는 현재 상태다. 초기값은 미확인이다. 이 문서를 설치했다는 이유로 프로젝트를 새로 만들거나 기존 작업을 초기화하지 않는다.

## 민원 및 공포 이벤트 모듈화

- 일반 개발. 기준 b876258, 직전 리팩토링 ebcfcef, 작업 브랜치 codex/refactor-mirim-v4. 병합 대상 로컬 main. 기존 스크립트 55개의 .meta GUID 일치 확인.
- Assets/Game/Missions에서 택배, 분리수거장 문 확인, 차 키 분실 규칙과 현장 처리를 분리했다. HorrorEvents에서 프롤로그, 기계실, 환경과 시각 효과를 나눴다. 등록 위치는 DECISIONS의 민원 및 공포 이벤트 분리 항목을 참조한다.
- Unity 6000.7.1f1 URP. Assets/Game/Editor/Tests의 MissionRegression이 ebcfcef에서 기록한 30개 상태와 510개 입력 결과를 재현했다. R 1초, 방향키 8개 2초, 시간 초과·오입력 판정도 통과했다.
- 분리 작업 폴더 Logs/FinalModulesPlay.log에서 ShiftPlaySmoke 통과. 상점, 일시정지, 세대 문 상태, 실외 빗소리 필터, 프롤로그 시작과 종료, 주민 동행 활성화 복구, 직접 Apply 호출에 따른 보상·구매·주민 등장·퇴마 신호와 결과 상태를 검사했다. 배치에서는 블러 캡처를 건너뛴다.
- 분리 작업 폴더 Logs/FinalModulesBuild.log에 Windows x64 빌드 성공 기록. 결과는 Logs/Win64/Mirim.exe이며 Git 추적 대상에서 제외한다. 실외 빗소리 소스 생성 뒤 필터를 연결하는 순서로 고쳤다.
- 다음 확인은 메인 메뉴부터 실제 조작으로 주민 동행과 기계실 진입, 퇴마 성공 및 실패 연출, 재시작까지 진행하는 것이다. 물리 입력, 화면과 소리 품질, 전체 경로는 자동 검사만으로 확인되지 않았다.

## 분리 브랜치의 순찰 리팩토링

- 일반 개발. codex/refactor-mirim-v4 작업 트리에서만 진행. 기준 main b876258과 백업 태그 codex/backup-b876258 보존. 병합 전 MirimV4.unity의 Patrol.layout 참조를 함께 유지한다.
- Unity 6000.7.1f1 URP. PatrolMovement, PatrolLayout, V4ShiftStations, ShiftObjectives, CarKeyDialogue, MachineRoomFixtures로 분리. ShiftEscort의 귀신 등장 요청은 NightShift가 구독한다. PreviewShortcuts는 기본 키를 유지하고 MIRIM_DISABLE_PREVIEW_SHORTCUTS 정의로 1·Backspace·F8 미리보기만 끌 수 있다.
- Assets/Game/Editor/Tests/ShiftRegression.Run으로 변경 전후 민원 상태, 씬 누락 스크립트, 세대 문 108개와 연결 검사 통과. ShiftPlaySmoke.Run은 -batchmode에서 -quit 없이 실행. MirimV4에서 상점 잠금 해제, Escape 일시정지·재개, 재개 프레임 차단, 세대 문 상태 토글 통과. 물리 입력과 화면 검증은 제외.
- ShiftRegression.Build Windows x64 성공. 로컬 Logs/Build.log와 Logs/Win64/Mirim.exe. 숨김 창으로 시작과 종료 확인. MainMenu 버튼 조작 미확인. 자동 변경된 프로젝트 설정은 커밋에서 제외.
- Logs/Play.log와 Play2.log에서 UnityEditor.Search.SearchDatabase 초기화 중 ArgumentOutOfRangeException 재현. 검사 자체는 통과했으나 에디터 검색 예외는 미해결. Windows 시작 로그에 동일 예외 없음.
- 다음 검증은 Windows 메인 메뉴에서 새 게임을 시작해 택배, 부적 구매, 주민 동행, 기계실, 결말과 재시작을 한 번에 확인하는 것이다.

## 프로젝트

- 작업 구분 · 일반 개발 기본. 출품 작업은 사용자 지시와 적용 규정 확인 후 명시
- 대상 프로젝트 · 미확인. 저장소 기준 상대경로로 기록
- Unity 버전 / 렌더 파이프라인 / 시작 씬 · 미확인
- 최신 평면도 / Blender 원본 / Unity 프리팹 · 관련 작업에서 확인
- 현재 목표 / 이번 범위에서 제외한 일 · 미정

## 진행 중

### 임시 대화 음성 · 2026-12-20

- TTS 제작 후순위. [설정 및 재현](SOUND.md). Assets/Dialogue, Assets/World/Resources/DialogueVoices.asset, Assets/Game/Core/NightShift.cs 및 ShiftCanvas.cs에 적용했다. 기존 13개 원문과 민원 판정 유지. 별도 DialogueSet과 DialoguePresenter는 Unity 파일명에 맞춰 분리했다.
- Unity 6000.7.1f1 URP MirimV4 Play Mode에서 인터폰 타이핑과 전자음 재생, 가상 E로 4자 → 41자 완성 후 접수 대기 유지, 다음 E로 CollectParcel 전환, 동일 프레임 이중 진행 방지 및 버튼 콜백 확인. Logs/DialogueQA.txt, Logs/DialogueTyping.png. 다섯 음색, 위장 매핑, 공백·기호, 2~3자 간격, 자연 종료와 스킵, 코드 합성 시험 클립의 우선 재생과 미등록 대체 검사 통과. Validate Night Shift PASS.
- 실제 청취와 Windows 빌드, 모든 민원 완주는 미실시. 다음은 빗소리 속에서 인터폰과 주민 음량을 청취하고 조절한다.

- 작업명 · ESC 일시정지 메뉴 / 진행 중 / Unity 6000.7.1f1
- 목표와 완료 조건 · 플레이 중 ESC를 누르면 블러 배경의 일시정지 메뉴가 열리고 계속하기 또는 메인 메뉴 이동이 된다.
- 수정한 파일 · `Assets/Game/UI/PauseMenu.cs` 및 `.meta`, `Assets/Game/Player/FirstPersonGuard.cs`, `Assets/Game/Player/Patrol.cs`, `Docs/IMPLEMENTATION_CHECKLIST.md`
- 마지막으로 확인한 결과 · 두 플레이어 컨트롤러에 런타임 일시정지 메뉴 부착. 블러 배경 위에 메인 메뉴와 같은 종이색 글자, 코랄 포인트, 테두리 버튼, 그림자 글자 및 비네트를 적용했다. 시간 정지와 계속하기/메인 메뉴 연결 확인. Unity 에디터 실행·Play Mode 검증은 미실시.
- 실패·미검증 · 블러 캡처, 기존 대화/감시 화면과 입력 우선순위, 메인 메뉴 전환을 에디터에서 확인하지 않음.
- 다음 한 가지 · MirimV4 Play Mode에서 ESC 일시정지/재개와 메인 메뉴 복귀를 확인한다.

- 작업명 · 메인 메뉴 및 설정 · 2026-12-20 · 현재 체크아웃
- 상태 · Unity 6000.7.1f1 URP Play Mode 확인 완료. Windows 독립 실행 검증 대기.
- Assets/Scenes/MainMenu.unity, Assets/Game/UI/MainMenuController.cs. 순찰 HUD 생성 전 NightShift 비활성화, 실제 날씨 카메라 선회, 반투명 버튼과 고딕체, 붉은 강조 적용.
- Assets/World/Resources/MirimNightTitle.png와 .meta는 이 세션에서 OpenAI 이미지 생성으로 직접 만든 메뉴 전용 붓글씨다. 외부 폰트 파일을 포함하지 않았다.
- Logs/MenuBefore.png → Logs/NightTitle.png, Logs/MenuSliders.png, Logs/MenuProbe.txt. 3840×2160에서 설정, 감도 드래그, 음량, 뒤로, 시작 후 순찰 HUD 표시, 메뉴 재로드 시 감도 0.28 및 음량 68% 복원 확인. 검사 후 설정 원복. 종료 버튼으로 Play Mode 종료 확인.
- 다음 한 가지 · Windows 빌드에서 프로세스 종료와 실제 음량 청취 확인. 이번 검증은 에디터에서 수행했다.

작업마다 아래 항목을 한 묶음으로 쓴다. 담당자와 파일이 겹치면 조정하고 다른 사람의 항목은 보존한다. “계속 진행해”라는 요청에는 가장 최근의 관련 항목을 실제 변경 사항과 대조하고 다음 행동부터 진행한다.

- 작업명 · 담당 / 갱신 시각 / 브랜치 또는 기준 버전
- 상태 · 예정 / 진행 중 / 막힘 / 검증 대기 / 확인 완료
- 목표와 완료 조건 · 플레이어 관점에서 한 문장
- 수정한 파일과 편집 중인 씬 · 미저장 변경도 구분
- 마지막으로 확인한 결과 · 재현 순서, 버전과 증거 위치
- 실패·미검증 · 원인, 이미 시도한 방법, 남은 위험
- 다음 한 가지 · 시작 위치와 기대 결과

## 최근 완료

- `codex/a-start` 조작 개정 · DummyDemo에서 E 상호작용, F 손전등, Space 지상 점프, R 부적 요청. 기존 커서 잠금·숨김 유지. Unity 6000.7.1f1 Play Mode 복사본에서 택배 수령, 손전등 전환, 점프·착지, 장기 누름 1회 및 UI 입력 차단 확인. 씬 파일 변경 없음. V4는 main에 있다. 실제 커서 표시와 독립 빌드는 미검증.

- A 2단계 · `codex/a-start`. DummyDemo에 CharacterController, 1.6m 카메라, 중앙 조준점과 2.5m E 안내를 연결했다. ActionId 끝에 PickupParcel 추가. Unity 6000.7.1f1 Play Mode에서 계단·기계실 문 앞 왕복, 5종 대상 식별, 거리·벽 차단, E/F 장기 누름 1회, UI 잠금·해제, ESC·클릭 입력 상태 전환을 자동 검사했다(`Logs/StageTwoProbe.log`). 실제 마우스 포인터와 한글 가독성, 독립 빌드는 미검증. 다음은 3단계 단일 상태 관리자를 기존 신호에 연결하는 작업이다.

- A 1단계 · `codex/a-start`. Unity 6000.7.1f1에서 `Tools > MirimAPT > Build Dummy Demo`로 `Assets/Scenes/DummyDemo.unity` 생성. 경비실 바닥 0m → 반층 회전 계단참 −1.5m → 지하 −3m, 차량 하부 0.32m. 씬 재실행·재로드 후 생성 노드 255개, 미저장 씬과 사용자 루트·중첩 자식 보존, Missing Script 0개, Visual 충돌체·아트 경로·Editor 코드 의존성 없음. 양쪽 경사 충돌면 높이와 1.6m 시점의 키 고리 렌더 확인. 원본 SampleScene 해시 동일. 검사 로그 `Logs/DummyDemoFinal.log`, 렌더 `Logs/DummyDemoCarKey.png`. 실제 조작 왕복과 독립 빌드는 미검증. 다음은 2단계 플레이어·상호작용 연결 후 계단 왕복이다.

- A 0단계 · `codex/a-start` (최종 확인 `88d3c58`). 기존 GameSignals.cs와 두 .meta 보존. Unity 6000.7.1f1에서 SampleScene이 열려 있어 중복 batchmode 실행은 생략했다. 프로젝트의 Logs/Editor.log에서 스크립트 컴파일 성공을 확인했다. 생성된 Assembly-CSharp.dll로 네 이벤트의 값 전달·해제·무구독 호출, SubsystemRegistration 초기화와 재구독 검사를 통과했다. 실제 Play Mode 재진입은 미검증. 다음은 1단계 기본 도형 씬 생성 메뉴 구현과 2회 실행 검사다.

- 2026-12-20 · D05 기준으로 [팀 분업표](../TEAM_PLAN.md)와 [A 프롬프트](A_CLI.md)를 개정했다. 앞선 A의 Blender 작업은 B로 이관했다. 기본 씬·독립 빌드는 계획 단계다. 다음 작업은 A 0단계에서 미추적 Shared 파일 보존과 검증이다.

- 2026-12-20 · 일반 개발용 TEAM_PLAN과 [A 단계별 프롬프트](A_CLI.md)에 Blender MCP 모델 제작과 Unity 교체 절차 반영. 0~10단계와 문서 링크 확인. 현재 CLI 목록에서 Blender MCP 미확인. 실제 연결은 0단계에서 점검한다.

완료한 작업은 날짜·변경·검증 근거를 한 줄로 요약한다. 오래된 상세 이력은 커밋이나 별도 기록으로 연결한다. 미해결 항목은 완료 목록으로 옮기지 않는다. 대회 중에는 [Codex 활용 기록](SUBMIT.md)도 별도로 보존한다.

### 2026-12-20 · Blender 단지 v3 · 기준 fea42d0

- 사용자 치수표로 [단지 평면도·렌더·검사](../ArtSource/World/MasterPlan/Plan.md) 및 [Blender 5.3 원본](../ArtSource/World/MasterPlan/Mirim_Master.blend) 제작. 새 창에 열어 둠. 60×53m, 6층 3동, 108세대, 지하 52면. 동과 층별 컬렉션으로 분리.
- 모델에서 램프 배관과 101동 수목 간섭을 수정한 후 check.py의 치수·표본 높이 등 9,276건에서 오류 0. Cycles 조감도와 복도, 경비실 앞, 지하, 세대 시점 렌더 확인. 인물·차량 주행, 문 회전과 승강기 구동은 검증 대상에서 제외.
- 사용자가 Blender 우선 제작을 요청해 새 모델의 FBX 내보내기와 Unity 구현은 보류했다. 다음은 원본에서 주출입구와 복도 체감 크기 검토다.

### Blender 보행 검토 · 2026-12-20

[실행 파일](../ArtSource/World/MasterPlan/Walk.cmd)과 walk.py 추가. 저장된 v3 원본을 별도 Blender 5.3 창에 열어 보행 모드 실행 확인. 시작점 8곳과 경비실 앞, 101동 진입·복귀, S1 지하 왕복, 102동 2층 계단을 이동 함수로 시험했다. 실제 키별 수동 시험과 Unity 이관은 미실시. 다음은 보행 시야와 통로 폭을 직접 검토한다.

### 사운드 제작 지침 · 2026-12-20

AGENTS.md와 D07에 외부 무료 에셋 사용 보류와 사운드 전량 직접 합성 원칙을 반영했다. 음원 제작과 재생 검증은 아직 진행하지 않았다. 첫 음원 제작 시 생성 코드와 설정으로 동일한 소리를 재현할 수 있는지 확인한다.

### Blender V4 · 후면 창과 램프 가드

[보행 및 자료](../ArtSource/World/MasterPlan/Plan.md) · V4/Mirim_V4.blend. 저장된 v3를 바탕으로 108세대의 내창·외창을 분리하고 후면 순찰등과 램프 세 면 가드를 추가했다. 10,767건 검사 통과. 보행 코드로 102동 102호 진입·침실·발코니와 램프 세 방향 차단을 확인했다. V4 보행 창 실행 확인. 실제 키 입력과 모든 세대 개별 왕복은 미시험. 기존 미저장 Blender 창과 Unity는 그대로 유지했다. 다음은 보행 모드 숫자 8, 9, 0으로 가독성과 차단 상태 확인.

### Unity V4 이관과 F 상호작용 · 2026-12-20

[검증 및 재현](../ArtSource/World/UnityV4/README.md). Assets/Scenes/MirimV4.unity와 Assets/World에 저장. Blender V4의 108세대 및 중앙 현관 3곳을 F로 열고 닫는다. 경비실에서 시작하며 E 승강기, R 복귀를 지원한다. SampleScene과 빌드 목록은 유지했다. Unity 6000.7.0f1 복사본의 편집 모드에서 전 세대 통행 검사 통과, Play 모드 F 개방 및 별도 충돌체로 닫힘 정지·재개 확인. 시작 시 UnityEditor.Search 인덱싱 예외 1건, 이후 조작 검사 중 추가 오류 없음. 다음은 지정 버전 6000.7.1f1에서 본 씬을 열고 빌드 환경의 문 상호작용을 확인하는 것이다.


### 101동 야간 외부 1차 · 2026-12-20

[별도 Blender 원본](../ArtSource/World/MasterPlan/Exterior01/Mirim_Exterior01.blend) · [진입 시야](../ArtSource/World/MasterPlan/Exterior01/Approach.png) · [현관](../ArtSource/World/MasterPlan/Exterior01/Entrance.png). V4 기반 외부 시각 비교용. 직접 생성한 수목, 조명 부품, 101동 창틀·배관·게시판, 젖은 포장과 원경을 적용했다. 외부 자료 추가 없음. V4 및 Unity 원본 유지.
재현은 ArtSource/World/MasterPlan에서 Blender 5.3.0으로 `blender -b V4/Mirim_V4.blend --python-exit-code 1 -P Exterior01/build.py` 실행 후 같은 명령에서 build.py를 check.py로 변경한다. 별도 결과물은 재생성 시 갱신된다. before.py는 V4 참고 구도용이다.
Cycles 경비실·접근·현관·마당 4컷 확인, 재개방 및 가동부 439개 이름과 위치 대조 통과. 추가 컬렉션 374,482면. 외관 시안 범위라 Unity 이관·충돌·왕복·빌드는 미실행. 다음은 수목 경량화 전후 동일 구도 비교.

### CH_Resident_Man 얼굴·모발 · 2026-12-20

[Blender 원본·비교 렌더·출처](../ArtSource/Actors/CH_Resident_Man/README.md) · [표시용 프리팹](../Assets/ActorArt/Prefabs/Resident.prefab). 사용자 선택에 따라 팀 캐릭터 경로에 배치했다. 이전 캐릭터 stash는 보존했다. 4K 피부, 눈가·이마 주름, 수염 자국과 모공, 2K 모발 결 및 관자놀이 흰머리를 적용했다. Blender 5.3.1에서 메시·UV·의상·리그와 Idle/Walk 곡선 일치 확인. 별도 Unity 6000.7.1f1 URP 17.7.0 Linear에서 수정 전후 5개 구도 렌더 및 Humanoid 대기↔보행 전환 검사 통과. FBX와 의상 이미지 해시 일치. 실제 씬이나 빌드에는 연결하지 않았다. 다음은 통합 담당자가 ArtMount에서 복도 조명 아래 근접 시 헤어 경계와 눈가를 확인하는 일이다.

## VFX 시연 · 2026-12-20
- Assets/NightVFX/NightDemo.unity를 열고 Play 후 Reveal, Exorcised, Wrong, Death, Stop으로 시연한다. URP용 자체 제작 셰이더와 Particle System 사용. SampleScene은 변경하지 않았다.
- Unity 6000.7.1f1 복사본에서 컴파일 및 GameSignals 신호 순회, 부적 표시와 재질 복구 검사 통과. 종료 시 Light 참조 오류 수정 후 재검사 통과. 복사본의 UnityEditor.Search 인덱싱 예외는 남아 있다.
- 배치 검사로 화면 품질과 빌드는 미검증. 다음은 통합 씬에서 실제 주민과 조명, 열쇠를 연결하고 demo를 끈 뒤 단서 가독성을 확인한다.

### 대사 시스템 초안 · 2026-12-20
- 첨부 상황별 대사 문서의 임시안을 기준으로 `Assets/Game/UI/Dialogue/DialogueLine.cs`에 ScriptableObject 대사표와 `DialoguePresenter.Play(key)` 호출/UI를 추가했다. 담당자의 동행 상태 파일과 `GameSignals`는 수정하지 않았다.
- 개별 대사 키의 ScriptableObject 데이터 생성, 씬 배치, 이벤트 연결, 실제 렌더/플레이는 아직 미검증이다. 대사 문서의 신규 제안은 확정 규칙으로 취급하지 않았다.
- 다음 한 가지: 팀 통합 담당자가 원하는 이벤트 키와 완료 순서를 정한 뒤 대사표를 채우고 실제 호출부에 연결한다.

### 캐릭터 5종과 기계실 교체 검사 · 2026-12-20

[원본·프리팹·출처·검증](../ArtSource/Actors/README.md) · [6인 비교](../ArtSource/Actors/CastQA/CastLineup.png) · [기계실 돌진](../ArtSource/Actors/CastQA/RoomLunge.png)

- ArtSource/Actors와 Assets/ActorArt에 ResidentAlt, ResidentGrandmother, Guard, GhostDisguised, GhostRevealed를 추가했다. 요청에 따라 기존 아저씨의 이전 Fabric 원본과 구형 HDRP 패키지만 삭제했다. 최신 Portrait 원본, FBX, Resident 프리팹 해시 유지 확인.
- Blender 5.3.1 원본 재개방과 6인 렌더, Unity 6000.7.1f1 복사본에서 URP/HDRP 렌더 및 URP Animator 대기↔보행, 경비원 손가락 변형, 두 귀신 프리팹 교체, 그림자 끄기, Lunge 검사 통과. 네 사람은 각자 51본 Humanoid, 본색형은 턱과 손가락을 포함한 40본 Generic이다. 실제 팀 프로젝트는 URP를 유지하고 HDRP 교체 재질은 ArtSource에만 뒀다.
- V4 기계실 사본 (1, −3.8, −19.95), +Z 기준 변형 경계 상자와 벽·천장 충돌 0/75회. 2.29m 문을 지난 뒤 본색형으로 바꿔야 한다. 확대 시 헤어 카드와 관절 경계가 남는다. 실제 게임 이벤트, 빌드와 성능은 미검증이다. 다음은 통합 담당자가 ArtMount 교체와 플레이어 카메라에서 돌진 타이밍을 확인하는 일이다.

### 캐릭터 음성 준비
- Tools/Voice에 첨부 대본의 발화 79개와 제작 ID, 예정 WAV 경로, 화자 5명의 Voice와 샘플 후보 15개를 저장했다. ID 중복 및 샘플 참조 검사 통과. 공식 권장 모델 gpt-realtime-2.1-mini를 선택했다. 현재 API 키가 없어 모델 접근과 청취는 미확인. 다음은 키 설정 뒤 Tools/Voice/check_access.ps1 실행이다.

### 캐릭터 음성 샘플
- 공식 OpenAI API 모델 접근 확인. Tools/Voice/generate_samples.ps1로 화자별 3개, 총 15개 WAV 제작. 모든 출력 전사와 원문 대조(공백·문장부호 제외), PCM 24 kHz 모노 16비트 및 무음·클리핑 검사 통과. 귀신 3개에 저음 레이어와 잔향 적용. Tools/Voice/samples.html에서 청취 가능. Unity 편집기 재생은 미검증. 다음은 한국어 발음·캐스팅 청취 승인 후 남은 64개 제작.

### 캐릭터 음성 샘플 2차
- 5명 15줄의 상황별 연기를 direction-v2.json으로 재설정했다. generate_samples.ps1 -Take2로 생성한 원문 일치 테이크를 기존 WAV 경로에 반영했다. 전사 대조와 PCM 규격·클리핑 검사 완료. 이전 테이크는 Tools/Voice/previous, 비교 청취는 Tools/Voice/samples.html. 실제 연기 선호도 및 Unity 씬 재생은 미확인. 다음은 새 샘플 청취 검토.

### 캐릭터 음성 샘플 3차 · 모델 비교
- gpt-realtime-2.1로 5명 15줄 생성. Tools/Voice/direction-v3.json의 상황별 지시, 기존 화자 Voice와 귀신 효과 사용. generate_samples.ps1 -Take3으로 재현. Tools/Voice/auditions/take3에 별도 보관. 15개 전사 원문 대조·WAV 형식 확인. samples.html에서 2차와 비교 청취 후 게임용 테이크를 선정한다.

### GPT-4o mini TTS 비교 샘플
- Tools/Voice/generate_tts.mjs로 5명 15개를 공식 Speech API에서 합성. 3차와 같은 화자 Voice·장면별 지시·후처리 사용. auditions/gpt-4o-mini-tts와 samples.html에 반영. 파일 수 및 WAV 규격 확인, 한국어 발음과 감정은 청취 검토 대기. 다음은 모델 선택.

### 음성 캐스팅 · 할머니부터 개별 검토
- 사용자가 지정한 [할머니 연기 참고 영상](https://www.youtube.com/shorts/vaRt6TlTU-E). YouTube에서 제목을 확인했고 이번 세션은 오디오 입력을 지원하지 않아 실제 음색·억양은 미확인. 다음은 사용자에게 인상적인 말투를 확인한 뒤 MIR_01_08 한 줄로 기존 gpt-4o-mini-tts 샘플과 비교한다.

- 할머니 개별 샘플 · 사용자 지정 ‘쉰 느낌’으로 gpt-realtime-2.1-mini / sage, MIR_01_08 한 줄 생성. generate_samples.ps1 -GrandmotherHusky. 원문 전사 대조 및 WAV 확인. samples.html 할머니 완료에서 청취 후 강도 결정.

- 할머니 강도 비교 · MIR_01_08을 Realtime mini / sage로 더 걸걸하게 재생성했다(-GrandmotherTone gravelly). 원문 전사와 WAV 확인. samples.html에서 살짝 쉰 버전과 함께 청취 후 강도 선택.

### 1인칭 플레이 창 · 2026-12-20

- 현재 Assets/Scenes/MirimV4.unity를 Temp/PlayWindow에 복사해 Unity 6000.7.0f1로 실행했다. 원본 지정 버전은 6000.7.1f1이며 원본 설정은 유지했다.
- Game 창에 포커스를 요청했다. Play 모드에서 프레임 2217 → 2884 진행, 콘솔 오류 0건 확인. 실제 키보드·마우스 입력은 수동 확인이 남아 있다.
- Game 창 클릭 후 WASD 이동, 마우스 시점, Shift 빠른 이동, F 문, E 승강기, R 복귀, Esc 커서 해제.

### Exterior01 Unity 실시간 표시 · 2026-12-20

- 외부 환경 변경 후에는 메인 통합 세션에서 Unity Game 창까지 바로 확인한다. 현재 창은 Temp/PlayWindow 복사본이므로 원본과 별도 변경 여부를 확인하고 동기화한다.
- Assets/Scenes/MirimV4.unity와 Assets/World/Exterior01에 Blender 추가 메시, URP 재질, CourtyardRain 및 Paving.shader 적용. 기존 수목 렌더러만 끄고 충돌체 유지. 가동부와 시작 위치 유지. 외부 자료 추가 없음. 외부 포장 3종에 플레이 중 반해상도 평면 반사 적용. 복도·실내 제외.
- ArtSource/World/MasterPlan/Exterior01에서 Blender 5.3.0 -b Mirim_Exterior01.blend -P export_exterior.py로 FBX 재생성 가능. V4 일괄 재생성 시 씬의 추가 연결 보존 필요.
- [Unity 실제 화면](../ArtSource/World/MasterPlan/Exterior01/GameRain.png). 6000.7.0f1 복사본에서 2시점 반사 확인, 콘솔 오류 0건. 원본 씬과 추가 에셋 바이트 일치. 원본 지정 6000.7.1f1 실행과 빌드·저사양 성능 미검증. 다음은 실내·지하에서 추가 카메라 렌더 비용 점검.

### 공포 민원 기획 · 2026-12-20
- [민원 5편](Scenarios/README.md)에 대사, 현장 대조, 오판과 변형을 정리했다. 기획 초안으로 씬 변경과 플레이 검증은 없다. 다음은 03 차 키의 최소 시연 동선을 기존 열쇠 민원과 대조하는 일이다.

### 생활시설 1차 · 2026-12-20
- [Unity 화면](../ArtSource/Facilities01/PlayYard.png). Assets/Scenes/MirimV4.unity 및 Assets/World/Facilities01에 벤치, 놀이터, 자전거, 운동기구, 정자, 분리수거장·흡연구역, 경비실 보강. 구형 렌더러 선택 비활성화, 기존 충돌 유지. 새 소품은 시각용. 직접 생성, 외부 자료 없음.
- ArtSource/Facilities01에서 Blender 5.3.0으로 blender -b -t 3 -P build.py -- Benches 실행. Play, Bikes, Gym, Pavilion, Services, Office도 동일. FBX를 전용 폴더에 반영. FacilitiesApply.cs는 기존 V4 씬에 적용한 Unity CLI script eval 기록. Before.txt는 적용 전 씬.
- Temp/PlayWindow 6000.7.0f1 URP 플레이 재시작, 108 렌더러·175012 삼각형, 재질 누락 0, 콘솔 오류 0. 원본과 동기화. 시각 검수만 진행. 놀이기구 움직임 미구현. 지정 버전 빌드와 세부 충돌·동행 미검증. 다음은 미끄럼틀 곡면과 기존 판형 충돌 차이 점검.

### 세대 내부 및 유리 중문 · 2026-12-20
- Assets/Scenes/MirimV4.unity 및 Assets/World/Interiors01. 108세대, 세 평면, 반투명 유리문 216짝, 현관·주방·식탁·침실·욕실 소품. [중문](../ArtSource/Interiors01/Hall.png) · [침실](../ArtSource/Interiors01/Sleep.png). 외부 에셋 없이 직접 생성. ArtSource/Interiors01에서 Blender 5.3.0 -b -t 3 -P build.py -- Wide 실행. Left, Right, Deep, Compact도 동일. RoomsPrefab.cs 및 RoomsApply.cs는 초기 생성·배치 기록.
- Temp/PlayWindow 6000.7.0f1 URP에서 저장 후 재개방, 108세대 개폐 및 열린 통로 캡슐 검사 통과. 102동 602호에서 끼임 재현 후 ApartmentDoor.cs의 침실 중문 닫힘 방향에만 0.105m 여유 추가. 재접속 후 0.658m 간격 정지, 캐릭터 통과, 양쪽 완전 닫힘 확인. 테스트 객체 제거. 원본·복사본 씬과 에셋 및 수정 코드 일치. 지정 6000.7.1f1 빌드와 주민 동행 미검증. 다음은 세대 내부 주민 교행 검사.

### 사운드 1차 원본 · 2026-12-20
- [기획과 재생성](SOUND.md). ArtSource/Audio01에 경비원·주민 콘크리트 발걸음, 세대 철문 열림·닫힘, 야외 빗소리 총 5개와 합성 코드 보관.
- 48kHz 24비트 WAV 5개 재읽기와 PCM 일치, 클리핑 검사 통과. 비 반복 경계 변화량은 좌우 각각 평소 차분 RMS의 0.53배·0.55배. 이번 범위는 청취용 원본이며 실제 청취와 Unity 연결·플레이·빌드는 미실행. 다음은 두 발소리의 구분과 빗소리 반복 청취.

### 욕실 교체와 실시간 거울 · 2026-12-20
- Assets/Scenes/MirimV4.unity 및 Assets/World/Bath01. 108세대 기존 욕실 삼각형을 선별 제거한 별도 메시와 새 충돌체 적용. 벽 부착 거울·조명, 타일, 하부장·세면대, 변기, 샤워부스용 설비, 수건, 선반, 배수구, 미닫이문. 외부 에셋 없음.
- ArtSource/Bath01에서 Blender 5.3.0 -b -t 3 -P build.py -- Vanity 실행. Tiles, Sanitary, BathDoor도 동일. FBX를 전용 폴더로 복사. BathPrefabs.cs 및 BathInstall.cs는 교체 전 씬에서 실행한 Unity CLI 기록. Before.txt는 교체 전 씬. BathMirror.cs는 가까운 거울 한 곳에 시야 기반 반사 카메라를 공유한다. 플레이어 몸 모델은 없음.
- Temp/PlayWindow 6000.7.0f1 URP Game 및 별도 시점 검수. [문 닫힘](../ArtSource/Bath01/BathClosed.png) · [열림](../ArtSource/Bath01/BathOpen.png) · [설비](../ArtSource/Bath01/BathShower.png). 108개 반사면 연결 및 내부 기립 캡슐 검사 통과. 102동 102호 욕실문 개폐 및 진입 캡슐 검사 통과. 콘솔 오류 0. 원본 씬·에셋과 복사본 일치. 지정 6000.7.1f1 빌드와 전 세대 수동 왕복은 미실행. 다음은 저사양에서 거울 활성 시 프레임 비용 점검.

### 2026-12-20 · V4 계단 보수

- 103동 1층 승강기 옆 계단 하부 마감벽과 세 동 옥상 계단참 통행 수정. MirimV4.prefab과 World/StairAccess, Blender V4 생성기 반영. 씬 파일 유지. 6000.7.0f1 별도 복사본에서 103동 1~2층 및 세 동 6층~옥상 플레이어 왕복 확인. 다음 검증은 주민 동행이다. [검사 기록 및 재현](../ArtSource/World/StairAccess/STATE.md)

### 주차 차량과 경비실 · 2026-12-20
- Assets/Scenes/MirimV4.unity, Assets/World/Patrol01. 외부 자료 없이 Blender 모델링. 12자리 유지, 세단·SUV·경차 각 4대, 5색과 가상 번호판 12종. 경비실 책상·의자·키 보관함·근무일지·전화기·무전기 등 교체. [차량](../ArtSource/Patrol01/GaragePatrol.png) · [경비실](../ArtSource/Patrol01/OfficePatrol.png) · [모니터](../ArtSource/Patrol01/CCTV.png). 엘리베이터 변경 없음.
- ArtSource/Patrol01에서 Blender 5.3.0 -b --factory-startup -t 2 -P build.py -- Sedan 실행. Utility, City, Station도 동일. FBX 4개와 PatrolFeeds.cs를 Unity 전용 폴더에 둔 뒤 교체 전 씬(Before.txt)에서 Make.cs, Install.cs 순서로 Unity CLI script eval 실행, 씬 저장 후 NumberPlates.cs 실행. 이미 적용된 씬에 중복 실행 금지.
- Temp/PlayWindow 6000.7.0f1 URP 저장·재개방 후 플레이. 주차장과 지상 놀이터 각 480×270, 6m 내 채널당 초당 약 4회 갱신 확인. 24개 번호판, 누락 메시·재질 0, 콘솔 오류 0. 차량 중심에서 좌우 1.24m, 반경 0.29m 기립 캡슐 216개 통과. 경비실 입구 통과. 31번 왼쪽 1.39m는 기존 콘크리트 벽과 겹침. 원본과 복사본 씬·신규 에셋 바이트 일치. 차량과 전화기 등은 정적 소품. 6000.7.1f1 빌드·주민 동행 미검증. 다음은 31번 옆 좁은 길 주민 교행 검사.

### 발소리 2차 청취안 · 2026-12-20
- ArtSource/Audio01/walk_v2.py와 StepsV2. 원본 두 걸음의 이중 타격감을 줄이고 작업화와 운동화 각 5걸음 비교본을 합성했다. 1차 원본과 2차 비교본 청취, 2차 WAV 3개 PCM 재읽기 및 피크 검사 통과. 채택 전이므로 Unity 미연결. 다음은 [청취안](SOUND.md)에서 보행 질감 확인.

### 발소리 3차 청취안 · 2026-12-20
- ArtSource/Audio01/walk_v3.py와 StepsV3. 타격음 제거 후 비교본 청취 및 WAV 3개 PCM 검사 통과. 10걸음 각각 시작 후 460ms 중 가장 강한 10ms의 에너지 비율 평균이 V2 약 38%에서 V3 약 19%로 감소. 마찰이 바람처럼 들릴 가능성이 남아 채택 전 Unity 미연결. 다음은 사용자 청취로 질감 확인.
 - 103동 1층 후속 보수. 승강기 옆에서 뒤로 진입하던 틈도 폐쇄. 측면 3점 충돌과 승강기 앞 접근 및 계단 왕복 확인.

### 운동화 4차 청취안 · 2026-12-20
- ArtSource/Audio01/walk_v4.py와 StepsV4. V3의 지속 마찰음을 짧은 고무 접촉으로 변경. 운동화 8걸음과 복도 비교본 PCM 검사 통과, 5초 비교본 청취. V3와 평균 레벨 차이 0.01dB. 일부 걸음에 타격감이 남아 있어 다음은 [4차 청취안](SOUND.md) 질감 확인. 채택 전 Unity 연결·플레이 미실행.

### 2026-12-20 · 승강기 측면 배치
- 계단 보수 후속. 102·103동 1~6층 승강기 문·호출부·탑승 위치를 왼쪽 벽으로 이동. 기존 103동 1층 전체 채움 방식은 폐기하고 양쪽 1층 계단 밑만 막았다. MirimV4.prefab, LiftSide, 기존 Bath01 금속 메시의 승강기 문 부분, Patrol.cs, V4 생성기 반영. 씬 파일 유지. [재현과 검증](../ArtSource/World/LiftSide/README.md)

### A 4단계 · V4 야간 근무 UI

기본 uGUI HUD·인터폰·대화·상점·민원 선택·8초 표시·결과·씬 재시작을 연결했다. 현재 main에 누락됐던 3단계 상태 관리자와 V4 월드 상호작용도 연결했다. 씬과 맵 프리팹 직접 편집 없음. Unity 6000.7.1f1 에디터와 Windows x64 실행 파일에서 한글 렌더, 클릭·Enter·번호키 입력, 구매 연타 방지, UI 입력 잠금, 결과·재시작·EventSystem 1개·영문 대체를 확인했다. 응답 타이머는 Revealed를 수신해 시작한다. 검증은 가상 입력과 월드 신호 주입으로 수행했다. 에디터 Search 초기화 예외 1건, UI 시나리오·빌드·exe 종료 코드 0. 화면과 로그는 Logs/Stage4UI에 있다. 다음은 5단계 더미 주민 동행이다.

- 대화 조작 갱신 · 인터폰·주민·귀신 대화는 클릭 또는 E로 진행한다. V4 복사본 Play Mode에서 최초 E 장기 누름 시 대화 유지, Enter 무반응, 새 E 한 번당 한 줄 진행 확인. 검사 로그는 Logs/DialogueE.log. 두 브랜치의 NightShift.cs 해시 동일.

### 경비실 착석과 CCTV 6채널 · 2026-12-20
- MirimV4의 PatrolFeeds.cs, Patrol.cs, V4ShiftStations.cs 변경. 씬·프리팹 수정 없이 런타임 카메라 하우징과 거치대 직접 생성. 외부 자료 없음. 의자 근처에서 의자를 보며 E, A/D·화살표·휠 또는 숫자 1~3으로 두 채널씩 선택, Space로 좌·우 확대와 전체 순환, E·Esc 원위치. 1 [주차장·기계실](../ArtSource/Patrol01/WatchParking.png), 2 [102동 102호·분리수거장](../ArtSource/Patrol01/WatchDelivery.png), 3 [경비실 입구·놀이터](../ArtSource/Patrol01/WatchEntrance.png). 6m 이내 두 화면만 순차 갱신. 768×432 채널당 착석 시 최대 약 10Hz, 평상시 4Hz.
- Temp/PlayWindow 6000.7.0f1 URP에서 야간 UI와 가상 키보드로 착석, 채널 변경과 확대, 이동 차단, E·Esc 복귀, 대화 잠금 시 복귀·재진입 차단 확인. 인터폰·택배·새 책상 상점 레이 판정 확인. 가상 키보드 제거. 콘솔 오류 0. 원본·미리보기 수정 코드 일치. 지정 6000.7.1f1 Windows 빌드와 실제 주민 동행 미검증. 다음은 주민 민원 동선에서 채널별 시야 확인.

### 운동화 5차 청취안
- ArtSource/Audio01/walk_v5.py, StepsV5, build.py 스테레오 단발 출력 옵션. [합성 근거와 재생성](SOUND.md). 7개 배합 청취 후 선택한 운동화 8종과 스테레오 미리듣기 PCM 재읽기·클리핑 검사 통과. 최종 비교본 청취. V1~4 보존. 원본 제작 범위라 Unity에 연결하거나 빌드하지 않았다. 다음은 보행 시 타격감과 반복감 청취 확인.

- CCTV 야간 배경 수정 · PatrolFeeds.cs에서 렌더 직전 플레이어 카메라의 clearFlags와 backgroundColor를 공유. 6시점 확인, [수정 전](../ArtSource/Patrol01/SkyBefore5.png) · [수정 후](../ArtSource/Patrol01/SkyAfter5.png) · [착석 화면](../ArtSource/Patrol01/NightLive.png). 실행 중 재컴파일 시 Patrol.cs:193에서 stations 참조 유실로 예외 반복. Play 재시작 후 E 착석·3번 화면 확인, 현재 콘솔 오류 0. 원본과 복사본 코드 일치. 빌드 미실행. 다음은 실행 중 코드 리로드 시 근무 상태 재연결 검토.

### 경비실 착석·부적 분리와 CCTV 지주 · 2026-12-20
- [의자 중앙 정렬](../ArtSource/Patrol01/SeatCenter.png), 약 0.75초 접근·하강·착석, [전용 부적 거치대](../ArtSource/Patrol01/CharmStand.png)만 구매 판정. 인터폰은 전화기와 일치. [실외 지주](../ArtSource/Patrol01/SecurityPole.png) 3개와 실내 천장형 3개. 외부 자료 없이 직접 생성. ArtSource/Patrol01에서 Blender -b --factory-startup -P build.py -- Station, 동일 옵션 -P watch.py -- Watch. watch.py는 PatrolFeeds의 좌표·각도를 읽는다. FBX를 Assets/World/Patrol01로 복사. Make.cs로 초기 Station 생성 후 Mount.cs를 Unity CLI script eval로 한 번 실행. 기존 Station.prefab은 참조를 보존하고 갱신 완료.
- PlayWindow 6000.7.0f1 URP에서 6개 송출 시야와 경비실 렌더, 의자·모니터·책상 중앙과 거치대·전화기·택배 판정 분리, 별도 카메라 착석 높이 1.62→1.23m 및 복귀 확인. 기둥 3개 중심부 충돌 중복 0. 분리수거장 쪽 4번 지주 반경 0.64m 8방향 중 두 곳은 기존 식재. 현재 콘솔 오류 0. 원본과 복사본 코드·프리팹·FBX 일치. 지정 버전 빌드와 실제 구매·주민 교행 미실행. 다음은 4번 지주 주변 주민 동행 확인.

### 운동화 6차 · 실측 통계 시안
- [출처와 실행법](SOUND.md). 사용자 허용 범위에서 CC0 미리듣기 59걸음의 집계값만 보관. ArtSource/Audio01의 measure_v6.py, shoe_stats.json, walk_v6.py, StepsV6. 합성 시안 청취, WAV 9개 PCM 재읽기·피크 검사 통과. 8개 단발음 25Hz~10.24kHz 에너지 중 25~127Hz 비율이 V5 71.9%에서 7.8%로 감소. Unity 미연결, 대회 반입 미확정. 다음은 타격감과 마찰 질감 청취 판단.

### 운동화 7차 · 용수철 같은 울림 완화
- ArtSource/Audio01/walk_v7.py와 StepsV7. 단발음 8개와 비교본 PCM 검사, V6·V7 비교 청취 완료. 8개 단발음의 155~260ms 구간에 Hann 창 적용 후 평균 전력 스펙트럼에서 150~330Hz 비중이 25%에서 3%로 감소. 두 비교본 RMS −27dBFS. 시안 단계라 Unity 미연결. 다음은 실제 청취에서 튕기는 느낌이 남는지 확인.

### 마당 비 2차 · 연속 재생
- ArtSource/Audio01/rain_v2.py와 RainV2/courtyard_rain.wav. 맑은 물방울 공명음을 제거한 48초 스테레오. 원본 유지. PCM 재읽기와 피크 검사 통과, 경계 변화량 좌우 0.29·1.26배(차분 RMS 기준), 끝과 시작 각 2초 연결 청취 확인. 음원 제작 범위라 Unity 미연결. 다음은 야외 적용 시 루프와 음량 확인.

### 마당 비 3차 · 조용한 밤비
- ArtSource/Audio01/rain_v3.py 및 RainV3/courtyard_rain.wav. V2 대비 전체 RMS 10.3dB, 3kHz 고역통과 RMS 16.6dB 감소. 60초 PCM 재읽기 및 피크 검사, 강약 구간과 반복 경계 청취 통과. 음원 제작 범위라 Unity 미연결. 다음은 복도에서 동행 발소리와의 균형 확인.

### 야외 빗소리
- V3는 경비실용으로 보존. ArtSource/Audio01/rain_outdoor.py와 RainOutdoor/courtyard_rain.wav 생성. 60초 PCM 재읽기, 피크, 강약 구간과 반복 경계 청취 통과. 음원만 제작해 Unity 미연결. 다음은 실내외 전환 시 동일 시점으로 두 루프 재생 확인.

### 기본 공포 배경음 시안
- ArtSource/Audio01/night_patrol.py와 night_patrol.wav. build.py의 master에 선택 인자 loop 추가, 기존 비 반복 동작 유지. 96초 스테레오 PCM 검사, 반복 경계와 중간 발췌 청취 통과. 음원 제작 범위로 Unity 미연결. 다음은 순찰 중 빗소리·주민 발소리와의 음량 확인.

### InkFace · 여성 귀신 얼굴
- ArtSource/Actors/InkFace/InkFace.blend와 Assets/ActorArt/InkFace/InkFace.prefab 신규. [제작과 렌더](../ArtSource/Actors/README.md#inkface--검은-눈의-여성-귀신-두상). Blender 5.3 세 방향과 별도 Unity 6000.7.0f1 URP PC 프리팹 재로딩 렌더 확인. 5메시 84,854삼각형, 높이 약 24cm. 원본 저장소 6000.7.1f1 미설치로 해당 버전 플레이와 빌드 미검사. 얼굴 단독 요청이라 기존 캐릭터·씬 미변경. 다음은 실제 야간 조명에서 근접 시야 확인.

### CCTV 6대 채택 및 분리수거장 · 2026-12-20
- MirimV4, PatrolFeeds.cs, Patrol.cs 및 Assets/World/Sort01. 3열 2단 기본 송출로 교체. F8 비교 종료. 착석 1~6 확대, Space 전체. 기존 근거리 갱신 유지.
- [닫힘](../ArtSource/Sort01/Closed.png) · [열림](../ArtSource/Sort01/Open.png) · [캔](../ArtSource/Sort01/Cans.png) · [봉투](../ArtSource/Sort01/Sacks.png). 외부 자료 없음. ArtSource/Sort01에서 Blender 5.3 -b --factory-startup -t 2 -P build.py -- Tub 실행. Cover, Sacks, Load0~Load4도 동일. FBX 8개를 Sort01 에셋 폴더에 복사하고 교체 전 씬 Before.txt 기준 Make.cs와 Install.cs를 Unity CLI script eval로 실행 후 씬 저장. RemoveOldCans.cs는 중간 검수 기록으로 최종 Install에 포함되어 추가 실행 금지.
- Temp/PlayWindow Unity 6000.7.0f1 URP에서 5개 조준 판정, 뚜껑 104도 열림·닫힘·재개방, 민원 CheckDoor 중복 없음 확인. 가상 E 입력은 캔 통에서 검사. 메인과 미리보기 씬·관련 코드와 에셋 일치, 6개 모니터 확인, 누락 메시 0, 현재 콘솔 오류 0. Unity 저장 YAML의 빈 value 필드 공백 경고 존재. 지정 6000.7.1f1 빌드와 주민 동행 미실행. 다음은 주민 동행 중 시설 확인 민원 전체 플레이.

### 2026-12-20 · 장마 야간 독립 검토본
- Temp/WeatherReview의 NightRain 씬에만 적용. 기존 맵과 설정 유지. 거리 안개, 비, 유리, 파문, 구역별 후처리와 합성 빗소리 두 루프. Unity Game 모드와 실외·실내 구역 전환 수치 확인. [검토본 복원 및 검증 기록](../ArtSource/Weather01/STATE.md). 다음은 사용자 피드백 후 강도 조정.

### MirimV4 순찰 오디오
- [빗소리와 얇은 음악](SOUND.md). Assets/World/Audio01과 Patrol.cs 연결. 원본 및 Temp/PlayWindow의 관련 13개 파일 해시 일치. MirimV4 씬 저장 없음. main 작업 트리 미커밋. 별도 Temp/WeatherReview에는 적용하지 않았다.
- 6000.7.0f1 URP Play에서 리스너 출력과 세 트랙 시간 진행, 두 비의 샘플 위치 일치 확인. 일시적 카메라 좌표로 야외·경비실·문턱·지하 음량 0.75/0, 0/0.75, 0.375/0.375, 0/0 및 음악 0.075 확인 후 복원. 편집기 로드 시 콘솔 오류 0. 마지막 확인 시 PlayWindow가 닫혀 종료 직전 콘솔 미확인. 실제 보행 청취와 지정 6000.7.1f1 빌드 미실행. 다음은 장마 검토본과 통합 여부 판단.

### MirimV4 노후 금속 01
- 원본과 Temp/PlayWindow의 MirimV4 및 Assets/World/Metal01(.meta 포함)에 적용, 파일 대조 완료. WeatherReview 미변경. 외부 자료 없이 프로젝트용 직접 합성. ArtSource/Metal01/build.py를 Blender 5.3 -b --factory-startup -t 2 -P 로 실행해 PNG 24개 생성 후 Metal01에 같은 이름으로 복사. Surfaces.cs, Apply.cs는 최초 적용용 Unity CLI eval 기록(Before.txt 기준, 수정 씬에 재실행 금지).
- 6000.7.0f1 URP에서 전후 4시점 캡처(ArtSource/Metal01/Before0~3 및 After0~3.png), 재로드 후 세대문 108, 승강기 18, CCTV 금속 16그룹 확인. 누락 메시 0. Play에서 102동 1층 103호 Toggle 진행률 0→1→0, 막힘 없음. 콘솔 오류·경고 0. 지정 6000.7.1f1 빌드는 미실행. 다음 확인은 지정 버전 빌드에서 야간 반사 강도.

### 장마 메인 통합 · 플레이 검증 중단
- Assets/Weather01 및 Assets/Game/Audio/PatrolAmbience.cs에 D08 반영. 씬·프리팹·열린 검토 창은 수정하지 않았다. Temp/MonsoonQA에서 금속 적용 씬 해시 일치, 컴파일 및 임포트 성공. 도메인 재로드 비활성으로 검증용 CheckMonsoon의 종료 콜백이 등록되지 않아 백그라운드 검증을 중지했다. UnityEditor.Search 예외도 관찰. 렌더·구역·소리·빌드 미검증. 다음은 검사 시작 전에 콜백과 시간 제한을 명시하는 것. 이전 검증 명령 그대로 재실행 금지.
### A 5단계 · 더미 주민 동행

ShiftEscort가 플레이어 발자국과 주차장 경유점을 따라 CharacterController로 이동한다. 정상 주민이 3.1m 내에 있고 시야가 연결될 때 분리수거장 확인을 받는다. 차 키 민원에서 V4는 S1 계단 출구, DummyDemo는 차량 북쪽 통로에서 선행을 시작한다. 기계실 문 앞에 도착하면 AtMachineDoor 한 번, 플레이어 합류 시 선택창. 두 씬 원본 편집 없음. Unity 6000.7.1f1 Play Mode 복사본에서 정지·재출발·뒤처짐, 원격 완료 거절, 보상·교체, 선행·단일 도착·해제 통과. 더미는 반층 계단 왕복, V4는 S1 지하 진입과 열린 철문 우회 검증. NPC 몸통과 월드 충돌체 겹침 검사 포함. 로그 Logs/Stage5Escort. 에디터 Search 초기화 예외가 기록됐지만 두 검사 모두 종료 코드 0. 전체 자유 경로·Windows 빌드는 미검증. 다음은 6단계 차 키와 현장 단서다.

### 할머니 일상 행동 · 2026-12-20

기존 5단계의 발자국 추적을 주민 선행 경로로 교체했다. 경비실 근처에서 할머니가 2~4초 쉬고 생활 구역을 왕복한다. Project 창의 Assets/World/Resources/GrandmotherV4 또는 GrandmotherDummy에서 배회 여부·생활 경로(시작점 기준 미터)·대기·속도·대사를 바꾼다. 민원 전에는 조준 후 E로 일상 대화, E 또는 클릭으로 닫는다. 민원이 활성화되면 같은 할머니가 경비실 입구로 걸어오고, 분리수거장 확인 후 원래 구역으로 돌아간다. 두 번째 주민은 별도 몸체를 쓴다.

Unity 6000.7.1f1에서 실제 씬 사본과 가상 E 입력으로 두 맵을 검증했다. 연속 대화 7회와 상태·보상 보존, 배회 비활성/경유점 없음, 생활 구역 왕복, 대화 중 정지·회전과 이동 재개, 동일 인스턴스의 접수·안내·귀가 후 대화 가능, 귀신 본색 전환을 통과했다. DummyDemo 검사는 캐릭터 카탈로그 없이 실행했다. MirimV4 Windows x64 빌드 오류 0. 이번 실행 파일의 수동 플레이는 미검증. Play Mode 로그에 UnityEditor.Search 시작 예외 각 1회가 있었으며 두 시나리오 모두 종료까지 통과했다. 두 원본 씬의 해시를 대조했다. 다음 확인은 MirimV4에서 실제 보행 속도와 대화 거리의 체감이다.

할머니 민원을 택배로 정정했다. 인터폰 접수 → 기존 할머니 경비실 도착 → 택배 수령 → 기존 전달점 배달 → 100코인 1회 및 일상 복귀를 연결했다. 분리수거장 민원은 별도 더미가 안내한다. MirimV4와 외형 카탈로그 없는 DummyDemo의 Play Mode 자동 검사에서 도착 전 수령 거절, 같은 할머니 인스턴스, 중복 전달 보상 방지, 귀가와 후속 민원·귀신 전환까지 통과했다. 이 변경의 Windows 재빌드는 미실행.

할머니 택배 경로 수정 · 수령 성공 시 Cue.Follow(Parcel)을 보내고 할머니가 MirimV4 경비실 → 놀이터 옆 통로 → 102동 로비 → 102호 현관으로 안내한다. 전달 성공 후 역순으로 귀가한다. DummyDemo는 기존 복도 전달점을 사용한다. 분리수거장 민원용 캡슐을 할머니 옆에서 치우고 해당 민원에서만 별도 위치에 표시한다. 원본 두 씬 해시 동일. 양쪽 Play Mode 사본에서 택배 수령 후 이동, 조기 전달 거부, 도착 후 100코인 한 번, 귀가와 후속 민원까지 통과했다. V4에서는 실제 102호 문 콜라이더 앞 도착도 검사했다. Windows x64 빌드 오류 0. 새 실행 파일의 수동 플레이 미검증.

두 번째 민원인 정정 · 별도 분리수거장 캡슐 생성을 제거했다. 부적 구매 후 분리수거장 앞 아저씨 2.5m 이내에서 시야가 이어지면 대화를 시작한다. 분리수거장 확인 뒤 같은 몸체와 위장 외형으로 차 키 민원을 이어간다. MirimV4와 더미 씬의 Play Mode 사본에서 경비실 원격 접수 거부, 현장 대화, 동일 인스턴스·외형 유지, 기계실 도착과 본색 전환을 확인했다. Windows x64 빌드 오류 0. 독립 실행 파일 수동 플레이 미검증.

두 번째 인터폰·동행 호출·보행 속도 적용. Unity 6000.7.1f1에서 MirimV4와 DummyDemo 사본으로 부적 구매 이후 호출 대기, 인터폰 응답 후 경비실 접근·합류, 할머니와 아저씨 각각의 대화창과 반복 방지, 이후 동행과 기계실 전환을 검증했다. 입력으로 측정한 걷기 2.8m/s, 달리기 4.4m/s. Tools > MirimAPT > Validate Night Shift 통과, MirimV4 Windows x64 빌드 오류 0. 독립 실행 파일 수동 플레이 미검증.

NPC 거점·속도·충돌 갱신. 운동기구 손잡이·페달, 그네 좌석과 줄, 시소에 V4 실행 시 충돌체를 배치하고 주민 캡슐 반경을 0.27m로 조정했다. MirimV4 사본 Play Mode에서 기구 5곳에 양방향으로 주민 CharacterController를 이동시킨 검사 10/10 통과. 두 씬에서 일상 보행 0.9775m/s, 안내·아저씨 경비실 이동 약 1.84m/s를 실측했고 택배 왕복, 분리수거장, 계단과 기계실까지 진행했다. 원본 씬 해시 동일. Windows x64 빌드 오류 0. 독립 실행 파일 수동 플레이와 전체 소품의 모든 각도 충돌은 미검증.

### 지하주차장 정전 프롤로그 · 개발용 1번
- MirimV4에서 일반 이동 중 숫자 1 또는 숫자패드 1로 경비실부터 시작, Backspace로 중단. CCTV·승강기 선택·대화는 기존 숫자 입력 우선. Patrol의 Auto Start Opening 기본 꺼짐. Assets/World/Opening, Patrol, NightShift, ShiftCanvas. 기존 Resident와 InkFace를 연결했다. 주민 TTS 없음. OpeningScene.Synthesize에서 시드 1943, 24kHz 모노로 노크·발소리·충격과 이명 생성. 외부 소스 없음.
- [검사 코드](../ArtSource/Opening01/OpeningTest.cs) · [주민](../ArtSource/Opening01/Visitor.png) · [차량](../ArtSource/Opening01/Car.png) · [응시](../ArtSource/Opening01/Stare.png) · [돌진](../ArtSource/Opening01/Rush.png) · [복귀](../ArtSource/Opening01/Wake.png). Temp/OpeningQA의 Editor 폴더에 검사 코드를 넣고 -batchmode -executeMethod OpeningTest.Run으로 실행. 병합 후 6000.7.0f1 URP 사본에서 가상 키 1·E, CharacterController 경로 8구간, 응시·돌진·기절·복귀, 재시작·취소 확인. 대기 시간과 응시 누적은 단축. 캡처는 카메라만 포함. Unity SearchDatabase 초기화 예외 별도 발생. 열려 있던 Temp/PlayWindow에는 반영하지 않음. 6000.7.1f1 미설치로 지정 버전 빌드 미검사. 다음은 실제 플레이에서 자막과 방향 표시 가독성, 효과음 크기 확인.
 - 후속 적용 · Temp/PlayWindow에도 InkFace, Opening과 병합 전 순찰·근무용 연결 코드를 반영했다. 동행 코드가 없는 기존 미리보기 기준으로 이동 속도와 씬 유지. MirimV4 재생, 일시정지 해제, 자동 시작 꺼짐, Resident·InkFace 연결과 이벤트 대기 확인. 사용자가 직접 1번을 누르도록 대기.
- 통합 미리보기는 Temp/PlayWindow의 MirimV4 하나로 유지한다. 메인의 Assets/Weather01과 PatrolAmbience.cs를 반영하고 별도 WeatherReview는 저장되지 않은 편집이 없는 상태에서 정상 종료했다. Play에서 빗줄기와 젖은 바닥 반사 캡처 확인, 안개·후처리 12개·셰이더 4종 및 숫자 1 미션 대기 상태 확인. 미션은 사용자 직접 테스트를 위해 시작하지 않았다.
경비원 외형 · 실제 MirimV4의 Security Guard와 더미 씬의 플레이어가 같은 GuardAppearance를 사용한다. main 카탈로그의 Guard.prefab(CH_Guard)을 플레이어 발 위치 기준으로 연결하고, 외형을 0.20m 뒤에 두어 시야를 확보했다. 기존 CharacterController가 이동과 충돌을 담당하며 Animator는 실제 수평 이동으로 Idle/Walk를 전환한다. 외형 없는 브랜치에서는 기본 도형을 사용한다. Unity 6000.7.1f1 Play Mode에서 수평/위 85도 시야, 아래 80도의 제복·손·신발, 외부 카메라의 전신 렌더, 정지·이동 애니메이션 파라미터, 카메라·리스너·콜라이더 수를 검사했다.
경비원 외형 Windows x64 빌드 성공(오류 0). 빌드 보고서에서 CH_Guard.fbx 포함 확인. 독립 실행 파일 수동 플레이는 미검증.

### A 6단계 · 차 키 단서와 선택

직사각형 키를 차 밑에 배치했다. 화면 중앙의 첫 충돌이 3m 이내 키로 1초간 이어질 때 KeySeen 1회. 시선 이탈·가림·UI 잠금 시 초기화한다. 정상 주민인 할머니의 바닥 그림자와 거리 기반 합성 발소리, SetZone의 독립 dim/mat, 위장 귀신의 무음·무그림자를 연결했다. 주차장에서 아저씨를 조준해 E 대화 후 키를 봤는지와 관계없이 기계실로 안내한다. B2→B1 대사 번복 유지. 문 앞 선택에서 계속하면 OpenDoor 1회, 실내에 플레이어가 진입하면 EnterMachineRoom 1회. 중단·퇴마는 기존 공통 결과 화면으로 연결한다.

검사 사본에서 키 거리/가림/응시 초기화/중복 방지, 발견·미발견 대화, 문 밖 대기와 입실 단일 신호, 중단·퇴마 결과 통과. 정상 그림자/사각지대의 바닥 표시를 GPU 렌더로 비교했고, 실제 생활 동선에서 매트와 사각지대 각각의 전환 및 발소리 재생을 확인했다. 합성 발소리·발견음·문 열림음 모두 비어 있지 않은 PCM 데이터 확인. Tools > MirimAPT > Validate Night Shift에 키 상태 검사 추가.

MirimV4 Windows x64 빌드 성공(오류 0). 독립 실행 파일에서의 수동 조작과 청감은 미검증.

MirimV4 동행 독촉 응답 · main의 NightShift와 ShiftCanvas에 적용했다. 독촉창을 닫으면 경비원 대사 3종 중 하나를 중앙 하단에 3초 표시한다. main 런타임 스크립트 컴파일 통과. Unity 배치 실행은 프로젝트 경로 설정 직후 코드 1로 종료되어 Play Mode 검사는 미실행. 다음 확인은 MirimV4에서 NPC와 거리를 벌린 뒤 독촉창을 닫아 자막을 보는 것이다.

### MirimV4 택배 대사와 차 키 표시 적용 확인

MirimAPT_CampusWar-main의 실제 MirimV4 경비원(Patrol → NightShift)에 할머니의 도착·완료 대사, 노란 +100 페이드, 금빛 다이아몬드 차 키의 조준 강조와 18pt 발견 문구를 반영했다. 오프닝의 HUD 제어와 동행 독촉 응답을 보존했다. Unity 6000.7.1f1에서 원본과 씬·관련 스크립트·셰이더 해시가 같은 검사 사본으로 경비실 도착 대사, 수령, 배달 가능 상태의 완료 대사와 코인 증가·페이드, 조준 진입·이탈 및 발견 문구를 확인했다. 테스트에서 배달 지점 도착과 응시 시간은 단축했다. Windows x64 MirimV4 단독 씬 빌드 성공(오류 0). 다음 확인은 독립 실행 파일에서의 수동 배달 왕복이다.

MirimV4 주민 대화 UI · 독촉 응답 4종, 하단 대화창, 내용 높이에 맞춰 늘어나는 좌상단 HUD와 캐릭터 대화 2m를 적용했다. 동일 씬 검사 사본의 Unity Editor에서 네 문구, 긴 목표·통계·알림의 선호 높이, 대화창과 메뉴 위치, 캐릭터 레이 충돌 거리 1.95m 허용과 2.05m 차단을 확인했다. 다음 확인은 실제 플레이 화면에서의 가독성이다.

MirimV4 통합 프로젝트에 주민 시작 위치 반영. 경비실 앞 가로등의 경비실 쪽에 할머니, 지하주차장 보행자 출입구와 분리수거장 사이에 아저씨를 배치했다. Unity 6000.7.1f1에서 원본과 씬 및 ShiftEscort 해시가 같은 새 사본으로 두 시작 좌표와 호출 후 경비실 도착을 확인했다. 헤드리스 검사 중 URP Blitter 초기화 예외가 기록됐으며 화면은 미검증. 로그는 개발 작업 폴더의 Logs/V4PlacementFresh.log. 다음 확인은 실제 화면에서 경비실 출입 시 두 인물의 가시성이다.

MirimV4 동행 대화 · 2m 이내 조준 후 E로 할머니와 아저씨가 각각 세 대사 중 하나를 말한다. 닫으면 경비원 사과 세 문구 중 하나가 3초 표시된다. 배달 후 귀가 중인 할머니는 일상 대화 뒤 복귀한다. 검사 사본 Play Mode에서 동행·배달 도착 상태를 설정해 양쪽 NPC 대화와 응답, 3초 소멸, 귀가 중 대화 시작·종료를 확인했다(Logs/V4GuideTalk.log, GUIDE_TALK_PASS). Editor Search 인덱싱 예외 1건. 다음 확인은 독립 실행 파일에서의 수동 플레이.

- 프롤로그 수정 · 메인 및 Temp/PlayWindow에 적용. 주민 대화 직후 강제 회전 제거, 주민 퇴장 동안 직접 조작. 책상 앞 2.1m·손전등 방향 13도 이내·시야가 트였을 때 E로 습득. 지하 진입 시 주변광과 반사광을 줄이고 종료 시 복원. 차 옆에 ResidentAlt 몸과 InkFace를 연결하고 전신 돌진. [퇴장](../ArtSource/Opening01/Departure.png) · [소등](../ArtSource/Opening01/Dark.png) · [손전등](../ArtSource/Opening01/Car.png) · [응시](../ArtSource/Opening01/Stare.png). OpeningQA Play에서 강제 회전 없음, 뒤쪽 E 거부와 조준 E 성공, 경로 8구간, 응시·돌진·복귀·재시작·취소 확인. 단축 테스트이며 실시간 체감은 미확인. PlayWindow 컴파일 성공, 마지막 확인 시 경비실에서 이벤트 실행 중.

### 프롤로그 · 기계실 옆 배전함 2단계
- Assets/World/Opening과 Temp/PlayWindow 반영. 기존 차 옆 3초 응시 이벤트 대체. 전용 차량 생성 제거, 원래 주차 차량 유지. 배전함 (4.1, -2.34, -16.91), 주민 (4.14, -3.79, -12.1). 손전등으로 주민 확인 → E 2초 점검 → 기존 노크 → 돌아서 주민 재확인 → E 1.65초 전원 복구 → 직접 돌아보면 고개 회전, 전신 돌진, 기절·복귀. 괴물 음성 없음.
- [첫 노크 뒤](../ArtSource/Opening01/AfterKnock.png) · [배전함](../ArtSource/Opening01/OpenBox.png) · [복전](../ArtSource/Opening01/Changed.png) · [응시](../ArtSource/Opening01/Stare.png) · [돌진](../ArtSource/Opening01/Rush.png). OpeningQA 6000.7.0f1 Play 10구간과 상태 전환, 복귀·재시작·취소 확인. 시간·누적 작업 단축 시험. Unity SearchDatabase 초기화 예외는 기존과 동일. PlayWindow 컴파일 성공. 다음은 실시간 노크 방향 및 복전 후 회전 타이밍 체감 확인.
- 돌진만 0.74초에서 0.50초로 단축. 도착 후 0.07초 유지, 고개 회전 동일. 메인과 PlayWindow 반영. OpeningQA 단축 검사에서 0.49초 돌진, 0.59초 암전, 복귀·재시작·취소 통과. 실시간 체감 확인은 남음.
- 직전 돌진 단축을 대체. 고개 회전 0.23초 유지, 눈 맞춤 0.25초 → 0.06초, 돌진은 원래 0.74초 복원. 메인·PlayWindow 적용. OpeningQA에서 0.237초 응시, 0.30초 돌진 전환, 돌진 0.72초 유지와 암전·복귀·재시작·취소 확인.

### 1번 프롤로그 · 괴물과 배전함 효과음
- [제작 설정 및 청취](SOUND.md). Opening.cs, OpeningScene.cs, OpeningAudio.cs와 Resources/OpeningAudio에 적용. 이전 점검 후 노크와 돌진음 대체. 복전 때 배전함 문은 열림 유지. 메인과 PlayWindow 모두 반영하되 미리보기의 기존 greeting 없는 분기 보존.
- Temp/OpeningQA Unity 6000.7.0f1 URP 단축 Play 검사 OpeningAudioTest.Run 종료 0. 가상 1·E 입력, 작업 중단 후 0.513초 위치 재개, 6종 재생, 복귀·반복·취소 통과. 기존 UnityEditor.Search.SearchDatabase 예외 별도 발생. PlayWindow 재시작 후 Visit, 6종 및 충격 클립, 콘솔 오류 0 확인. 6000.7.1f1 미설치로 지정 버전 빌드 미실행. 다음은 실시간 플레이에서 뒤쪽 울음 방향과 발소리 균형 확인.

### 1번 효과음 V2 및 순찰자 보행
- [기록과 재생성](SOUND.md). 메인과 PlayWindow의 OpeningAudio에 V2 열기·점검·수리·복전 적용, 최초 돌진 발소리 사용, RushVoice 제거. 뒤쪽 울음·충격 유지. Patrol.cs, PatrolSteps.cs와 Resources/PatrolSteps에 V7 8종과 지하 반사 8종 적용. 각 프로젝트 기존 이동 속도와 분기 유지.
- OpeningQA 6000.7.0f1 URP 단축 검사 종료 0. 가상 1·E로 점검 중단 후 재개, 수리 분리, 복전·돌진·복귀·재시작·취소 통과. 보행 함수에 거리와 접지 상태를 넣어 정지·공중·좌우·지하·달리기·지상 복귀 채널 확인. 기존 SearchDatabase 초기화 예외 별도. PlayWindow 컴파일 오류 0, Play에서 16클립과 3채널 확인. 지정 6000.7.1f1 미설치로 빌드 미실행. 다음은 실제 입력으로 계단 하행 중 울림 및 주민 단서 음량 청취.

### 오디오 보완 · 보행 1/3, 철문
- 메인 PatrolSteps.cs에 양발·지하 잔향만 기존의 1/3. ApartmentDoor.cs 및 Resources/UnitDoor 4클립. OpeningQA 단축 Play 검사 종료 0. 3채널 게인과 보행·정지·지하, 문 개방·막힘·반전·닫힘, 프롤로그 통과. 기존 SearchDatabase 초기화 예외 발생.
- 열린 PlayWindow에서 플레이 유지하며 3채널 0.333과 문 4클립 로드 확인. 현재 플레이 종료 시 이전 해시와 일치하는 미리보기 PatrolSteps.cs 및 ApartmentDoor.cs에만 메인 수정본을 복사하는 일회성 콜백 등록. 종료 전 도메인 재로드나 파일 변경 시 다음 세션에 두 파일 해시 확인. 현재 세션에서 재시작·빌드하지 않음.

### V4 조작 개정 · main

Patrol의 E 문·승강기, F 손전등, Space 점프, R 부적 요청과 플레이 중 커서 숨김을 적용했다. Unity 6000.7.1f1 V4 복사본에서 문 열기, 점프·착지, F/R 장기 누름 1회와 UI 입력 차단을 확인했다. 원본 씬 SHA-256은 02825147559643E3C32BF2EE253D01ABF8B276DFFCCCA9B76BCAF0E05007A0C1로 동일하다. 실제 마우스 표시와 독립 빌드는 미검증. 다음 확인은 Game 뷰에서 Esc와 클릭 전환이다.

### A 3단계 · V4 택배와 상점

NightShift가 상태 한 개를 소유하며 기존 Patrol에 런타임으로 연결된다. 경비실 책상 위 인터폰과 택배 → 102동 102호 문 → 경비실 책상 → 지상 분리수거장 → R 입력으로 결과를 확인했다. 원본 씬과 프리팹을 편집하지 않았다. Unity 6000.7.1f1 복사본 Play Mode에서 검사 장치가 각 대상 앞에 이동해 실제 E/R 입력을 전송했고 종료 코드 0, 최종 100코인·부적 0개·정상 완료 2·퇴마 1을 확인했다. 규칙 재검사 메뉴는 Tools > MirimAPT > Validate Night Shift. Logs/NightShiftStage3.log에 Editor Search 인덱싱 예외가 1건 기록됐다. HUD 육안·전체 보행·Windows 빌드는 미검증. 다음은 4단계 대화·상점 UI다.

### main 스태시 충돌 복구 · 2026-12-20

게임·에디터 스크립트 5개에서 main의 현재 구현을 복원했다. Unity 6000.7.1f1의 컴파일러와 프로젝트 Bee 응답 파일로 런타임·에디터 어셈블리 모두 오류 0개를 확인했다. Unity 배치 실행은 검증 메서드 시작 전에 종료되어 Play Mode는 미확인이다.

### MirimV4 · 숫자 키로 주민 즉시 도착

9로 할머니, 0으로 아저씨를 호출하면 기존 주민이 경비실 앞 접수 위치에 즉시 도착한다. 원본과 씬·관련 스크립트 해시가 같은 사본으로 Unity 6000.7.1f1 Play Mode에서 가상 숫자열 9와 숫자패드 0을 Patrol에 입력했다. 두 경로 모두 입력 프레임의 도착 위치와 대면 접수 후 의뢰 단계를 확인했다. 배치 플레이어의 입력 포커스를 복원하고 임시 시점으로 인사했다. 상태 회귀 검사도 통과했고, Editor Search 초기화 예외 1건이 별도로 기록됐다. 개발 작업 폴더 로그는 Logs/V4ImmediateVisitorsFocus.log. 독립 실행 파일로는 재빌드하지 않았다.

### main 스태시 충돌 · 양쪽 기능 통합 검증

앞선 main 단독 복원을 보완했다. 스태시의 책상 직접 구매·차 키 민원 중단·승강기 Esc 취소와 현재 작업본의 숫자 호출·호출벨·대면 접수를 main의 인터폰·진열대·대화·일시정지와 함께 연결했다. Unity 6000.7.1f1 MirimV4 검사 사본에서 상태 회귀(인터폰, 책상 구매, 숫자 호출, 중복 차단, 보상·오판·결말)가 통과했다. Play Mode에서 프롤로그와 포커스를 고정한 뒤 가상 숫자열 0·숫자패드 9를 각각 Patrol로 전달했다. 두 주민 모두 경비실 도착, 호출음 재생, 임시 시점에서 조준한 주민의 Greet 호출 후 접수 단계와 벨 정지를 확인했다. 개발 폴더의 Logs/FunctionalMergeRuntime.log 및 Logs/FunctionalMergeParcel.log. 기존 Outdoor rain 필터 추가 오류와 Editor Search 인덱스 예외는 남아 있다. 다음 확인은 Windows 빌드에서 인터폰·책상·승강기를 실제 조작하는 것이다.

### MirimV4 · 사용자 제공 호출벨 적용

MirimV4의 OfficeCallBell.wav를 개발본의 최신 사용자 제공 음원으로 교체했다. 두 파일의 SHA-256 일치와 Unity 6000.7.1f1 재임포트를 확인했다. 즉시 도착을 가정한 첫 검사는 보행 중에 판정해 실패했다. 현재 보행 규칙으로 검사한 동일 음원 사본에서는 할머니가 경비실 앞에 도착한 후 재생, 조준 접수 후 정지를 확인했다(개발 폴더 Logs/V4WalkGrandmother.log). 실제 스피커 음량과 Windows 빌드는 미확인.

### MirimV4 · 9·0 호출 후 경비실까지 보행

이전 숫자 호출의 즉시 도착 처리를 제거했다. 9는 할머니의 기존 접수 보행, 0은 아저씨의 경비실 접근 보행을 시작한다. 동일 씬·관련 스크립트의 Unity 6000.7.1f1 사본에서 각 주민을 별도로 호출해 입력 직후 미도착, 여러 프레임에 걸친 이동, 보행 중 벨 무음, 도착 위치·벨 재생, 조준 접수와 벨 정지를 확인했다. 배치 검사는 프롤로그·포커스를 고정하고 가상 키와 임시 시점을 사용했다. 개발 폴더 로그는 Logs/V4WalkGrandmother.log와 Logs/V4WalkMan.log. 독립 실행 파일 재빌드는 미실행.

### 메인 게임 BGM 원본 음량
- PatrolAmbience.musicLevel 기본값 0.075 → 1.0. NightPatrol.wav와 합성 원본 해시 일치. PlayWindow의 MirimV4에서 플레이 유지하며 NightPatrol 재생·반복·볼륨 1, 경비실 비 0.75, 발소리 3채널 1/3, 콘솔 오류 0 확인. 미리보기 소스는 플레이 종료 시 기존 파일이 그대로인 경우만 동기화하도록 등록했다. 다음 재시작 때 기본값 확인. 계단과 빌드 설정 변경 없음.

### 프롤로그 · 상시 안내
- 메인과 PlayWindow의 Opening.cs, OpeningGuide.cs, Resources/PatrolTrail.shader. 반투명 배경에 불투명 글자로 다음 행동까지 목표와 키를 유지한다. 손전등과 배전함에는 이름과 움직이는 삼각형 표시. 지상 입구까지 바닥 화살표, 계단에서는 문구, 지하 출구부터 왼쪽 통로에는 별도 바닥 선. 습격이 시작되면 안내 종료.
- [손전등](../ArtSource/Opening01/GuideDesk.png) · [지상](../ArtSource/Opening01/GuideCourt.png) · [지하](../ArtSource/Opening01/GuideB1.png) · [배전함](../ArtSource/Opening01/GuidePanel.png). PlayWindow 6000.7.0f1 URP에서 검사 위치와 단계를 지정해 실제 UI 캡처, 콘솔 오류 0. OpeningQA 단축 검사에서 경로·복귀·재시작·중단 통과. 지정 버전 빌드 미실행. 다음은 초행 사용자에게 계단참 안내가 충분한지 확인.

### MirimV4 야간 주광·간접광
- 메인과 Temp/PlayWindow에 PatrolWeather.cs, PC_RPAsset, Night_Renderer, Night Optics(.meta 포함) 반영. GraphicsSettings는 GI가 요구하는 Raw 버퍼 설정만 원본에 추가. 씬과 기존 렌더러 보존. 플레이어 PC 렌더러 1에서 Surface Cache GI 0.33, SSR 0.34, 볼륨 GTAO 0.74. 달빛과 복도·계단·경비실 등기구 조정. 외부 파일 도입 없이 [Unity Reference Look](https://github.com/Unity-Technologies/com.unity.usd-toolkit/blob/main/Samples~/ReferenceLook/README.md) 설정만 참고.
- PlayWindow 6000.7.0f1 URP DX12 Play로 GI 캐시 1개와 볼륨 값 확인. ArtSource/NightLight01/Before 및 After 0~4 동일 임시 카메라 960×540, 현관·복도·중정·지하 계단·승강기 평균 화면 휘도(0~255) 76.1→79.3, 65.4→67.2, 21.2→21.8, 36.4→35.4, 72.7→73.1. 콘솔 오류 0, 다른 파일 경고 10. 지정 버전 빌드 및 저사양 성능 미확인. 다음은 6000.7.1f1 빌드에서 CCTV 동시 표시 프레임 시간 검증.

### 야간 근무일지 UI
- 메인과 Temp/PlayWindow의 ShiftCanvas, Opening, OpeningGuide, Patrol에 먹지 배경과 야간 도장, 명조 제목과 불투명 본문, 대사 폭 자막, 조작 가능할 때 E가 붙는 표식을 반영. 시스템 서체 사용. 왼쪽 안내와 표식이 겹치지 않게 위치 보정. 각 프로젝트의 기존 진행 방식 유지.
- 6000.7.0f1 URP MirimV4 Play에서 기본 화면과 단계별 테스트 위치를 캡처함(ArtSource/Opening01/WorkUI, LogTalk, LogDesk, LogCourt, LogPanel.png). 재시작 후 비·안개·1번 시작 대기 확인, 컴파일 및 콘솔 오류 0. 이번 검사는 구간별 화면 확인이며 전체 수동 완주와 미설치 6000.7.1f1 빌드는 미실시. 다음은 지정 버전 빌드에서 저해상도 한글 줄바꿈 확인.

### 지하 배전함 02
- [제작·출처](../ArtSource/Breaker02/README.md). 사용자가 허용한 GitHub ambientCG PaintedMetal013 CC0 표면과 Blender 자체 모델. OpeningScene.cs의 기존 박스를 Resources/Breaker02/Cabinet 프리팹으로 교체. 원본·PlayWindow의 프리팹 포함 25개 및 meta, 코드 대조. Opening.cs와 다른 세션 작업은 변경하지 않음.
- PlayWindow 6000.7.0f1 URP MirimV4에서 Repair 직접 호출, 닫힘 0도 0개, 열림 112도 5개, 마지막 112도 6개. [외관](../ArtSource/Breaker02/Closed.png) · [내부](../ArtSource/Breaker02/Open.png). 손전등을 켜고 수리 단계에서 AtPanel true 확인, 콘솔 오류 0. 지정 6000.7.1f1 빌드와 실제 E 키 전체 진행 미검증. 다음은 메인에서 프롤로그 첫 수리부터 복전까지 실제 키로 확인.

### 경비실 마감 01
- MirimV4 및 Assets/World/GuardFinish01 원본·PlayWindow·MainMenuPreview에 반영. Blender -b --factory-startup -P ArtSource/GuardFinish01/build.py로 원목·타일·회벽·비닐·종이 재질 합성. Notice.ps1 한글 공지 자체 작성, 맑은 고딕 래스터. 창틀은 기존 Breaker02의 ambientCG PaintedMetal013 CC0 재사용. 생성 PNG를 재질 폴더에 넣고 초기 적용 전 씬에서 Materials.cs, Apply.cs를 Unity CLI script eval로 실행. Capture.cs는 Play 검사용.
- 6000.7.0f1 URP PlayWindow 저장·재로드, MainMenuPreview 실제 Play에서 기존 메시 19개와 마감 12개 확인. 추가 충돌체 0, CCTV RenderTexture 6개 생성과 화면 출력, 정면 CanSit true, 콘솔 오류 0. [실내](../ArtSource/GuardFinish01/After1.png) · [상판](../ArtSource/GuardFinish01/After2.png). 실제 E 착석·부적 구매 및 6000.7.1f1 빌드는 미검증. 다음은 메뉴부터 착석·퇴장 입력 확인.

### 경비실 책상 소품 Desk02
- Assets/Scenes/MirimV4.unity, Assets/World/Desk02, Assets/Game/Interaction/V4ShiftStations.cs 메인·MainMenuPreview 적용. 전화기·잔·무전기·부적·키보드·마우스·일지·달력·열쇠 번호표 및 102동 102호 소포. ArtSource/Desk02에서 blender -b --factory-startup -P model.py 후 Print.ps1 실행, Print.png를 Desk02에 복사. Import.cs는 UnityEngine, UnityEditor, System.Linq using을 앞에 추가해 Unity CLI script eval로 실행. Apply.cs는 기존 Desk02 적용 전 씬에서만 사용. 원본 모델·자체 인쇄물(맑은 고딕 래스터, 글꼴 파일 없음), GuardFinish01 자체 표면 재사용.
- [책상](../ArtSource/Desk02/After4.png) · [전화](../ArtSource/Desk02/After0.png) · [일지](../ArtSource/Desk02/After1.png). MainMenuPreview 6000.7.0f1 URP 도메인 리로드 중 Patrol.cs:218 참조 오류 1회. Play 재시작 후 MainMenu에서 MirimV4 비동기 로드, 장마 복귀, 콘솔 오류 0. Validate.cs로 세 곳 레이캐스트 PickupParcel/Shop/Intercom, 피드 6, 장식 충돌체 0 확인. 실제 E 거래·배달 완주와 지정 버전 빌드는 미실행. 다음은 택배 수령부터 전달까지 실제 입력 검증.

### 독립 차키 CarKey01
- Assets/World/CarKey01/MirimCarKey.prefab 및 ArtSource/CarKey01 원본만 origin/main 0bfc75e에 푸시. 제작법과 출처는 ArtSource/CarKey01/README.md. Unity 6000.7.0f1 URP 미리보기에서 181.32mm, 재질 10/10 확인. 요청대로 씬·기존 단서 미변경, 배치·플레이 검사 제외. 로컬 main은 기존 작업 보존을 위해 이동하지 않음.

### MirimV4 · 경비실 가까이 주민 배치

ShiftEscort의 MirimV4 시작 좌표를 조정했다. 경비실 접수점까지 할머니는 약 4.2m에서 2.2m, 아저씨는 16.75m에서 5m로 단축했다. Unity 6000.7.1f1 MirimV4 씬 사본에서 시작 거리, 가상 9·0 호출 후 여러 프레임에 걸친 보행, 도착 벨과 조준 접수를 각각 확인했다. 개발 폴더의 Logs/V4CloseGrandmother.log 및 Logs/V4CloseMan.log. 임시 시점으로 접수했고 화면 육안 확인과 독립 실행 파일 재빌드는 미실행.

### GitHub Desktop · main 병합 충돌 해결

Patrol의 한글 일지형 상호작용 안내에 책상·진열대 부적 구매 표시와 Esc 일시정지 안내를 통합했다. 승강기 층 선택 중 Esc 취소와 9·0 주민 호출을 유지했다. Unity 6000.7.1f1 컴파일러로 새 OpeningGuide를 포함한 런타임·에디터 어셈블리가 모두 통과했다. 양쪽 작업 기록을 보존했다. 다음 확인은 MirimV4 Play Mode에서 두 구매 대상 앞 한글 안내를 보는 것이다.

### 게임 시작과 경비실 방문 프롤로그

MainMenuController가 게임 시작 버튼에서 MirimV4 로드 완료 시 Patrol에 프롤로그를 요청한다. Opening.cs의 기존 시작 조건과 중복 방지를 사용한다. Unity 6000.7.1f1 런타임 컴파일 및 씬 참조 확인. 배치 편집기가 프로젝트를 연 직후 코드 1로 종료해 버튼 클릭 재현은 미검증이다. 다음은 MainMenu Play Mode에서 게임 시작 후 키 입력 없이 방문 장면을 확인하는 것이다.

### 원격 main 동기화 · 차 키 결말과 순찰 일지

NightShift, NightShift.CarKey, Patrol에서 기계실 대사 → 변신·R·방향키 → 결말 자막을 연결하고 일지와 연출 HUD를 보존했다. Unity 6000.7.1f1 런타임·에디터 어셈블리 컴파일 및 기존 상태 검사(별도 실행기) 통과. 원격 에셋 Git LFS 무결성 확인. 다음 검증은 MirimV4 Play Mode에서 대사부터 방향키 성공·실패까지 직접 조작하는 것이다.

### 경비실 노후 형광등 GuardLamp01
- Assets/Game/HorrorEvents/Environment/PatrolWeather.cs에서 Assets/World/GuardLamp01/Resources/BoothLights.prefab을 런타임 생성. 기존 점광원 3개만 비활성, 천장 2등·천장 반사 보조광·전후 보호망 벽등. 경비실 유리 첫 재질만 광택 완화. 빗방울·씬 저장·상호작용 변경 없음.
- ArtSource/GuardLamp01/build.py를 Blender 5.3 -b --factory-startup -P 로 실행. Daylight/Tungsten PNG를 에셋 폴더에 복사 후 Import.cs를 Unity CLI script eval로 실행. 자체 형상·형광관 열화 무늬, 기존 Breaker02 도장(ambientCG PaintedMetal013 CC0) 재사용.
- 6000.7.0f1 PC_RPAsset MirimV4 Play, Capture.cs로 [천장](../ArtSource/GuardLamp01/After3.png)·[책상](../ArtSource/GuardLamp01/After1.png)·[입구](../ArtSource/GuardLamp01/After2.png) 확인. Validate.cs로 발광 키워드와 감광·모의 소등 검증. 초기화 오류 수정 후 최종 Play 콘솔 오류 0. 저사양·지정 버전 빌드와 실제 프롤로그 전체 정전은 미확인. 다음은 지하 왕복 시 복전 확인.

MirimV4 기계실 반응 복원 · 모델 전환 뒤 1초 이내 R, 이어서 2초 이내 방향키 8개. Unity 6000.7.1f1 씬 사본에서 가상 키보드로 성공, E 무반응 및 1초 만료, 방향키 2초 만료를 확인했다. 검사 장치가 민원 상태와 위치를 준비했다. 로그는 개발 폴더 Logs/V4CaseRepair/OneSecondPlay.log. 독립 빌드 미검증.

### MirimV4 일지·택배·대화 안내와 일시정지 정렬
NightShift와 Patrol의 한국어 안내 세 곳을 수정했다. PauseMenu는 표시 중인 버튼 수에 맞춰 제목과 버튼 묶음을 화면 중앙에 배치한다. 소스 확인, 다음은 게임 뷰에서 ESC 메뉴와 안내 문구 확인이다.

2026-12-20 로비 BGM · MainMenuController와 PatrolAmbience가 NightPatrolMusic으로 야간 순찰을 공유한다. Unity 6000.7.1f1 PC_RPAsset Play에서 MirimV4 → MainMenu → MirimV4 전환 시 동일한 소스 1개와 리스너 1개, 음악 음량 1.0, 96초 루프의 위치 91.43 → 4.16 → 11.93초를 확인했다. 로비 실청과 독립 빌드는 미검증. 별도로 GuardLamp.cs 89행 LateUpdate에서 NullReferenceException 반복을 관찰했다. 다음은 조명 초기화 실패 여부 확인.
