# MirimCarKey

- 사용 파일은 Assets/World/CarKey01/MirimCarKey.prefab. URP Lit 10종, 약 181 × 39 × 18 mm. 리모컨 중심 피벗. 렌더 전용이며 별도 충돌체나 판정 코드 없음. 기존 프리팹, 단서와 씬은 변경하지 않음.
- Blender 5.3 절차 모델링. 외부 모델·텍스처 없음. 장식 번호 07은 Windows 맑은 고딕을 메시로 변환. 폰트 파일 미포함.
- 이 폴더에서 blender -b --factory-startup -t 3 --python-exit-code 1 -P make_key.py 실행. 생성한 MirimCarKey.fbx를 Assets/World/CarKey01에 복사하고 Unity 임포트 완료 후 프로젝트 루트에서 unity command script eval --code (Get-Content -Raw ArtSource/CarKey01/Import.cs) 실행. Unity 6000.7.0f1에서 별도 미리보기 씬으로 검증.
- 프리뷰 재생성은 blender -b MirimCarKey.blend -P preview.py.
