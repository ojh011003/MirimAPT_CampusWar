# V4 환경 검토본

- 검토 씬은 Assets/EnvironmentArt/Review.unity. V4 씬 복사 후 건물 인스턴스를 풀었으므로 이후 원본 변경은 자동 반영되지 않는다. 메인 씬과 빌드 설정은 그대로다.
- 22개 표시용 프리팹. Car는 독립 샘플이며 씬에는 기존 차체와 CarTrim을 사용한다. MachineDoor, Desk, Kitchen, Bed 계열도 기존 형상에 추가하는 부품이다. CCTV는 검토용 정지 화면, 열쇠는 시각 소품이다. 같은 번호판을 공유한다.
- Unity 6000.7.0f1 별도 Temp/EnvReview 복사본에서 294개 렌더러의 재질 교체와 108세대, 문짝 438개를 확인했다. ValidateV4.CheckMap의 대상 경로를 검토 씬으로 바꿔 실행했고 오류는 0건이다. 6000.7.1f1과 플레이어 빌드는 미검증이다. Review 폴더에 6개 시점 캡처가 있다.
- 생성기는 별도 복사본 Assets/Editor에만 두고 실행한다. Surfaces.py에 출력 폴더 Assets/EnvironmentArt/Textures를 인자로 전달한다. 기존 Textures의 CCTV용 JPG 4개를 보존한다. ArtSource/World/UnityV4/ValidateV4.cs에서 Rebuild 메서드를 제외하고 씬 경로를 검토 씬으로 지정한다. EnvironmentBuild.Build는 검토본을 다시 쓰므로 수동 변경이 있는 프로젝트에서는 실행하지 않는다.
- 병렬 작업은 ParallelPrompts.md 기준이며 Detail 하위 카드별 납품 후 통합 담당자가 기존 형상과 중복 여부를 확인한다.
