# 미림아파트 캐릭터 5종 · 2026-12-20

[Blender 6인 비교](CastQA/BlenderLineup.png) · [Unity URP 6인 비교](CastQA/CastLineup.png) · [5종 검사표](CastQA/all.png) · [아저씨 최신 원본](CH_Resident_Man/CH_Resident_Man_Portrait.blend)

기존 아저씨는 28,174 삼각형, 51본, 4K 피부, 2K 의상이다. 신규 캐릭터의 키는 Unity에서 Idle 첫 프레임의 스킨 메시 경계로 측정했다. SMR은 자식 SkinnedMeshRenderer 개수다. 삼각형은 Blender에서 의상과 머리카락까지 합산했다.

| Blender 원본 | 모델과 재질 | 표시 프리팹 | 키 m | 삼각형 | SMR | 렌더 |
|---|---|---|---:|---:|---:|---|
| [CH_Resident_Woman](CH_Resident_Woman/CH_Resident_Woman.blend) | [FBX](../../Assets/ActorArt/CH_Resident_Woman/CH_Resident_Woman.fbx) · [텍스처](../../Assets/ActorArt/CH_Resident_Woman/) · [AO와 Roughness](CH_Resident_Woman/Maps/) · [HDRP](CH_Resident_Woman/HDRP/) | [ResidentAlt](../../Assets/ActorArt/Prefabs/ResidentAlt.prefab) | 1.599 | 39,498 | 8 | [얼굴](CH_Resident_Woman/QA/Face.png) · [전체](CH_Resident_Woman/QA/) |
| [CH_Resident_Grandmother](CH_Resident_Grandmother/CH_Resident_Grandmother.blend) | [FBX](../../Assets/ActorArt/CH_Resident_Grandmother/CH_Resident_Grandmother.fbx) · [텍스처](../../Assets/ActorArt/CH_Resident_Grandmother/) · [AO와 Roughness](CH_Resident_Grandmother/Maps/) · [HDRP](CH_Resident_Grandmother/HDRP/) | [ResidentGrandmother](../../Assets/ActorArt/Prefabs/ResidentGrandmother.prefab) | 1.492 | 39,754 | 8 | [얼굴](CH_Resident_Grandmother/QA/Face.png) · [전체](CH_Resident_Grandmother/QA/) |
| [CH_Guard](CH_Guard/CH_Guard.blend) | [FBX](../../Assets/ActorArt/CH_Guard/CH_Guard.fbx) · [텍스처](../../Assets/ActorArt/CH_Guard/) · [AO와 Roughness](CH_Guard/Maps/) · [HDRP](CH_Guard/HDRP/) | [Guard](../../Assets/ActorArt/Prefabs/Guard.prefab) | 1.701 | 27,670 | 10 | [얼굴](CH_Guard/QA/Face.png) · [전체](CH_Guard/QA/) |
| [CH_Ghost_Disguised](CH_Ghost_Disguised/CH_Ghost_Disguised.blend) | [FBX](../../Assets/ActorArt/CH_Ghost_Disguised/CH_Ghost_Disguised.fbx) · [텍스처](../../Assets/ActorArt/CH_Ghost_Disguised/) · [AO와 Roughness](CH_Ghost_Disguised/Maps/) · [HDRP](CH_Ghost_Disguised/HDRP/) | [GhostDisguised](../../Assets/ActorArt/Prefabs/GhostDisguised.prefab) | 1.766 | 37,538 | 6 | [얼굴](CH_Ghost_Disguised/QA/Face.png) · [전체](CH_Ghost_Disguised/QA/) |
| [CH_Ghost_Revealed](CH_Ghost_Revealed/CH_Ghost_Revealed.blend) | [FBX](../../Assets/ActorArt/CH_Ghost_Revealed/CH_Ghost_Revealed.fbx) · [텍스처](../../Assets/ActorArt/CH_Ghost_Revealed/) · [AO와 Roughness](CH_Ghost_Revealed/Maps/) · [HDRP](CH_Ghost_Revealed/HDRP/) | [GhostRevealed](../../Assets/ActorArt/Prefabs/GhostRevealed.prefab) | 2.408 | 24,300 | 5 | [얼굴](CH_Ghost_Revealed/QA/Face.png) · [전체](CH_Ghost_Revealed/QA/) |

## 적용

- 팀 규칙에 맞춰 프리팹을 ArtMount 아래에 둔다. 로컬 위치와 회전은 0, 배율은 1이다. 미터 단위, 정면 +Z, 발바닥 Y=0 기준이다. 할머니 Idle의 최저점은 약 −1mm다. 이동과 판정은 상위 NPC가 담당한다. 프리팹에 카메라, 충돌체, 스크립트가 없다.
- 4명은 각각 자기 체형 기준의 51본 Humanoid Avatar를 사용한다. 각 손에 15개 손가락 본이 있다. 경비원의 양손 관절 회전 시험에서 1mm 넘게 이동한 Skin 정점은 3,171개였다. 소매와 손은 전신 메시의 일부다. 별도의 1인칭 팔 전용 메시나 소품 잡기 동작은 포함하지 않았다.
- 5종 모두 Animator의 float `Speed`를 0에서 1로 바꾸면 Idle에서 Walk로 전환한다. 루트 모션은 꺼져 있다. Blender 원본은 Idle을 연 상태로 저장했다. 변형 전 기본 자세는 Armature의 Rest Position에서 볼 수 있다. FBX는 -Z Forward, Y Up, FBX_SCALE_UNITS, 리프 본 제외, 액션별 베이크로 내보냈다.
- 귀신은 같은 ArtMount에 두 프리팹을 놓고 활성 상태만 전환한다. 테스트에서 위치 차 0m, 전방 벡터 내적 1을 확인했다. 위장형은 일반 주민과 동일하게 불투명한 피부와 정상 눈을 사용한다. 각 인스턴스 아래의 Renderer.shadowCastingMode를 독립적으로 바꿀 수 있다. 단서용 그림자 끄기, 대사, 전환 시점은 게임 담당 영역이다.
- 본색형은 40본 Generic 전용 골격이다. Jaw, Head, Neck, Spine, 양팔과 양쪽 손가락, 무릎 아래 추가 Hock 관절을 쓴다. `animator.Play("Lunge", 0, 0f)`로 0.8초 돌진을 재생한다. 턱이 열리고 상체와 손이 앞으로 뻗은 후 Idle로 복귀하는 구성이다. 별도 Humanoid 리타게팅 대상에서 제외했다.

## Unity와 렌더

현재 저장소는 Unity 6000.7.1f1 URP 17.7.0 Linear다. 동일한 버전과 PC_RPAsset을 이용한 별도 편집기 프로젝트에서 임포트, 재질 매핑, 프리팹 저장, Animator.Update 전환, BakeMesh, 카메라 렌더를 실행했다. 테스트를 마친 URP 에셋과 .meta를 함께 복사하고 SHA-256으로 대조했다. 다른 팀원의 게임 씬과 파이프라인은 유지했다.

HDRP 17.7 별도 편집기 프로젝트에서 같은 텍스처와 프리팹으로 HDRP/Lit 재질을 생성해 HDMaterial.ValidateMaterial과 실제 렌더를 확인했다. 각 HDRP 폴더는 해당 캐릭터의 .mat과 .meta 대체 세트다. **HDRP 전용 사본에서만** Assets/ActorArt 안의 같은 이름 재질과 일대일 교체한다. GUID를 공유하므로 Assets 아래에 두 세트를 함께 넣으면 안 된다.

- 피부는 4096², 머리카락·신발·의상·괴물 외피는 2048²다. 파마, 근무복 모자, 구강, 이빨, 힘줄은 1024², 명찰은 512×160이다. 바탕색은 sRGB, 노멀과 마스크는 선형이다. 마스크의 R은 금속성, G는 AO, B는 디테일 마스크, A는 1 − Roughness다. 의상과 괴물 피부의 금속성 및 코트는 0이다. 경비원 버클에만 금속성을 썼다.
- 마스크 알파를 실제로 읽어 면·니트 평활도 0.051–0.149, 근무복 상의 0.106–0.243, 괴물 외피 거칠기 0.655–0.894를 확인했다. HDRP 평활도 리맵은 0–1이다. AO와 반전한 거칠기 원본 파일을 패킹 채널에 대조했다.
- 각 QA 폴더에 Blender 정면·측면·후면·얼굴·옷 또는 외피·손·대기·보행·야간, Unity URP 대기·보행, HDRP 전신 렌더가 있다. 비교 렌더는 동일 카메라와 조명 안에서 촬영했다. 검사표는 위에서부터 표 순서다. 야간 조명과 기계실 촬영용 조명은 검사용이다.

[Blender 메시와 내장 이미지](CastQA/Blender.log.txt) · [Unity 리그와 상태](CastQA/Unity.log.txt) · [HDRP 키워드](CastQA/HDRP.log.txt) · [마스크 측정](CastQA/Maps.txt)

## V4 기계실 배치

[대기](CastQA/RoomIdle.png) · [보행](CastQA/RoomWalk.png) · [돌진](CastQA/RoomLunge.png) · [충돌체 검사](CastQA/Room.log.txt)

MirimV4.prefab을 복사한 별도 검사 프로젝트에서 위치 (1, −3.8, −19.95), 전방 +Z로 검사했다. 광선으로 바닥 −3.80m, 천장 −0.14m를 확인했다. Idle·Walk·Lunge별 25개 시점에서 변형된 전신 경계 상자와 충돌체를 비교했다. 바닥 접촉 오차를 제외하기 위해 아래 34mm는 검사에서 뺐다. 벽과 천장 겹침은 0/75였고, 돌진 중 정면 벽까지 최소 약 0.62m가 남았다. 높이 2.29m인 출입문은 본색형보다 낮아 위장형으로 입실한 뒤 안에서 전환한다.

플레이 모드의 실제 사건 흐름, 길 찾기, 발소리, 장비 장착, 다른 애니메이션 팩과의 리타게팅, 빌드 및 성능은 미검증이다. 확대 시 파마 카드 경계와 굵은 모발 다발, 재킷의 공통 재단, 괴물 관절과 늑골의 분리된 표면이 보일 수 있다. 인체는 가려진 피부를 제거했고 소매·헤어 카드에 열린 경계가 있다. 본색형 메시 5개는 경계 에지와 세 면 이상이 공유하는 에지가 모두 0이었다. 메시끼리의 자체 교차는 전 프레임 검사하지 않았다.

## 제작과 출처

- Blender 5.3.1 백그라운드 bpy와 NumPy, Pillow로 연령별 베이스 변형, 부위별 의상 피팅, UV에 맞춘 직물·꽃무늬·피부 맵 작성, 헤어와 장식 메시, 골격과 모션을 제작했다. 얼굴은 OpenAI ImageGen으로 만든 가상 성인 4인의 자료를 눈·코·입 기준으로 UV에 투영했다. 사람은 여성·남성 각각의 연령 모프와 체형을 사용했다. 괴물은 독립적인 단면과 곡면, 힘줄·갑각·치열, 전용 골격으로 직접 제작했다. 명찰은 Windows 맑은 고딕으로 래스터화했고 폰트 파일을 배포하지 않는다.
- 기존 남성 제작에서 채택한 [MakeHuman 데이터](https://github.com/makehumancommunity/makehuman/tree/a8bc2d54ff0ac92e78ff71431b1023eda42bf482/makehuman/data) 중 base.obj, asian 및 universal 여성·남성 연령·체형, head, cheek, stomach 모프와 기본 골격·웨이트를 사용했다. [MakeHuman System Assets CC0](https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html) 중 middleage 및 old asian female/male, short04, eyebrow009, high-poly eyes, brown_eye, male_casualsuit01·03·05, shoes04·05를 피팅하거나 재질 제작에 사용했다. [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) 범위의 모델과 맵이며 다른 캐릭터의 모션을 다운로드하지 않았다.
- Codex 작업 기록은 위의 실제 렌더와 검증 로그에 남겼다. 기존 아저씨는 요청에 따라 구형 Fabric.blend와 ResidentFabric_HDRP.unitypackage를 정리했다. 기존 아저씨 README의 구형 원본을 이용한 비교 재현 단계는 현재 작업 트리에서 바로 실행할 수 없다. 최신 Portrait 원본과 현재 Unity FBX, Resident.prefab의 해시는 동일하게 유지했다.

## InkFace · 검은 눈의 여성 귀신 두상

[원본](InkFace/InkFace.blend) · [정면](InkFace/Front.png) · [반측면](InkFace/Turn.png) · [측면](InkFace/Profile.png) · [URP](InkFace/Unity.png) · [프리팹](../../Assets/ActorArt/InkFace/InkFace.prefab)

사용자가 선택한 대화 내 OpenAI 생성 이미지 InkFace/Reference.png를 피부와 귀의 UV 투영에 사용했다. 자체 제작 메시와 파생 재질로 미림아파트 게임 내 사용과 내부 검토용이다. 외부 배포 에셋은 없다. 정적 두상 84,854삼각형, 높이 약 24cm, Unity 전방 +Z. 양눈과 귀는 각각 독립 메시다. 모발과 검은 눈물은 피부 표면에 표현했다. 원본 음영이 일부 남아 있고 뒷머리는 추정 형상이다.

재생성은 저장소 아래 Temp/InkFaceQA에 URP 17.7 검사용 프로젝트를 만들고 Assets/Settings와 ProjectSettings/QualitySettings.asset을 복사한 뒤 Assets/ActorArt/InkFace 폴더를 준비한다. 이 문서 기준 InkFace/surface.py를 Python 3과 NumPy, Pillow로 실행한 다음 Blender 5.3에서 -b --factory-startup -P 옵션으로 InkFace/build.py를 실행한다. 원본과 렌더가 갱신된다. 검사용 Assets/Editor에 InkFace/Assemble.cs를 복사하고 Unity 배치 모드에서 -executeMethod Assemble.Run으로 검사한다. 갱신 시에는 기존 InkFace 폴더와 .meta를 먼저 검사 프로젝트에 복사해 GUID를 유지한다.
