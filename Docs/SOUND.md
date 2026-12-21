# 미림아파트 야간일지 · 사운드 기획 v1

평소에는 음악을 줄여 비, 설비, 이웃의 생활 소리로 시간과 장소를 알린다. 플레이어가 자신의 걸음과 동행자의 걸음을 먼저 익힌 뒤, 들려야 할 걸음이 빠진 순간을 알아차리게 한다. [A 구현안](A_CLI.md)의 위장 귀신은 걸음 소리를 재생하지 않는다. 정상 주민도 매트에서는 소리가 작아지므로 단단한 바닥으로 돌아온 뒤 행동, 대사, 그림자를 함께 살필 수 있어야 한다.

## 임시 대화 음성

캐릭터 TTS 제작은 후순위다. 기존 대사와 민원 진행은 NightShift가 담당한다. 대화 중 E 또는 클릭으로 문장을 완성하고 다음 입력으로 진행한다.

1. [DialogueVoices.asset](../Assets/World/Resources/DialogueVoices.asset)을 선택한다. Inspector에서 기본 간격 0.04초, 문장부호 추가 지연 0.12초, 화자별 Pitch, Volume, Speed를 조절한다. 글자 간격은 기본 간격을 Speed로 나눈 값이다.
2. Recordings의 원문과 일치하는 항목에 AudioClip을 지정한다. 새 원문은 항목을 추가한다. 별도 DialogueSet은 DialogueLine.clip을 우선하고 비어 있으면 key로 조회한다. 등록 음성은 원래 피치로 한 번 재생하며 스킵이나 페이지 이동 시 정지한다.
3. 클립이 없으면 [DialoguePlayback.cs](../Assets/Game/UI/Dialogue/DialoguePlayback.cs)의 Synthesize가 실행 시 24 kHz 모노 40 ms 전자음을 만든다. 520 Hz에서 내려가는 기본음과 2배음을 합성하고 2 ms 페이드인과 제곱 감쇠를 적용한다. 외부 샘플이나 WAV는 필요 없다. MirimV4 인터폰으로 재현한다.
4. 문자·숫자 2~3개마다 재생하며 피치는 ±3.5% 변한다. 위장 중에는 표시 화자(차 키는 아저씨)를 사용한다. 본체로 드러난 귀신만 귀신 프로필을 쓰며 피치 ±22%, 간격 0.7~1.4배다. 이펙트 난수는 게임 난수와 분리한다.

## 1차 청취용 원본 5개

| 파일 | 길이 | 피크 dBFS | 들어볼 부분 |
|---|---:|---:|---|
| [경비원 작업화](../ArtSource/Audio01/guard_step.wav) | 0.46초 | −6 | 콘크리트 위 뒤꿈치 충격과 83ms 뒤 앞꿈치 |
| [주민 운동화](../ArtSource/Audio01/resident_step.wav) | 0.46초 | −9 | 같은 복도에서 더 가벼운 착지와 61ms 간격의 무게 이동 |
| [세대 철문 열림](../ArtSource/Audio01/door_open.wav) | 1.26초 | −6 | 걸쇠가 풀리는 소리와 철판의 떨림 |
| [세대 철문 닫힘](../ArtSource/Audio01/door_close.wav) | 1.26초 | −4 | 0.46초에 문틀 충돌, 이어지는 걸쇠와 잔향 |
| [마당의 비](../ArtSource/Audio01/courtyard_rain.wav) | 24초 | −13 | 넓은 빗줄기 사이로 좌우에 흩어지는 물방울, 반복 경계 |

발소리는 각각 한 걸음이다. 경비원이 멈춘 뒤 주민의 남은 걸음이 들리는지 비교한다. 문은 현재 ApartmentDoor의 전체 이동 시간에 맞춘 시안이다. 게임 연결 시 중간에 막히거나 반대로 움직이면 닫힘 충격이 잘못 나지 않도록 이동음과 끝점 충격을 분리한다. 야외 비는 실내 진입 시 고역과 음량을 줄이고 지하에서는 설비음으로 전환한다.

## 후속 후보 · 이번 제작 제외

| 영역 | 제안 |
|---|---|
| 보행 | 젖은 아스팔트, 보도블록, 웅덩이, 계단, 타일, 장판, 금속, 매트, 흙. 걷기·달리기·회전과 신발별 변형 |
| 문과 설비 | 공동현관, 경비실, 방문, 욕실, 방화문, 기계실. 승강기 호출·도착·개폐·모터·제동 |
| 환경 | 경비실 시계와 형광등, 복도 생활음, 계단 난간, 세대 냉장고·배수관, 옥상 강풍, 주차장 환풍기, 기계실 펌프 |
| 날씨 | 지붕·창문·나뭇잎·처마에 닿는 비와 배수구 물소리 |
| 상호작용 | 손전등, 무전기, 인터폰, 열쇠, 부적, 경비일지, 택배, 자동차, 전등, 호흡과 옷깃 |
| 민원과 결과 | 접수·완료, 목표, 코인, 구매, 선택, 감봉·해고, 근무 시작·종료. 종이와 도장 질감 활용 |
| 공포 | 빈 계단의 걸음, 끊기지 않는 인터폰, 빗소리 소실 등은 판별 단서와 겹치지 않는 구간에서만 검토. 정체 공개 후 마찰음·심박·퇴마·사망 연출 |

## 재생성과 검수

프로젝트 루트에서 Python과 NumPy 2.5.1, SciPy 1.18.0으로 실행한다. 같은 이름의 원본 5개를 다시 쓴다.

```powershell
python -B ArtSource/Audio01/build.py
```

[합성 폴더](../ArtSource/Audio01)의 steps.py, door.py, rain.py에 고정 난수 시드와 합성 설정을 보관한다. 외부 녹음·샘플 없이 이 프로젝트용으로 코드 합성했다. build.py는 48kHz PCM 24비트로 출력한다. 비만 스테레오이며 위치가 있는 효과음은 모노다. 저장 후 전체 PCM 일치, 포맷, 클리핑, 단발음 양 끝의 무음, 비의 반복 경계 변화량을 검사한다.

청취 순서는 야외 비 → 세대 철문 열고 닫기 → 복도 두 사람 보행 → 경비원만 정지 → 같은 길에서 위장 귀신과 동행이다. 게임 연결 후 [QA](QA.md)에 따라 재질 경계, 정지·재출발, 문 막힘과 역전, 빗소리 3회 반복, 주민 단서가 환경음에 묻히는지 확인한다.

## 발소리 2차 청취안

[6초 비교](../ArtSource/Audio01/StepsV2/walk_preview.wav)에서 처음 다섯 걸음은 작업화, 3.31초부터 다섯 걸음은 운동화다. 원본의 두 번 반복되는 음높이 하강을 빼고 밑창이 스치고 눌리는 소리와 짧은 앞꿈치 접촉을 겹쳤다. 각 걸음의 마찰과 접촉 시점을 바꿨다. 복도 반사음은 비교 파일에만 넣었다.

프로젝트 루트에서 같은 환경으로 `python -B ArtSource/Audio01/walk_v2.py` 실행. StepsV2에 비교 파일과 단발음 guard_step.wav, resident_step.wav를 생성한다. 첫 접촉의 중심은 파일 시작 후 약 67ms이므로 애니메이션 동기화 시 고려한다. 1차 원본은 그대로 유지한다.

## 발소리 3차 청취안

[작업화 5걸음과 운동화 5걸음](../ArtSource/Audio01/StepsV3/walk_preview.wav). 2차의 짧은 충격과 개별 파열음을 제거하고 연속적인 밑창 마찰과 체중 이동으로 합성한다. 2차와 보행 시점, 복도 반사, 비교본 RMS −26.47 dBFS를 맞췄다. 프로젝트 루트에서 같은 환경으로 `python -B ArtSource/Audio01/walk_v3.py` 실행. build.py와 walk_v2.py의 필터·미리듣기 함수를 사용하며 StepsV3 안의 WAV 3개만 갱신한다.

## 운동화 4차 청취안

[콘크리트 복도 8걸음](../ArtSource/Audio01/StepsV4/walk_preview.wav). 밑창의 여러 접촉점에 하중이 분산되는 시간, 뒤꿈치와 앞꿈치의 간격, 고무가 미끄러지며 감속하는 마찰을 걸음마다 다르게 합성한다. 짧은 순간에 집중되는 음량을 눌렀다. 각 0.52초의 sneaker_01~08은 복도 잔향을 제외한 단발음이며 5초 미리듣기에만 반사를 적용했다. 기존 환경에서 프로젝트 루트 기준 `python -B ArtSource/Audio01/walk_v4.py`로 StepsV4의 WAV 9개를 재생성한다. build.py와 walk_v2.py 필요.

## 운동화 5차 청취안

[콘크리트 복도 8걸음](../ArtSource/Audio01/StepsV5/walk_preview.wav) · [합성 코드](../ArtSource/Audio01/walk_v5.py). 프로젝트 루트에서 기존 Python 환경으로 `python -B ArtSource/Audio01/walk_v5.py` 실행. build.py의 24비트 기록기 사용. 고정 시드로 7개 배합 중 인덱스 6을 출력한다. 48kHz 모노 sneaker_01~08은 홀수 왼발·짝수 오른발로 0.49초씩이다. 4.865초 스테레오 미리듣기에만 좌우 시간 및 음량 차이와 복도 반사를 넣는다. 미리듣기는 게임용 단발음과 별도다.

[Turchet 2016](https://www.lucaturchet.it/PUBLIC_DOWNLOADS/publications/journals/Footstep_sounds_synthesis.pdf)의 그림 2와 신발·재질별 합성 방법, [Serafin 등](https://vbn.aau.dk/ws/portalfiles/portal/18424996/serafin_turchet_nordahl.pdf)의 바닥과 신발 성분 분리 개념을 참고했다. 외부 코드·음원·수치 데이터·도표를 반입하거나 배포하지 않는다. 논문 열람만 했으며 자료의 재사용 라이선스는 적용하지 않았다. 측정값 대신 직접 설계한 시간 곡선으로 뒤꿈치에서 앞꿈치로 넘어가는 힘을 근사하고 짧은 마찰과 굽힘을 따로 합성했다.

## 운동화 6차 · 실측 통계 기반 일반 개발 시안

[8걸음 듣기](../ArtSource/Audio01/StepsV6/walk_preview.wav). 48kHz 24비트, 개별 모노 0.51초 8개와 스테레오 5.55초. 지하 녹음의 감쇠 특성이 일부 남아 복도 적용 때 잔향 중복을 확인한다.

- 사용자가 이번 분석에 허용한 참고 자료는 sturmankin의 [concrete_11a_sneakers_walk.wav](https://freesound.org/people/sturmankin/sounds/272259/) 공개 HQ MP3 미리듣기다. [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). 외부 파형은 메모리 분석에만 사용했다. 별도 보관·재생 샘플 사용 없음. 대회 FAQ에서 사전 분석 수치 사용 허용 여부는 확인되지 않았다. 출품본 반입 보류.
- 선택적 분석 재현은 루트에서 `python -B ArtSource/Audio01/measure_v6.py`. requests와 기존 FFmpeg 실행 파일로 스트림을 디코딩한다. 검출한 64개 중 큰 피크와 마지막 불완전한 구간을 제외한 59개를 고역 비중 순으로 20·20·19개씩 나눠 25대역의 시간별 상대 에너지 중앙값만 shoe_stats.json에 기록한다. 도구는 번들하지 않는다.
- 오프라인 합성은 `python -B ArtSource/Audio01/walk_v6.py`. 프로젝트의 build.py와 NumPy, SciPy 사용. 고정 시드의 새 난수 신호에 그룹 통계로 계산한 음량 변화를 적용한다. 정적 소음량 차감, 착지 피크 완화, 앞쪽 마찰과 발끝 강도 및 좌우 시차 변화 포함. 원본 녹음과 외부 구현 코드는 필요 없다.

## 운동화 7차 · 착지 후 울림 조정

[8걸음 듣기](../ArtSource/Audio01/StepsV7/walk_preview.wav). V6의 집계값을 재사용해 저음 대역 사이의 비율을 시간에 따라 고정하고 착지 뒤 저음을 빨리 감쇠했다. 첫 접촉 피크도 완화했다. 루트에서 `python -B ArtSource/Audio01/walk_v7.py` 실행. walk_v6.py와 같은 의존성, 네트워크 불필요. V6와 같은 보행 간격과 평균 음량으로 비교 가능.

## 마당의 비 2차 · 48초 반복

[연속 재생용 비](../ArtSource/Audio01/RainV2/courtyard_rain.wav). 48kHz 24비트 스테레오. 기존 마당 비의 평균 레벨을 유지하고 배수구 물방울의 음높이 변화와 공명음을 제거했다. 바닥에 빗방울이 흩어지는 소리만 약하게 섞었다. 프로젝트 루트에서 `python -B ArtSource/Audio01/rain_v2.py`로 재생성. 외부 음원 없음. Unity 적용 시 AudioSource의 Loop를 켜고 전체 구간을 반복한다.

## 마당 비 3차 · 조용한 밤비

[60초 스테레오 루프](../ArtSource/Audio01/RainV3/courtyard_rain.wav). 48kHz 24비트. 먼 비의 고역과 개별 빗방울 수를 줄이고 비가 뜸해지는 간격을 불규칙하게 설정했다. 맑게 울리는 효과음은 없다. 프로젝트 루트에서 `python -B ArtSource/Audio01/rain_v3.py`로 재생성한다. 기존 코드의 PCM 기록기를 사용한 자체 합성이다. 평균 −43.5dBFS로 설정했으므로 V2와 비교할 때 자동 음량 보정을 끈다.

## 경비실과 야외 빗소리
V3는 경비실 내부용으로 유지한다. [야외 전용 60초 루프](../ArtSource/Audio01/RainOutdoor/courtyard_rain.wav)는 V3와 같은 강약 흐름에 포장면 빗방울과 좌우 도달 시간 차이를 더했다. 48kHz 24비트 스테레오, RMS −38.5dBFS. 기존 환경에서 `python -B ArtSource/Audio01/rain_outdoor.py`로 재생성한다. rain_v3.py와 build.py를 사용하며 외부 소스 없음.

## 야간 순찰 · 기본 공포 배경음 시안

[96초 스테레오 루프](../ArtSource/Audio01/night_patrol.wav). 레 저음 위로 반음씩 하강하는 짧은 건반 동기를 남긴다. 비·효과음은 별도다. 직접 작곡하고 코드로 현과 건반, 잔향까지 합성했다. 외부 음원·샘플 없음. 프로젝트 루트에서 기존 Python 환경으로 `python -B ArtSource/Audio01/night_patrol.py` 실행. build.py의 선택적 반복 출력 사용. 48kHz 24비트, RMS −34dBFS. 순찰 중에는 낮게 깔고 주민의 발걸음이 들리는지 확인한다.

## MirimV4 Unity 재생
Assets/World/Audio01/Resources/MirimAmbience에 RainOutdoor, RainV3, night_patrol을 각각 OutdoorRain, GuardRain, NightPatrol로 복사했다. 세 소스는 Vorbis 품질 0.85 스트리밍을 사용한다. MainMenuController와 PatrolAmbience는 NightPatrolMusic을 통해 같은 2D 음악 소스 하나를 공유한다. MainMenu와 MirimV4를 오갈 때 재생 위치를 유지하고 Music Level 1.0에 전체 음량 설정을 적용한다.

Patrol.Awake에서 1인칭 카메라에 PatrolAmbience를 연결한다. 두 빗소리는 같은 DSP 시점에 시작한다. Rain Level 0.75로 경비실 문턱 앞뒤 45cm에서 선형 혼합하며 지하에서는 비가 사라진다. 다른 지상 구역은 야외와 동일하다. 장마 별도 검토본은 Monsoon이 비 두 종류를 이미 재생하므로 통합할 때 빗소리 중복을 피한다.

### 장마 통합 이후
MirimV4에서 Monsoon이 PatrolAmbience.SetWeather로 처마·복도·세대·계단의 차폐와 옥상 강도를 전달한다. 야외 빗소리만 별도 자식에서 저역 통과 필터를 적용해 음악과 경비실 비에는 영향을 주지 않는다. F8을 끄면 비만 사라진다.

## 1번 프롤로그 · 배전함과 돌진
[7.9초 시청용 믹스](../ArtSource/Audio01/OpeningPreview.wav)는 플레이 대기 구간을 줄이고 기존 암전 충격은 제외한 예시다. [효과음 연결](../Assets/Game/Audio/OpeningAudio.cs)은 배전함과 주민, 돌진하는 괴물의 서로 다른 위치에서 재생한다.

- E 점검 2초 중 첫 0.667초에 PanelOpen의 걸쇠·경첩·멈춤 소리를 낸다. 이후 Repair의 접점 5개를 스위치가 올라가는 시점에 맞춘다. E를 놓거나 조준에서 벗어나면 작업음을 멈추며 재개 시 진행도에 맞춰 재생한다.
- 점검 완료 뒤 기존 노크 대신 플레이어 뒤 주민 위치에서 Presence가 울린다. 다시 확인하고 E로 복전할 때 뚜껑은 열린 상태를 유지한다. 1.65초 수리 뒤 Breaker가 재생된다.
- 돌진 0.74초에 Charge의 가속하는 여섯 발과 RushVoice를 겹친다. 도착 후 기존 충격과 이명은 유지한다.
- 루트에서 `python -B ArtSource/Audio01/opening_audio.py` 실행. 같은 디렉터리의 opening_panel.py, opening_creature.py, opening_charge.py에서 시드와 합성값을 관리한다. 외부 소스 없이 직접 합성한 48kHz 24비트 모노 WAV 6개는 Assets/World/Opening/Resources/OpeningAudio에 저장한다. [검사 코드](../ArtSource/Opening01/OpeningAudioTest.cs)는 OpeningQA의 Assets/Editor 복사본에서만 사용한다.

## 1번 프롤로그 · 채택본 V2
위 프롤로그 1차 조합을 대체한다. PanelV2의 PanelOpen, Inspect, Repair, Breaker를 점검 시작·문 열림 완료·복전 준비·복전 완료에 각각 연결했다. Presence와 암전 충격은 유지한다. 돌진 시 목소리를 빼고 최초 24kHz 돌진음의 간격과 음량을 보존해 48kHz로 변환하고 0.74초 끝에서 10ms 페이드한다.

프로젝트 루트에서 `python -B ArtSource/Audio01/opening_v2.py`로 승인된 원본을 적용한다. 원본을 다시 만들 때는 먼저 ArtSource/Audio01/OriginalPreview 아래의 Export.ps1과 panel_v2.py를 루트에서 실행한다. opening_audio.py는 과거 버전 미리듣기와 OpeningV1 보관본만 만든다. 게임의 Presence.wav는 해당 보관본과 같다.

## 플레이어 운동화와 지하주차장
[일반 한 걸음](../ArtSource/Audio01/StepsV7/sneaker_01.wav) · [주차장 한 걸음](../ArtSource/Audio01/GarageStep.wav). 기존 7차 합성본 8종을 사용한다. 프로젝트 루트에서 `python -B ArtSource/Audio01/garage_steps.py`로 지상 원음 및 직접 계산한 천장·벽·기둥 반사와 주파수별 감쇠를 가진 지하 전용 스테레오 잔향 8개를 Resources/PatrolSteps에 배치한다. 별도 공간 녹음 사용 없음. V6의 CC0 분석 통계와 출품 보류 조건은 유지한다.

Patrol의 CharacterController.Move 직후 수평 실이동 거리와 바닥 접촉을 확인한다. 정상 속도에서 보행 0.405초, 달리기 0.275초 간격에 맞는 거리로 양발을 교대한다. 발 높이 −1.9m부터 −3.65m까지 지하 반사를 보간한다. 걷기·달리기 게인은 0.43·0.59이며 이동 중단 후 잔향은 끝까지 둔다.

### 플레이어 발소리 조정과 세대 철문
위의 보행·달리기 원래 게인에 플레이어 전용 양발과 지하 잔향 채널 모두 1/3을 곱한다. 돌진음과 다른 채널은 유지한다. 세대 철문 2종은 `python -B ArtSource/Audio01/install_doors.py`로 0.46초를 기준으로 이동과 끝점 클립으로 나눈다. ApartmentDoor.Kind.Unit만 적용하며 막히면 정지, 역전하면 실제 각도부터 재생한다.
