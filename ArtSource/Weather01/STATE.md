# 미림아파트 · 장마 야간 검토본

Temp/WeatherReview 복사본의 Assets/Weather01/NightRain.unity를 열어 Game 창에서 Play. 현재 검토본은 제작 시작 시점의 Temp/PlayWindow 복사본을 기준으로 한다. 다른 세션의 이후 변경은 자동으로 따라오지 않는다. 원본 씬, 패키지, 설정과 빌드 목록을 변경하지 않았다.

- F8은 비, 창문 물방울, 추가 파문, 안개, 빗소리와 Volume 보정을 비교한다. 검토 씬에서 직접 바꾼 조명색 및 기존 보도 반사는 유지된다.
- Monsoon은 플레이어 위치와 거리에 따라 색과 밀도를 보간한다. Rain Night는 전역, 나머지 11개는 구역 Volume이다. First person 카메라 후처리와 깊이 텍스처 활성화, Volume 마스크 0과 2. Bloom 0.39, Threshold 0.89, 전역 노출 -0.25, 채도 -24, Film Grain 0.18. 모션 블러와 심도 흐림은 추가하지 않았다.
- 비는 GPU에서 카메라 근처 8700개 빗줄기와 2300개 지면 효과, 처마 네 곳의 낙수를 계산한다. 80m 범위 512×512 정적 높이 맵과 단지 지붕 경계로 가린다. 움직이는 차폐물과 16cm보다 작은 돌출부의 정확한 차폐는 보장하지 않는다. 실제 광선 산란 대신 깊이와 노이즈로 뿌연 공기를 표현한다.
- 두 60초 루프는 기존 프로젝트가 합성한 ArtSource/Audio01의 RainOutdoor와 RainV3에서 복사했다. 각각 Outdoor.wav와 Booth.wav로 넣었다. 반사는 기존 CourtyardRain을 사용하고 Exterior01/Paving.shader의 복사본을 Runoff로 확장했다. 외부 에셋 없음.
- NightRain.zip은 Weather01 폴더와 메타를 압축한 보관본이다. 개별 실행 파일이 아니며 같은 기준 프로젝트의 기존 건물과 게임 에셋에 의존한다. 복원 시 독립 복사본의 Assets 아래에 해제한다. 새 기준 씬으로 재생성할 때는 Source의 WeatherBuild.cs와 WeatherQA.cs를 독립 검증 프로젝트 Assets/Editor에 놓고 WeatherBuild.Run을 실행한다. 출력 씬을 덮어쓰므로 편집 중인 씬에는 실행하지 않는다. 지붕 구조가 달라지면 높이 맵을 다시 굽는다.
- Unity 6000.7.0f1 URP 17.7.0으로 DX11 편집기 렌더 및 구역 전환 수치, DX12 Game 플레이 상태, 두 AudioSource와 리스너 1개, 콘솔 오류 0 확인. Views/Play.png는 플레이 중 캡처다. 다른 시점은 배치 렌더로 마지막 파문 강도 수정 전이며 경비실 실시간 모니터와 바닥 반사는 플레이 중에 갱신된다. 전체 빌드, 실제 음량 청취, 장시간 성능 검사는 미실행.
안개 조정 · Veil.shader의 최종 불투명도 배율을 지상 0.70, 지하 0.18로 조정했다. 카메라 높이 -1.75~0.05m에서 연속 전환한다. Views/CourtLight.jpg 및 GarageLight.jpg가 변경 후 플레이 캡처다.
