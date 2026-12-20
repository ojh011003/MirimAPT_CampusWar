# 미림아파트 V4 · Unity

[플레이 씬](../../../Assets/Scenes/MirimV4.unity)을 열고 Play를 누른다. 경비실 앞에서 시작한다. 클릭으로 시점을 잡고 WASD로 이동한다. Shift는 빠르게 이동, R은 경비실 복귀, Esc는 커서 해제다.

2.15m 안에서 문짝에 조준점을 두고 F를 누르면 열린다. 열린 문짝을 보고 다시 누르면 닫힌다. 플레이어가 막으면 멈추고 비켜서면 계속 움직인다. 세대 현관은 안으로 돌고, 공동현관과 침실은 양쪽으로, 욕실은 한쪽으로 밀린다. 각 동의 승강기 앞에서는 E와 숫자열 1~6으로 층을 선택한다. 옥상은 6층에서 계단을 이용한다.

## 검증 범위

- [경비실 앞](Start.jpg), [닫힌 문](Closed.jpg), [열린 문](Open.jpg), [세대 진입](Inside.jpg)은 Unity 6000.7.0f1 URP 검증 복사본에서 렌더했다. 지정 에디터는 6000.7.1f1이다.
- [편집 모드 검사](Validation.txt)는 108세대 현관의 조준·닫힘 차단·열림 왕복, 침실과 욕실 개방 후 진입, 세 동 공동현관 계단과 지하 왕복을 포함한다. 이동은 CharacterController.Move로 시험했고 문은 양 끝 자세를 적용했다.
- Play 모드에서 102동 102호에 F 입력을 보내 개방 확인. 독립 문과 같은 크기의 정지 캐릭터로 닫힘 도중 정지와 장애물 제거 후 완전 닫힘을 확인했다. 실제 주민 동행, 전 세대 수동 입력과 빌드는 미시험이다. 시작 시 Editor Search 인덱싱 예외가 한 차례 발생했다.
- 현관, 침실, 욕실, 공동현관이 상호작용 대상이다. 승강기는 층 이동 방식이다. 창문 및 설비문은 고정이다. 외부 에셋과 음원은 추가하지 않았다.

## 다시 생성할 때

별도 프로젝트 복사본에서만 실행한다. 재생성 시 같은 이름의 씬과 프리팹, 재질이 교체된다. 수작업한 원본을 먼저 보존한다.

1. Blender 5.3에서 -b ArtSource/World/MasterPlan/V4/Mirim_V4.blend -P ArtSource/World/MasterPlan/V4/export_unity.py 로 FBX와 Lights.csv를 내보낸다.
2. 복사본 루트에 Lights.csv를 두고 이 폴더의 BuildMirimV4.cs와 ValidateV4.cs를 복사본 Assets/Editor에 복사한다. Assets/World/Scripts의 두 런타임 파일이 필요하다.
3. Unity 배치 모드에서 -executeMethod ValidateV4.Rebuild 로 생성·검증한다. 기존 씬만 검사하려면 ValidateV4.CheckMap을 쓴다. 임시 검사 스크립트는 본 프로젝트 Assets에 포함하지 않는다.
