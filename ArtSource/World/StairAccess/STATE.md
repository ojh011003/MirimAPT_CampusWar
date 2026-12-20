# 103동 1층과 3개 동 옥상 계단

MirimV4.prefab과 StairAccess의 난간 메시 3개로 적용했다. 기존 씬과 프리팹 GUID를 유지했다. 옥상 계단참 위에 떠 있던 난간 1개씩을 표시 메시와 충돌 메시에서 함께 제거했다. 나머지 난간 2개씩을 유지했다. 103동 1층은 계단 밑 입구에 승강기 뒤쪽까지 채우는 1.44×2.8×1.28m 마감벽과 BoxCollider를 추가했다.

Unity 6000.7.0f1 URP 별도 복사본에서 StairQA.Run을 실행해 103동 1~2층, 세 동 6층~옥상 외부 왕복과 마감벽 충돌을 확인했다. 이동은 편집 모드 CharacterController.Move다. 최초 DX12 검증 창이 GPU 오류로 종료되어 DX11로 재검증했다. 주민 동행과 빌드는 미검증이다.

수정 전 V4 프리팹을 재현할 때만 복제 프로젝트 Assets/Editor에 StairFix.cs를 놓고 StairFix.Apply를 한 번 실행한다. 이미 수정된 프리팹과 수정된 V4 생성기에서 새로 뽑은 모델에는 적용하지 않는다. 검증에는 별도 복제 프로젝트 Assets/Editor에 StairQA.cs만 놓고 -batchmode -force-d3d11 -executeMethod StairQA.Run -quit 옵션을 사용한다. low와 turn 이미지의 -before가 수정 전이다.

Blender에서 다음에 재생성할 때도 같은 구조가 되도록 MasterPlan/V4/build.py를 수정했다. 열려 있는 Blender 파일, 저장된 blend, 기존 FBX, 별도 Review 씬과 다른 세션의 씬은 변경하지 않았다.
