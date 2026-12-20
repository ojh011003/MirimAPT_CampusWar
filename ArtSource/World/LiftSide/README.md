# V4 계단참과 승강기

102·103동 1~6층의 기존 승강기 표시를 복도에서 계단을 보는 기준 왼쪽 벽으로 회전했다. 1층 계단 하부만 마감하고 반대쪽 계단으로 회전하는 공간을 확보했다. 기존 E키와 숫자 층 이동을 유지한다. 101동은 기존 독립 코어를 유지한다. 실제 승강로와 운행 캐빈은 모델링하지 않았다.

- 기존 StairAccess의 두꺼운 103동 1층 마감이 적용된 V4에서만 복제 프로젝트 Assets/Editor에 LiftSide.cs와 LiftQA.cs를 넣어 -batchmode -force-d3d11 -executeMethod LiftQA.Run -quit 실행. 이때 Patrol.cs는 새 탑승 위치를 사용한다. 기존 씬의 Bath01 금속 메시에는 승강기 문도 포함되어 해당 정점만 회전한다. 적용 후 새로 Unity를 열어 같은 검사를 다시 실행한다. LiftSide 폴더가 있으면 검사만 진행한다.
- 6000.7.0f1 URP에서 CharacterController.Move로 각 동 1층부터 옥상까지 층별 18구간 왕복, 변경된 12곳의 승강기 감지 및 정면 통행 확인. [입구](lobby.jpg) · [측면](lift.jpg) · [하행](down.jpg). 실제 키보드 조작, 동행 NPC와 빌드는 미검증.
- Blender 5.3 배경 실행으로 MasterPlan/V4/build.py의 복사본에서 Mirim_LiftSide.blend를 생성했다. 기존 상세 모델을 덮어쓰지 않은 구조 확인용이다. 기존 FBX에는 이전 배치가 남으므로 Unity에서는 수정된 프리팹과 메시를 사용한다.
