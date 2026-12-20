# 작업 현황

이 파일은 여러 세션이 공유하는 현재 상태다. 초기값은 미확인이다. 이 문서를 설치했다는 이유로 프로젝트를 새로 만들거나 기존 작업을 초기화하지 않는다.

## 프로젝트

- 작업 구분 · 일반 개발 기본. 출품 작업은 사용자 지시와 적용 규정 확인 후 명시
- 대상 프로젝트 · 미확인. 저장소 기준 상대경로로 기록
- Unity 버전 / 렌더 파이프라인 / 시작 씬 · 미확인
- 최신 평면도 / Blender 원본 / Unity 프리팹 · 관련 작업에서 확인
- 현재 목표 / 이번 범위에서 제외한 일 · 미정

## 진행 중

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
- 첨부 상황별 대사 문서의 임시안을 기준으로 `Assets/Dialogue/DialogueLine.cs`에 ScriptableObject 대사표와 `DialoguePresenter.Play(key)` 호출/UI를 추가했다. 담당자의 동행 상태 파일과 `GameSignals`는 수정하지 않았다.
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
