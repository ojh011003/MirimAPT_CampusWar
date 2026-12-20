# B1 배전함 02

모델은 Blender 5.3 bmesh 자체 제작. 도장 표면에만 ambientCG PaintedMetal013 1K JPG (CC0 1.0, https://ambientcg.com/a/PaintedMetal013 ) 사용. [GitHub 원본 미러](https://github.com/zuujis-cc0/ambientcg-materials-painted-metal/tree/ad9485911accd969cb11a7dbc67251cdef08aab5/PaintedMetal013/1K-JPG). Color는 회녹색 도장과 녹으로 재조색, Metalness와 Roughness는 URP 마스크의 R과 A로 조정, NormalGL은 Grain.jpg로 복사. 한글 표기는 자체 작성한 문구를 Windows 맑은 고딕으로 래스터화. 글꼴 파일 미포함.

1. 이 폴더에서 blender -b --factory-startup -t 2 --python-exit-code 1 -P cabinet.py 실행. cabinet.bin은 Unity 좌표, 미터 단위로 그룹·재질별 정점, 법선, UV 기록.
2. Windows PowerShell에서 Markings.ps1 실행 후 Markings.png를 Assets/World/Opening/Resources/Breaker02에 복사.
3. 프로젝트 루트에서 Unity CLI script eval --code에 Import.cs 전체 내용을 전달. 프로젝트 이동 시 상단 원본 경로 확인. 기존 에셋 ID를 유지하여 메시 및 재질 갱신. Cabinet.prefab의 Door와 Switch0~5를 OpeningScene이 조작.
4. 검토용 PlayWindow의 MirimV4 Play에서 Preview.cs를 같은 방식으로 실행하면 프롤로그를 시작하고 Repair를 직접 호출해 Closed, Open, Reset PNG 기록. 실제 입력 시연은 배전함 앞에서 손전등을 켜고 E 길게 누르기.
