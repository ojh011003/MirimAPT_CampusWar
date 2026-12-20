# 미림아파트 야간일지 · A가 Codex CLI에 입력할 순서

[3인 분업표](../TEAM_PLAN.md)의 일반 개발 기준이다. A는 월드·플레이어·통합, B는 게임 규칙·UI, C는 캐릭터·연출을 맡는다. 아래 인용문을 **한 단계씩** 입력한다. 새 대화에서는 0번을 먼저 붙여 넣고 진행할 번호를 알려준다.

## 시작 전 · PowerShell

~~~powershell
cd D:\GPT1\MirimAPT_CampusWar
git status -sb
git branch -vv
codex mcp list
codex
~~~

현재 저장소에는 world 브랜치가 있다. 분업 문서를 main에 공유한 뒤 작업 트리가 깨끗하면 아래 명령으로 기존 브랜치를 갱신한다. 다른 작업자가 사용 중이면 먼저 담당을 확인한다.

~~~powershell
git fetch origin
git switch world
git merge origin/main
~~~

## 0 · 0:00–0:05 | 프로젝트와 Blender 확인

> 나는 TEAM_PLAN.md의 A야. AGENTS.md, Docs/STATE.md, Docs/DECISIONS.md, TEAM_PLAN.md와 Docs/A_CLI.md를 읽어. 현재 브랜치, 변경 파일, Unity 버전과 렌더 파이프라인, 실제 씬과 공통 코드 유무를 확인해. 기존 URP를 유지해. 내가 요청한 단계만 수행해. Assets/World, Assets/Shared, Assets/Scenes, ArtSource/World와 관련 .meta만 편집하고 B와 C 경로는 읽기만 해. Git 커밋·푸시·병합은 직접 하지 마. 각 단계마다 변경 파일, Unity 메뉴, 통과한 검사와 미검증 항목을 알려줘.
>
> 지금은 읽기만 해. Blender MCP가 제공하는 도구를 확인하고 연결 가능하면 현재 .blend 경로, 미저장 여부, 씬과 컬렉션 이름을 조회해. 서버 등록 여부와 Blender 응답 여부를 구분해. 다른 프로젝트나 C의 파일을 수정하지 마. 연결되지 않으면 실패 지점과 필요한 조치를 알려주고 1단계부터 진행 가능한지 보고해.

**연결이 안 될 때** CLI 목록에 서버가 없으면 팀이 사용하는 Blender MCP 서버 등록 설정을 확인한다. 서버가 있어도 응답이 없으면 해당 Blender 인스턴스의 연동 추가 기능과 연결 상태를 확인한다. 연결 대기 중에는 1~4단계를 진행한다. 연결 후 0번의 조회만 반복한다.

## 1 · 0:05–0:30 | B와 C에게 공통 API 전달

> TEAM_PLAN.md 2절의 enum과 이벤트를 정확히 따라 Assets/Shared/GameSignals.cs를 구현해. 기존 파일이 있으면 차이부터 확인해. namespace 없는 static 클래스와 System.Action으로 Send, Play, LockInput, SetZone 및 대응 이벤트를 제공해. OpenDoor와 EnterMachineRoom을 포함해. 구독자가 없어도 안전하고 Play Mode 재진입 시 정적 구독이 초기화되게 해. 민원, 코인, NPC 구현은 제외해. 컴파일 확인 방법과 B·C용 구독 및 해제 예시를 알려줘.

Unity에서 컴파일 오류와 .meta를 확인한 다음 PowerShell에서 실행한다.

~~~powershell
git add -- Assets/Shared Assets/Shared.meta
git diff --cached --name-only
git commit -m "월드와 민원 및 주민을 연결하는 공통 이벤트 추가"
git push -u origin world
~~~

GitHub에서 world → main PR을 일반 병합하고 world를 유지한다. B와 C에게 각자 변경을 커밋한 뒤 개인 브랜치에서 git fetch origin, git merge origin/main을 실행하도록 알린다.

## 2 · 0:30–1:00 | Unity 임시 맵

> Docs/SPACE.md와 현재 씬을 확인해. 경비실 출입문 바닥을 기준으로 경비실 → 복도 → 반층 회전 계단 → 지하 주차장과 분리수거장 → 기계실 평면도와 높이, 통로 폭을 먼저 정리해. Unity 기본 도형으로 1m 단위 임시 맵을 만드는 Tools > MirimAPT > Build World 메뉴를 Assets/World/Editor에 구현해. 계단은 보이지 않는 경사 충돌체로 연결해. 차 밑 키가 보이게 차체 하부를 비워 둬. 인터폰, 책상, 택배, 매트, 철문, 자동차, 키마다 고정 부모와 Visual 자식을 분리해. 충돌체와 상호작용은 부모에 둬. 플레이어·주민 등장점, 문 앞과 기계실 지점, 왕복 경유점을 생성하고 C에게 전달할 좌표표를 출력해. 기존 씬에 중복 생성하거나 타인 오브젝트를 지우지 마.

**통과 기준** 두 번 실행해도 맵이 하나이고 C가 사용할 지점과 모델 치수가 정해진다.

## 3 · 1:00–1:30 | 1인칭 플레이어와 첫 통합

> Tools > MirimAPT > Setup Player로 PlayerSpawn에 CharacterController와 기존 Input System 기반 플레이어를 배치해. WASD, 마우스, Shift, 중력, ESC와 클릭으로 커서 전환을 지원해. 걷기 3.5m/s, 달리기 5.5m/s, 눈높이 1.6m, FOV 70으로 시작해. OnInputLock에 따라 이동·시점과 커서를 전환해. 카메라와 AudioListener는 각 하나만 유지해. E키로 인터폰·택배 전달점·책상을 2.5m 내에서 감지해 각각 Intercom, Deliver, Shop을 한 번씩 보내. 테스트 순서를 알려줘.

**첫 통합** B의 구매 UI와 C의 임시 주민으로 택배 → 부적 구매를 확인한다. 계단을 왕복하고 주민이 모서리에 걸리는지 확인한다. 통로 치수를 확정한 뒤 모델링한다.

## 4 · 1:30–2:00 | 단서와 기계실

> 기존 상호작용에 E 분리수거장 CheckDoor, F 부적 UseCharm을 추가해. UI 잠금 중 월드 입력을 막고 재점등 후 F가 가능한지 B와 확인해. CarKey 민원에서 가리지 않은 키를 3m 이내에서 1초 연속 응시하면 KeySeen을 민원당 한 번 보내. 시선이 벗어나면 시간을 초기화해. 사각지대와 매트 진입·이탈마다 SetZone에 두 현재 값을 함께 보내. OpenDoor 수신 시 철문 개방, 문 통과 시 EnterMachineRoom 한 번 전송, Reveal 수신 시 문 닫기를 구현해. 조기 퇴마·중단·사망 뒤에는 트리거가 재발동하지 않게 해. 타이머와 판정은 B, 공개 연출은 C에게 맡겨.

## 5 · 2:00–2:35 | Codex에서 Blender MCP로 모델 제작

> Blender MCP로 현재 파일과 미저장 상태를 다시 조회해. A 전용 파일임이 확인된 경우에만 작업해. 다른 파일을 닫거나 전체 씬을 초기화하지 마. Unity 임시 맵에서 확정한 치수와 시점에 맞춰 ArtSource/World에 전용 .blend를 저장해. 기존 작업이 있으면 별도 버전으로 보존해. 먼저 차 키와 오래된 승용차를 만들어. 차체 하부가 막히지 않게 하고 키는 금속 고리와 어두운 손잡이로 구별해. 다음으로 기계실 철문과 문틀, 인터폰, 택배 상자를 만들어. 시간이 남으면 배관과 형광등만 추가해. 주민과 귀신은 C 소유야.
>
> 모델마다 이름과 재질 슬롯을 고정하고 1m 기준물로 크기를 확인해. 문짝과 문틀은 분리하고 문짝 원점은 경첩에 둬. 스케일, 노멀, UV, 피벗을 검사해. 카메라·라이트·기준물을 제외하고 모델별 선택 오브젝트만 Assets/World/Models에 FBX로 내보내. 먼저 문 하나를 시험 출력하고 Unity에서 크기와 회전축을 확인할 절차를 알려줘. 확인 전 나머지 일괄 출력은 보류해.

문 시험이 통과하면 다음 문장을 입력한다.

> 시험한 설정으로 나머지 승인된 월드 모델을 FBX로 내보내고 원본을 저장해. 파일별 치수, 피벗, 경로와 미완료 목록을 보고해. 같은 모델을 수정할 때는 기존 FBX 경로와 Unity .meta를 유지해.

**시간 제한** MCP가 응답하지 않거나 2:35가 되면 기본 도형을 유지한다. 캐릭터나 다른 Blender 파일을 덮어쓰지 않는다.

## 6 · 2:35–3:00 | Unity 모델 교체

> Tools > MirimAPT > Apply World Models 메뉴를 만들어. 기존 부모와 참조를 유지하고 Visual 자식에만 가져온 FBX를 적용해. 누락 모델은 임시 도형을 유지해. URP 재질을 연결하고 추가 카메라, 조명, 중복 Collider가 없게 해. 교체 전후 크기와 위치를 비교해. 차 키가 가려지지 않는지, 키 시선 판정과 철문 회전축, 계단 왕복을 다시 검사해. 실패한 모델만 임시 표시로 복구할 수 있게 해.

## 7 · 3:00–4:00 | 팀 작업 통합

각자 커밋 후 B와 C의 PR을 순서대로 main에 병합한다. A는 world에서 git fetch origin, git merge origin/main을 실행한다.

> 실제 GameRoot와 Encounter 프리팹, GameSignals 구독 코드를 읽고 Tools > MirimAPT > Integrate Game으로 메인 씬에 연결해. 중복 배치를 방지하고 씬 인스턴스에만 플레이어, 카메라, 등장점, 경유점, 문 앞, 연출 조명을 연결해. EventSystem은 B의 것 하나만 유지해. AtMachineDoor → 선택 → OpenDoor → EnterMachineRoom → Reveal → Revealed → 8초 순서와 조기 퇴마 경로를 확인해. 누락된 B·C 기능은 해당 담당자용 재현 요청으로 정리해.

## 8 · 4:00–4:30 | 시야와 조명

> 경비실은 따뜻한 형광등, 복도는 옅은 녹색, 지하는 저채도 회색, 기계실은 경고등으로 구분해. 눈높이에서 키와 정상 주민 그림자가 보이는지 확인해. C의 소등·재점등과 충돌하지 않게 조명 소유권을 확인해. 기존 동선과 참조를 유지하고 새 모델 제작은 중단해.

## 9 · 4:30–5:30 | 기능 동결과 빌드 준비

> TEAM_PLAN.md 6절과 Docs/QA.md를 기준으로 택배 중복 지급, 구매, 오판, 키 응시, 중단, 공개 전 퇴마, 공개 후 7초 퇴마, 8초 사망을 검사해. 새로 시작할 때 입력과 이벤트가 정상 복구되는지도 확인해. 실행을 막는 문제부터 내 담당 경로에서 수정하고 다른 담당자에게는 재현 절차를 작성해.
>
> Assets/World/Editor에 Tools > MirimAPT > Build Windows 메뉴를 준비해. Windows x86_64 지원 모듈과 메인 씬, 필수 참조를 확인하고 SampleScene만 포함해 Builds/Windows/MirimAPT_NightLog.exe로 비개발 빌드를 생성해. 테스트 씬과 Blender 원본은 제외해. 기존 빌드를 지우지 마. 빌드 오류와 검증 결과를 구분해 보고해.

**최종 병합** git status --short로 A의 파일만 확인한다. Unity 에셋과 .meta, ArtSource/World 원본을 포함하고 .blend1, Library, Builds는 제외한다. 저장소의 LFS 설정과 파일 크기를 확인한 뒤 world PR을 main에 병합한다.

## 10 · 5:30–6:00 | main에서 릴리스

작업 트리가 깨끗한 상태에서 git switch main, git pull --ff-only origin main을 실행한다.

> 현재 main의 커밋 번호와 변경 상태를 기록해. 준비된 빌드 메뉴로 릴리스 빌드를 실행하거나 직접 실행할 메뉴를 알려줘. 빌드 성공 시 실행 파일과 데이터 폴더를 포함한 배포 폴더 전체를 확인해. B는 승리 경로, C는 사망 경로를 검수할 수 있게 체크리스트를 줘. 코드 검토, Unity 플레이, 빌드 성공, 실제 exe 실행 결과를 구분해 보고해.
