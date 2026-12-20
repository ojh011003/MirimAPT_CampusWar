# CH_Resident_Man · 2026-12-20 얼굴 및 모발

[최종 Blender 파일](CH_Resident_Man_Portrait.blend) · [Unity 표시용 프리팹](../../../Assets/ActorArt/Prefabs/Resident.prefab) · [Unity 검증 기록](Comparisons/UnityQA.txt)

## 사용

Resident를 ArtMount의 자식으로 배치한다. 로컬 위치와 회전 0, 배율 1, Unity 정면 +Z, 발바닥 중앙 Y=0, 기본 키 약 1.731m. 프리팹에는 SkinnedMeshRenderer 8개와 Humanoid Animator가 있다. 이동과 상호작용은 부모가 담당한다. 루트 모션은 꺼져 있다. float Speed를 0에서 1로 바꾸면 Idle에서 Walk로 전환한다. 기본 Walk에 맞는 속도는 약 0.96m/s다.

기존 의상 버전의 FBX, 가중치, 51본 매핑, Idle과 Walk, 의상 재질은 유지했다. 새 경로의 Unity GUID는 구버전과 구분했다. 디자인 및 라이선스 기준은 아래 기록을 따른다. FBX 단독 재임포트 시 재질 매핑과 컨트롤러가 사라질 수 있으므로 Assets/ActorArt 전체와 .meta를 함께 유지한다.

## 비교와 확인

각 파일의 왼쪽이 이전, 오른쪽이 개선 결과다. 엔진별로 전후 카메라·조명·자세를 같게 했다. Blender는 A 자세, Unity는 Idle 0시점이다.

| 렌더 | 정면 | 사선 | 측면 | 눈가 | 저조도 |
|---|---|---|---|---|---|
| Blender Cycles | [보기](Comparisons/BlenderFace.png) | [보기](Comparisons/BlenderAngle.png) | [보기](Comparisons/BlenderProfile.png) | [보기](Comparisons/BlenderEyes.png) | [보기](Comparisons/BlenderNight.png) |
| Unity URP | [보기](Comparisons/UnityFace.png) | [보기](Comparisons/UnityAngle.png) | [보기](Comparisons/UnityProfile.png) | [보기](Comparisons/UnityEyes.png) | [보기](Comparisons/UnityNight.png) |

Blender 5.3.1에서 원본과 최종본의 정점·면·UV·가중치·골격·액션 곡선, 의상 텍스처와 셰이더를 비교했다. 별도 Unity 6000.7.1f1 프로젝트에서 URP 17.7.0, PC_RPAsset, Linear 설정으로 렌더했다. 이전과 새 프리팹을 같은 세션에서 순차적으로 불러와 Animator.Update로 상태 전환과 루트 모션, 참조 범위를 검사했다. 게임 씬이나 빌드 검사는 포함하지 않는다. 반투명 헤어 카드의 경계와 귀·정수리 실루엣은 근접 측면에서 남을 수 있다. 야간 이미지는 별도 테스트 조명이다.

## 제작 자료

- Skin은 기존 UV에서 얼굴 영역에만 적용한 4K 기본색·노멀과 마스크를 쓴다. Unity에서 마스크는 2K로 임포트했다. 눈 주변, 이마, 코, 볼, 입가, 턱을 기준점으로 보정했다. 눈은 기존 구면의 홍채 색과 눈꺼풀 밑 음영을 수정했다. 머리의 2K 기본색·노멀·마스크는 기존 모발 면의 흐름을 따라 짙은 다발, 가는 가닥과 일부 흰머리를 표현한다.
- DiffuseReference.png는 이 작업을 위해 OpenAI ImageGen으로 만든 가상의 49세 한국인 남성 정면 자료다. 외부 사진과 실존 인물 자료를 사용하지 않았다. 투영 및 피부 세부 묘사에 사용했고 비교 이미지에는 3D 렌더만 넣었다.
- 기존 모델이 사용한 [MakeHuman Community 데이터](https://github.com/makehumancommunity/makehuman/tree/a8bc2d54ff0ac92e78ff71431b1023eda42bf482/makehuman/data)의 base.obj, asian-male, universal-male, 볼 모프, default.mhskel 및 default_weights.mhw와 [MakeHuman System Assets](https://static.makehumancommunity.org/assets/assetpacks/makehuman_system_assets.html)의 middleage_asian_male, short04, eyebrow009, high-poly eyes, brown_eye, male_casualsuit05, shoes05는 [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) 자료다. 기존 캐릭터에 포함된 베이스, 의상, 헤어, 눈 및 리그를 유지했다. 이번 변경에 추가 외부 모델이나 모션은 없다.

## 재현

수정할 때는 텍스처가 내장된 최종 파일을 연다. 아래 도구는 같은 폴더의 원본을 덮어쓸 수 있어 재생성은 별도 사본에서 실행한다. 작업 폴더는 프로젝트 루트 아래 Temp/ManFace다. Unity를 닫아 두거나 별도 사본을 사용한다.

1. Source/CH_Resident_Man_Fabric.blend를 Blender 백그라운드에서 열고 `-P studio.py -- before`로 UV와 이전 렌더를 추출한다.
2. NumPy와 Pillow가 있는 환경에서 `python bake.py skin eyes hair`를 실행해 Temp/ManFace/Maps를 생성한다.
3. 같은 원본에서 `-P studio.py -- apply`로 새 파일을 저장한다. 생성 파일에서 `-P studio.py -- after`로 확인한다. `blender -b --factory-startup -P verify.py -- Source/CH_Resident_Man_Fabric.blend CH_Resident_Man_Portrait.blend`로 불변 항목을 검사한다.
4. Unity의 얼굴 텍스처만 갱신할 때는 기존 .meta를 유지한다. Hair와 Brows는 URP Lit의 반투명 재질이다. 피부와 모발의 마스크는 R 금속성, G AO, B 디테일, A 평활도 순서다.
