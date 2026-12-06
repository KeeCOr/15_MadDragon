# MadDragon 업데이트 내역서

## 2026-09-21 / 전투 HUD 정보 우선순위 개선 (소스 반영, Unity 미검증)

- 목표 예시 화면을 `docs/design-references/2026-09-21-battle-hud-three-zones.png`로 먼저 제작했다.
- `MobileBattleHud`의 한 줄 상태 표시를 시간·목표 기지 HP·보상 세 영역으로 분리했다.
- `BattlePriorityModel.BuildHudStatus`를 추가해 문자열 구성, 음수 보정, 안정/경고/위험 시간 단계를 Unity UI에서 분리했다.
- `MobileBattleHudTests`에 영역별 문구, 경고/위험 색상, 음수 보정 검증을 추가했다.
- 독립 .NET 스모크는 11/11 통과했다. Unity EditMode 테스트, 씬 실행, Windows 빌드는 실행하지 않아 미검증이다.
- `MadDragon_v0.6.2_portable.exe`는 갱신하지 않았다.

## 2026-07-03 / v0.6.2 Result Panel Raid Feedback

- 프로토타입 결과 패널이 전투 승패만 보여주던 상태에서, 레이드 손실 요약과 다음 행동 힌트를 함께 보여주도록 연결했다.
- `RaidResultPanelText`를 추가해 결과 화면 제목/본문 문구를 Unity UI와 분리했다.
- `TestBootstrap.EndGame`은 `BuildCurrentRaidForecast()` -> `RaidResultSummaryModel.Create()` -> `RaidResultPanelText.Create()` 흐름으로 결과 패널 텍스트를 구성한다.
- 결과 본문에는 파괴 건물 수, 획득 골드, 획득 무공, 저장 자원 손실, 지갑 자원 손실, 총 손실, 다음 방어 행동 힌트가 포함된다.
- `RaidResultPanelTextTests`를 추가해 승리 제목, 패배 손실 요약, 음수 보상 보정/요약 누락 폴백을 검증했다.
- 프로젝트 버전을 `0.6.2`로 올리고 Windows portable 산출물을 갱신했다.

## 2026-07-03 / Raid Summary Independent Logic Check

- Unity Test Runner XML 생성을 여러 차례 재시도했지만 XML 파일은 생성되지 않았다.
- Unity batchmode는 스크립트 컴파일과 Windows 빌드를 return code 0으로 종료했다.
- 대체 검증으로 `_temp/raid_summary_logic_check_20260703`의 독립 .NET 콘솔 프로젝트가 실제 소스 파일을 링크해 4개 시나리오를 통과했다.
- 확인 출력: `RaidResultSummaryModel independent C# check passed: 4 scenarios`.

## 2026-07-02 / Raid Result Summary Model

- `RaidResultSummaryModel`을 추가해 레이드 결과를 플레이어가 읽기 쉬운 문구 구조로 변환했다.
- `RaidResultSummaryModelTests`로 방어 성공, 좁은 침투, 본진 파괴 케이스의 손실/힌트 문구를 고정했다.

## 2026-07-02 / Raid Defense Readability Recheck

- 기존 구현을 확인했다: `RaidLossCalculator`, `RaidForecast`, `ResourceStorageSystem`, `CampaignHubScreen`, `BaseManagementScreen`, `TestBootstrap.BuildCurrentRaidForecast`.
- 남은 구현 과제는 계산 자체가 아니라 결과/위험 문구를 실제 UI에 명확히 연결하는 것이었다.

## 2026-06-28 / v0.6.1 Representative Resource Refresh

- `Assets/Resources/MadDragonArt/Buildings/player_castle.png`를 같은 경로에서 교체했다.
- `GeneratedArtLibrary` 경로와 Unity `.meta`를 유지해 기존 프리팹 참조 안정성을 보존했다.
- 원본 백업: `_temp/asset_backups/2026-06-28_player_castle/player_castle.original.png`.


## 2026-11-04 UI 프레임·문자·버튼 역할 점검

사용자 직접 요청에 따라 Codex가 현재 소스를 수정했다. 주 행동 Play/Collect는 기존 채움형을 유지하고 Prep/Base/Hub 등 보조·복귀 버튼에 윤곽선 변형을 적용했다. 기존 액션 콜백·재화·수치·배치는 유지한다. 소유 변경은 MobileUiFactory와 세 화면의 SecondaryButton 호출부다. 실제 최종 검증 결과는 전체 UI 감사 보고서의15번 항목을 참조한다. 배포본은 교체하지 않았다.


### 2026-11-04 전체 UI 점검 최종 확인

최종 Windows QA 빌드 성공. 1280×720와 960×540 기지 관리 화면에서 Collect 채움 버튼과 Hub 테두리 버튼을 실제 확인했다. 기지 이동 클릭도 확인했다. 전투 전체 및 경제 밸런스 검증은 포함하지 않는다. 배포 EXE는 교체하지 않았다.

## 2026-11-07 전투 효과·원본 효과음 보강

사용자 직접 구현 요청에 따라 Codex가 C:/work/project-resume/games/15_MD의 활성 05_TestBattle 경로를 수정했다. origin KeeCOr/15_MadDragon.git / branch backup/2026-10-02-local을 확인했으며, 미등록 프로젝트이므로 날짜별 채팅 폴더를 원본으로 삼지 않았다. 기존 아트/UI/기획 변경을 보존했다.

- 실제 게임 화면 참고: Supercell 공식 Clash of Clans App Store 전투 스크린샷1(https://apps.apple.com/us/app/clash-of-clans/id529479190), Ironhide 공식 Kingdom Rush 설원 전투 화면(https://files.ironhidegames.com/ironhidegames-www-upfiles/original/Games/78a19c0b-b011-4401-a0ad-fd872181a5fb.jpg)을 직접 시각 확인했다. 플레이는 기존 판정/수치/타이밍 유지, 아트는 짧은 위치 기반 공격선·타격·주문별 실루엣 채택, UI는 HUD와 선택/사거리 표시를 가리지 않는 국소 범위만 채택한다. 화면 전체 번쩍임·상업용 자산 복사는 제외하고, MadDragon의 기존 Toony RTS 3D 유닛·카메라·HUD와 자체 합성 사운드로 구분한다.
- 공격/피격/사망: TestSimpleUnitAI와 테스트 타워의 확정 공격에 공격선, 실제 Unit/Building HP 감소에 타격 불꽃, 최초 사망에 흩어지는 파편을 연결했다. 0피해·죽은 대상 반복 호출은 효과를 만들지 않는다.
- 주문: 기존 차지 사용 성공 뒤 화염구의 범위 폭발, 실제 번개 대상의 낙뢰, 실제 HP 회복의 상승 십자, 실제 감속 대상의 얼음 가시, 실제 공격력 버프 대상의 붉은 상승선을 표시한다. 기존 화염구120/번개200/치유300/빙결5초/분노8초와 대상·범위는 바꾸지 않았다. 범위 조준 원과 텍스트만으로 완료한 것이 아니다.
- 소리: 외부 샘플 없이 결정적 노이즈/발진기/감쇠를 조합한 짧은 원본 SFX8종(공격·피격·사망·화염·번개·회복·빙결·분노)을 런타임 최초1회 생성·캐시한다. 각 cue는 다른 파형이며, 기존 identity BGM을 교체하지 않았다. 볼륨/음소거 API와 분리된 PlayerPrefs 키를 제공한다.
- 제한: 최대24개 국소 효과, 최대8개 AudioSource와8개 캐시 AudioClip, cue별60ms 소리 제한, 효과0.22~0.65초. 씬 소유 객체이며 장면 종료/비활성화/포커스 상실 시 효과·음성을 정리한다. 일시정지/포커스 상실 중 신규 cue와 재생 대기열을 만들지 않는다. 유닛 위치·콜라이더·전투 계산은 효과가 제어하지 않는다.
- 검증: TDD 초기 실제4개 실패를 확인한 뒤 구현했다. Unity2022.3.62f3 native headless EditMode 전체60/60, PlayMode2/2 통과. 실제 공격 HP·피격·사망·회복,5종 CastSpell/차지없는 재호출 무효, 서로 다른 파형/기하, 상한/수명/정지/포커스/정리를 검사했다. BGM 런타임 소유자·loop·실제 로드된30초 초과 clip도 검사했다.
- 한계: native 검사는 headless이며 GPU 최종 화면과 실제 스피커 청취는 미검증이다. 종료 후 가용 RAM3781MiB(C24.88GiB/D240.95GiB)로 대규모 Unity 빌드/GPU 작업의 안전한 peak 여유가 확인되지 않아 패키징을 보류했다. 이전 테스트 인스턴스는 종료 확인했고, 다른 Unity 작업은 건드리지 않았다. 지정 최종 배포 경로는 D:/CodexOutputs/MadDragon/MadDragon.exe 및 필요한 Data/DLL 보조파일이다. 이번 소스 변경이 기존 EXE에 반영됐다고 주장하지 않는다. 커밋/push/게시/설치/설정 변경 없음.

세부 원본 SFX 근거와 명령/미검증 범위: docs/audio/COMBAT-FEEDBACK-20261107.md.


## 2026-11-07 추가 생명주기 검토·최종 전달

기존 BattleFeedback는 OnEnable 이벤트 구독 자체가 없어 중복 구독 문제는 없었다. 초기화 완료/현재 소유자/활성 상태 방어만 추가했다. 볼륨0은 기존 음성을 즉시 Stop하고 이후 무음 cue도 재생하지 않으며, 볼륨 복원은 오래된 음성을 다시 시작하지 않는다. focus와 applicationPaused를 별도로 검사하여 포커스 복귀가 앱 일시정지를 해제하지 않는다. 게임 수치·주문5종·RNG·씬·원본 아트는 변경하지 않았다.

새 PlayMode3개 포함 RED5개 중2실패(volume0와 pause), 수정 후5/5 통과(review-red.xml/review-green.xml). 기존 Edit60/60 기록은 이전 검증이며 이번에 반복하지 않았다. TestBattle 씬에는 카메라가 없고 기존 SetupCamera가 카메라와 AudioListener를 함께 생성한다. 나머지4 활성 씬에도 AudioListener가 존재한다. 리스너 생성 코드는 수정하지 않았으며 실제 실행 로그에 no-listener 경고는 없었다. 실행 중 정확한 리스너 개수 계측은 하지 않았다.

정확한 Unity2022.3.62f3의 기존 MedievalRTS.Editor.MadDragonCliBuild.BuildWindows64 -outputPath를 사용했다. 이 메서드는 기존 enabled scene5개를 읽을 뿐 씬 생성/재작성 없이 빌드한다. 첫 씬 Assets/_Game/Scenes/05_TestBattle.unity 보존. 소스·리소스·씬·Packages·ProjectSettings278개 SHA가 빌드 전후 모두 일치했다. 기존 미커밋 아트/UI 삭제·변경은 보존했다.

최종 경로 D:/CodexOutputs/MadDragon/MadDragon.exe 및 필수 MadDragon_Data/MonoBleedingEdge/UnityPlayer.dll. stage142개 파일 91,642,431bytes를 final에 복사하여142/142 SHA 일치. 트리 SHA256 1548dddf0d8c1b78906beede6ede885e0c0eda71c172173b32c7847795f31233. 이전의 package pending 기록은 이 항목으로 갱신된다. Unity 버전 변경은 없다.

일반 stage EXE PID34424와 final EXE PID85412의 D3D11 메뉴(Play/Prep/Base)를 화면 저장 없이 직접 관찰했다. stage 후속 입력 중 다른 창 화면 전환이 발생하여 즉시 클릭을 중단했다. final은 클릭 없이 메뉴만 확인하고 종료했다. 실제 EXE 전투/주문별 외관과 청음은 미검증이다. 소스 실제 CastSpell/피해/정리 검증5/5와 혼동하지 않는다. final-runtime.log에 exception/error/shader/no-listener 오류는 없었다. QA는 D:/CodexWork/20261107-audio-vfx/15/. 새 wrapper/설치/상업 자산/유료작업/스크린샷 저장/commit/push/publish는 없다. 소유 Unity84032/69108/71712와 stage/final 프로세스만 종료했으며 타 Unity는 건드리지 않았다.

## 2026-11-07 테스트 BGM 음소거·유닛 애니메이션 연결

- BGM 부트스트랩은 `Application.isBatchMode`일 때 저장된 사용자 음소거 설정과 무관하게 음소거 상태를 먼저 적용한 뒤 재생을 시작한다. 자산 생성에 사용한 batchmode Unity 호출에는 `-noaudio`를 지정했다.
- Toony RTS의 Knight, Archer, Mage, Scout, Cavalry, Catapult 프리팹에 각 모델군의 Idle/Walk/Attack/Hit/Death 컨트롤러를 연결했다. 루트 이동량으로 걷기 상태를 갱신하고 실제 공격·피격·사망 이벤트에서 해당 트리거를 호출하며 Root Motion은 끈다.
- 핵심 루프(배치→전투→결과)와 전투 수치·판정은 변경하지 않았다. Unity Editor 자산 생성 명령은 성공했으며, 여섯 컨트롤러와 프리팹 참조를 정적으로 확인했다. 이번 응답에서는 테스트 스위트와 실제 씬 실행/청음을 수행하지 않아 최종 애니메이션·오디오 동작은 미확인이다.

## 2026-11-07 · 전체 게임 실제 화면 UI 재점검

MobileUiFactory의 기존 평면색 버튼을 프로젝트가 보유한 MadDragonArt/Ui 원화로 연결했다. Play/기본 진행은 파랑, Collect 등 보상은 금색, Danger는 빨강, Prep/Base/뒤로 등 보조 탐색은 어두운 패널이다. 9-slice와 텍스트 내부 여백을 적용하고 disabled/hover/pressed 상태를 유지한다. 패널 전체를 같은 장식으로 감싸지 않으며 게임플레이·값·세이브·3D 모델/애니메이션은 변경하지 않았다.

Clash of Clans 공식 App Store 실제 전투 화면: https://apps.apple.com/us/app/clash-of-clans/id529479190 . 채택: 행동/자원/전장 간 위계와 읽기 쉬운 버튼. 회피: 건물·캐릭터·로고 복제. 차별: MadDragon 기존 중세 금속/석재 원화와 RTS 화면 구성 유지.

Unity2022.3.62f3 기존 CLI 빌드 성공. 검증 전용 복사본에서 실제 Hub→Prep→Hub→Base→Back 콜백을 실행하고 960×540,1280×720,1600×900 9장 렌더 및 텍스트 preferred size를 확인했다. Collect/Play로 자원·진행을 변경하지 않았다. 증거: work/ui-svg-recheck/root/15-rendered/ 및 15-rendered-reviewed.log. 원본 UI 파일과 검증 복사본 SHA256 일치. 최종 배포 EXE 교체 없음. 별도 모델/애니메이션 작업 결과와 혼합하지 않는다.


## 2026-11-20 · 리소스·행동 피드백 추가 개선

8개 SFX 동시 출력에 여유를 확보하고 NaN/무한 음량을 차단했다.61EditMode+6PlayMode 통과, 최종MedievalRTS.Runtime.dll 및 배포파일 SHA대조. 기존QA 시작 장면·피격/회복/마법 도형과 전투규칙 유지. 청감·전체수동플레이 미실시.


<!-- GRAPHIC-TONE-20261121:START -->
## 2026-11-21 그래픽 톤 보정 및 최종 검증

- 기존 중세 RTS 모바일 명령 UI의 손그림 금속 표면을 테스트/준비 화면 버튼에도 재사용한다. 자원 지불·편성·공격 행동 규칙은 이번 그래픽 보정 범위 밖이다.
- TestBootstrap.CreateButton: MobileUiFactory.LoadChrome의 기존 button_gold(시작/설정),button_red(종료),panel_dark(그 외)를 PaintedFace 자식 이미지로 재사용한다. Image.Type.Sliced로 금속 모서리를 보존한다.
- 기존 부모 Image의 구매 가능/선택 색은3px 바깥 테두리로 남기고 버튼의 targetGraphic은 그림 표면으로 지정한다. 기존 enabled/disabled 및 액션 리스너와 클릭 영역은 유지한다.
- PaintedFace는 raycastTarget=false, live 텍스트의 내부 여백은 좌우12/상하5로 둔다. normal/hover/pressed/disabled 색 상태를 지정하며 수치와 행동 라벨은 읽을 수 있는 live 텍스트다.
- 기준/출처: 이 프로젝트의 기존 아트와 소스가 이번 국소 보정의 기준이다. 과거 외부 게임 레퍼런스 기록은 보존하지만 이번 작업에서 새로 직접 검토한 것으로 주장하지 않는다. 상업용 게임 그림을 복사하지 않았다.
- 생성/재사용: 새 이미지 생성 없음. 기존 Assets/Resources/MadDragonArt/Ui/button_gold.png,button_red.png,panel_dark.png 재사용.
- 실제 생성 프롬프트·참조 파일·요청 call/timestamp: C:\Users\bada\Documents\Codex\2026-10-20\new-chat\graphic-tone-generation-requests.json 및 C:\Users\bada\Documents\Codex\2026-10-20\new-chat\graphic-tone-asset-manifest.json. 원본과 프로젝트 복사본SHA256 일치 확인. 프롬프트 목표 비율과 실제PNG 크기는 별도 필드다.
- EditMode62/62 통과(XML 직접 확인).
- 주 실행자 직접 네이티브 확인:1280×720 메뉴→전투. 모든 화면3크기/전체 레이드 완주 검증으로 확대하지 않는다.
- 최종 배포: D:\CodexOutputs\MadDragon\MadDragon.exe | EXE SHA256 f5f73d8616a2500e0fb0223d83774e2d7f6a74c1bbdad772f4fefc9bf5812036 | payload/tree SHA256 ef33fcaabb8b52810f84a83d226792d068950122f714ea83b23f7befa9a5e31e | 런타임 137개 전체 바이트 검증. 버전0.6.2, preview=true. 임시 staging launcher 제거, 필요한 Unity 데이터/의존성 보존.
- 검증 근거: C:\Users\bada\Documents\Codex\2026-10-20\new-chat\graphic-tone-15-edit.xml; C:\Users\bada\Documents\Codex\2026-10-20\new-chat\graphic-tone-15-native.log; C:\Users\bada\Documents\Codex\2026-10-20\new-chat\graphic-tone-root-deliveries.json; 네이티브 관찰은 주 실행자 보고, XML/로그/배포 영수증은 이 문서 갱신에서 읽어 대조했다.
<!-- GRAPHIC-TONE-20261121:END -->

<!-- UI-QUALITY-20261121:START -->
## 2026-11-21 실제 게임 레퍼런스 기반 UI 구조 개선

- 기존 1280×720 허브/전투를 네이티브로 새로 관찰해 중복 HUD, 명령 겹침, 획득 정보 가림, 화면 밖 병력 선택 영역을 확인했다.

- Clash of Clans 공식 UI 개편 글과 실제 Battle/Edit Army 화면을 직접 확인했다. 채택: 전장 가시성, 출전 주 CTA, 행동 그룹. 제외: 순위/소셜/상점 기능 및 상업용 그림/아이콘/글자 복제. https://supercell.com/en/games/clashofclans/blog/news/weve-revamped-the-clash-of-clans-user-interface/

- Kingdom Rush Vengeance 공식 Steam 스크린샷은 UI 없는 홍보 화면이었다. 전장 가시성만 참고하며 HUD를 보았다고 주장하지 않는다.

- MobileBattleHud를 상단 현황/하단 명령의 단일 소유자로 정리했다. 병력/마법/전술/기지 개발은 한 번에 하나만 열리고, 기존 전술7개/마법5개/업그레이드4개와 준비/기지/정찰/수령/결과/재시작 동작을 유지한다.

- 허브는 실제 전장 위에 작전과 자원 정보를 배치하고 출전을 강조한다. 준비는 실제 병력/마법 충전 수/정찰 정보를 그룹화하며, 병력 편성 footer와 결과 전체 약탈 내역을 화면 안에 배치했다. 결과에서는 전투 UI를 숨긴다.

- 기존 PaintedFace 그림과 구매 가능 여부의 바깥 테두리를 보존했다. 얇은 전투 띠에는 장식 프레임을 중복하지 않아 글자가 금속 테두리 위에 놓이지 않는다. 새 이미지 생성 없음.

- 검증: Edit63/63, 실제 첫 장면 PlayMode1/1. 960×540/1280×720/1600×900 RenderTexture에서 총27상태의 버튼 bounds/겹침/44px 높이 및 결과 글자 높이를 검사했다. 결과 제목과 본문 잘림을 발견해 수정하고 재통과했다.

- QA 별도 company/product CodexLocalQA/MadDragon_UI_Quality_20261121. 배포는 원본 company/product로 복원해 별도 빌드했다. 최초 장면 지갑/병력은 메모리 상태이며 SaveSystem 호출이 없다. CUA 복원 시도1회가 무음 인수 없이 별도 프로세스를 생성해 즉시 종료했고 검증에 포함하지 않았다.

- 네이티브 최종: 최종 별도 QA 빌드960×540 전체 창을 CUA 메모리 이미지로 확인: 허브→준비→병력 편성→기사/화염구 구매→전투→병력/마법/전술/기지 개발→집결/공격. 공격 후 기사 이동과 트레이 닫힘 확인. 최종 결과 화면은 PlayMode 검사 범위이며 네이티브 완주 미검증. 중간1280 관찰은 OS 왼쪽 창 잘림으로 완전한 최종 커버리지에 포함하지 않음.1600 네이티브 미확인.

- 최종 D:/CodexOutputs/MadDragon/MadDragon.exe; 런타임142개 전체 staging과 SHA256 대조. EXE f5f73d8616a2500e0fb0223d83774e2d7f6a74c1bbdad772f4fefc9bf5812036; payload ee5841125aa7ba6d852db66c4e934eb843d826adc21348f7279d88485da7e734. 버전0.6.2 preview, revision ui-quality-20261121.

- 한계: 전체 레이드 완주와 모든 화면의 네이티브3크기 검증을 주장하지 않는다. 상세 C:\Users\bada\Documents\Codex\2026-10-20\new-chat\ui-quality-15-results.json. 새 스크린샷 파일/Drive 업로드/push 없음.
<!-- UI-QUALITY-20261121:END -->


<!-- GAME-METRICS-20261121:START -->
## 로그·지표·피벗 측정 구현 — 2026-11-21

로컬 로그 수집과 오프라인 피벗 집계를 실제 코드에 연결했다. 자동 QA는 사람 성과 자료와 분리한다. 이벤트·필드·공식·피벗의 기계 판독 계약은 GAME_METRICS_PLAN.json이다.

| 지표 | 분자/분모 또는 집계 | 단위 |
|---|---|---|
| 공격/방어 전투 승리 비율 | 승리 run_id 수 / 관찰된 승리/패배 run_id 수 | ratio_0_1 |
| 종료 시 실제 전투 보상 금 평균 | earned_gold 카운터 합 / 해결 전투 수 | gold/run |
| 기지 보관함에서 실제 수령한 금 | gold 실제 after-before 합 / 해당 없음: SUM | gold |
| 실제 무공을 소비한 강화 수 | 성공한 강화 event_id 수 / 해당 없음: COUNT | count |
| 해결 전투 시간 중앙값 | 같은 세션 종료시각-시작시각 / 해결 전투 쌍 수 | ms |

기본 표본은 human/playtest이며 QA·bot·automation·unknown을 섞지 않는다. 0 분모는 null, 종결 누락은 unresolved다. 같은 세션 단조 시계 시간은 pause/background를 포함한다. 사용자 이름·자유 입력·계정·IP·경로·원시 오류는 수집하지 않는다. 로그는 기존 게임 저장과 분리하고 외부로 전송하지 않는다.

검증: shared core18 + isolated final PlayMode MetricsFlowTests1/1. 실행 로그: D:/CodexBuilds/current/game-metrics-15-final-qa/telemetry/game-15/03c317ae-c9de-4758-8b9d-00d243028578.jsonl. 피벗: D:/CodexBuilds/current/game-metrics-15-final-qa/pivots. 빌드: Existing Unity build entrypoint passed; 142 runtime files matched final SHA-256.

제한: 현재 5개 계산 가능한 지표. 선택지 제공 분모/정찰 선택률/전체 경제원장은 후속 제안 BuildCurrentRaidForecast의 ClearFailure는 가정 계산이므로 실제 손실로 기록하지 않음 earned_gold는 보상 카운터이며 순이익·저장 정산 증거 아님 제어 QA는 저장 자원25/무공1을 넣고 EndGame을 호출했음. 인간 성과·실제 완주 수치 아님 소스/QA 검증과 새 최종 실행파일 전달은 분리 표기

<!-- GAME-METRICS-20261121:END -->


## 2026-11-29 NPC 보좌관 행동 안내 — 0.6.3 preview 전달 검증

작업 계약: implementation / 정본 C:/work/project-resume/games/15_MD / 승인된 NPC 추가 기준에 따라 기존 원정 지휘소·명령 HUD에 보좌관 짧은 대사를 제공하고 Windows 최종 EXE까지 검증한다. 기존 아트·병력·명령 잠금·보상·진행·동시 수정은 보존한다. 외부 게시/설치/엔진 업그레이드와 사용자 PC 전면 입력은 범위 밖이다.

원정 지휘소에서는 ‘전투 시작’, 전투에서는 실제 대기 아군의 명령 수락을 기다린다. 적/잠긴 명령·실패·다음 버튼으로는 진행하지 않는다. F2 접기, F3 안내 건너뛰기, F4 다시 보기는 독립 npc-advisor-v1.json만 변경한다. 기존 navy/gold 색과 보좌관 역할을 재사용하며 신규 외부 초상/자산은 없다. 안내 클릭은 전장 명령으로 통과하지 않도록 기존 overUI 판정에 포함한다. 준비/기지 모달을 덮지 않으며 일시정지 소유권은 바꾸지 않는다.

소스 검증: 실제 NUnit RED 1건을 확인한 후 전체 EditMode 68/68 통과(주요 순서·실패·복원·1280×720/1920×1080/960×540 경계). 정확한 Editor 2022.3.62f3 (96770f904ca7), 표준 -buildWindows64Player 성공. C 캐시를 바꾸지 않고 D 전용 mirror에서 Assets/Packages/ProjectSettings 전 파일 SHA-256을 정본과 대조했다. EXE와 Data/DLL을 포함한 137개 런타임 manifest를 검증하고 기존 배포를 보관 후 폴더 교체했다. launcher 해시만으로 변경을 식별하지 않는다.

최종: D:/CodexOutputs/MadDragon/MadDragon.exe, version 0.6.3, preview=true. EXE SHA256 f5f73d8616a2500e0fb0223d83774e2d7f6a74c1bbdad772f4fefc9bf5812036. MedievalRTS.Runtime.dll SHA256 97c6b745ba85a6ff6c3e5b9a9261979a3eee6f543fe7ad9213dc2df2201265d6. build-manifest.json SHA256 b6a04d30a356a25822ad4ed2aaee8783c17104279f39626260e6fcb70267e96d.

실제 최종 EXE headless 실행: 전용 D native-profile에서 실제 Play 버튼 UnityEvent → 실제 EnterBattle → Attack 버튼 UnityEvent → 실제 TestSimpleUnitAI.CommandAttack 수락/잠금 → 안내 완료 7검사 통과. 별도 프로세스 재시작 3검사로 완료 저장 복원을 확인했다. HP/자원/RNG/보상/완료 상태를 대입하지 않았다. 기본 SaveSystem 경로만 전용 profile로 보내고 명시적 사용자 경로는 보존한다. 음량 0 및 -noaudio, qa/automation metrics-root D 경로 사용. Win32 EnumWindows/IsWindowVisible/GetForegroundWindow로 실제 PID 31464(23회),29224(16회) 관측: 모든 소유 창 invisible, foreground=false. 두 실행 exit0, 프로세스 정리 완료.

근거: D:/CodexBuilds/tasks/npc-expansion-20261129/MadDragon/edit-tests.xml, build.log, source-snapshot.json, final-runtime-qa.json, native-profile/native-actions.json 및 native-restart.json. 최종 배포의 build-manifest.json/current-release.json. 예전 배포는 D 작업 폴더 previous-final에 보존했다.

한계: NullGfxDevice headless이므로 shader unsupported 경고가 있으며 GPU 렌더/사람 마우스 드래그/OS 전면 입력/시각 완성도/실제 전투 승리는 검수하지 않았다. 실제 UI callback과 게임 operation 실행을 증명하며 운영체제 입력 자동화와 구분한다. 사람 학습 효과 기준선·관찰 표본은 unknown, 기능 검증을 효과 입증으로 표시하지 않는다. 다음 확인은 사용 가능한 때 일반 실행에서 지휘소/전투 안내의 가독성을 보는 것이다.


## 2026-12-02 · 결과 사실/예측 분리와 미구현 강화 차단 — 0.6.4 preview 검증

실제획득과다음레이드가정분리/미구현방어강화구매차단을로컬최종실행본까지반영했다. 정본 C:/work/project-resume/games/15_MD, HEAD 88874ed031a7549efa65b0cf2c7787391f66c405 유지.

- 결과: 실제 earned_gold/earned_valor만보상으로표시. 전투별손실원장은없어 “Battle losses: not recorded”. 아래 “Next raid forecast / Assumption: clear defeat / Estimated…”는미래가정. 실제손실0을창작하지않음.
- 강화: 방어강화는효과준비중·구매불가/직접callback도무공미차감. 기존해금/공격력훈련효과·비용유지. HQ보호율강화UI가없어해당행동권유제거. 현재보관/지갑예상손실비교만안내.
- 검증: RED Edit6실패+Play4실패(기존정상2통과)+힌트3실패→Edit71/71통과. Whole Play14는13통과1실패(static metrics누적);별도runtime12+metrics1통과와원래geometry1(3크기)통과로distinct14coverage. 전체suitePASS라고부르지않음. 중간nographics Camera.Render SIGSEGV도보존.
- 공식 Unity2022.3.62f3 build exit0. final 승리21검사/패배20/재시작3 PASS exit0,창visible/foreground false(97/18/13samples). 기존자연이동>0.5u후 **무공5·치명피해를넣은통제fixture** 로실제성파괴승리/전군전멸조건검증. 자연전투완주·인간성과아님. 본문preferredHeight통과.
- 최종 D:\CodexOutputs\MadDragon\MadDragon.exe;137runtime/142전체파일,92,050,332runtimebytes. 새build와전체SHA일치. payload c1a2ebfe32bc21a688724edb3563f519c7edb057ccba7b3b98e8d68de1274078; runtimeDLL 3e1d49e13f7861814de7cf4eb0afbb4b1e8271546e83b93aedeb8c547e34cae8; EXE f5f73d8616a2500e0fb0223d83774e2d7f6a74c1bbdad772f4fefc9bf5812036;manifest c720ac36760ad86114487cbf29009c7016382d051a0e5d54b0b2f1a032245cf4. launcherSHA만으로변경판정하지않음.
- 이전전체 D:\CodexBuilds\tasks\persona-improvements-20261202\15\previous-final 보존. 사용자기존3파일SHA불변. 1884개이전input대비knownscope7개외변경/누락0, source/mirror1886파일일치. 기존오디오/NPC/아트/dirty/저장스키마/밸런스보존.
- 실패기록: 최초test float cast누락CS1503(RED미계상)→수정;whole-suite static metrics누적→독립확인;반복Camera.Render backend crash→미수정기록;Unity ProjectSettings CRLF→LF는normalize동일을확인해canonical bytes복원. 최초stage실패뒤연결command가옛final0.6.3을1회실행했으나version gate거부/미계상/최종미교체였음. 이후각단계성공반환을읽고stage→swap→newfinal0.6.4검증완료.
- 한계: GPU화면/사람가독성·자연승패·학습/재미효과는미검증. 외부게시/Drive쓰기/push/commit/설치/OS전경입력/스크린샷파일없음. own process0.

근거 D:/CodexBuilds/tasks/persona-improvements-20261202/15/final-integrity.json, red-*.xml, green-edit.xml, green-play.xml, green-play-runtime12.xml, green-play-metrics-isolated.xml, profiles/final-*/native-*.json. 원래dirty와분리한 D:/CodexBuilds/tasks/persona-improvements-20261202/15/scope-only.diff 및 before/ backup.

learning_result=applied; foundation_result=reused. 실제기존빌드/profile/QA contract재사용,공유core변경없음. 자체평가 accuracy/completeness/clarity/actionability/conciseness=4/4/4/4/4(4.0),구체근거/개선은15-result.json. 현재stage verified_local_preview_functional_with_runner_limitations. 다음은사용가능할때일반GPU화면에서결과/강화가독성확인.


## 순차 연출 보강 15 — 0.6.5 구현 / 실행본 검증 대기

- 실제 수락된 살아 있는 아군 이동 명령에만 0.6초 목적지 깃발·직선 의도 표시. 실제 기존 0.8 도착 거리 진입에만 0.35초 바닥 파동. 이동 경로 예측이나 전투 결과 예고가 아니다.
- 명령 잠금·이동 속도/장애물·사거리·피해·자원·세이브·기존 주문/타격/BGM/SFX는 유지. 사망/비활성 소유자, 포커스/앱 일시정지/시간 정지/비활성 관리자에서 정리하며 큐를 재생하지 않는다. 최대 24개, 원본 단순 선 형상, 새 외부 리소스 없음.
- 변경 전 Edit71 통과. 새 hook 미연결 RED7 중 의도한3 실패 → 전체 Edit78 / 실행18 / 통계 별도1 통과. 기존 Camera.Render nographics 충돌 경로는 재실행하지 않았다. 전체 Play suite 통과 주장은 하지 않는다.
- 담당: Claude Sonnet5.5 주 구현, Codex 독립 검증·버전/고정 opt-in 관찰/세 가지 작은 렌더 수명 검토 보완. 정본 C:/work/project-resume/games/15_MD; 최종 대상 D:/CodexOutputs/MadDragon/MadDragon.exe. 현재 이 문단 단계는 소스 반영이며 최종 실행 통과를 의미하지 않는다.
- 근거: D:/CodexBuilds/tasks/presentation-implementation-20261205/15. 실제 최종 검증 후 기존 문서에 결과를 추가한다. GPU 화면/실제 청감/사용자 미감·재미 개선 효과는 미검증.


## 순차 연출 보강15 — 최종0.6.5 확인

- 표준 실행본 D:/CodexOutputs/MadDragon/MadDragon.exe, 런타임142/전체147파일 반영. 후보와 최종에서 실제 생산 부대 이동 명령 수락1 → 정상 Update로2.20유닛 이동 → 기존0.8 이내 도착1 확인. 좌표/체력/시간 주입 없이 잠긴 재명령과 중복 도착을 구분. 최종 재실행은 완료 가이드 유지·과거 연출 재생 없음 확인.
- Edit78 + 실행18 + 통계 별도1 통과(새13개). 최대24개, 실제 이동/도착과 소멸, 사망·비활성·포커스·일시정지·중복 관리자 정리 확인. 다른 기존 원본1905파일·삭제38개·이전 최종142파일 보존, 원본3개 전체 바이트 역복원 가능. Unity가 정규화한 ProjectSettings 줄바꿈은 원본 형식으로 복구했고 실제 컴파일 입력과 정규화 후 모든 바이트 동일.
- DLL 5173348da61ec0d4ab1a84219dad5e0596f66b5940e0bfb661f6ab0cba7a28b4, payload c0eaef65a65deca42aafff24dfb7cae94bde8fd70197658c1f53f68d97802ec4. 로더EXE 해시만으로 변경을 판정하지 않는다. 기존 BGM/SFX·이동/전투/보상 규칙 보존.
- 표준 그래픽 빌드가5개 씬 level.resS를 생성해 구버전 대비5파일 증가. 기존 실제 빌드와 같은 설치된 UGUI1 소스를 D 전용 경로로 명시; 정본 패키지 설정은 그대로. 실제 UI1898메서드 동일, 생성 경로표80항목은 루트 경로만 다름.
- 빌드 종료 감시의 순간 자식 식별 실패 원본은 보존했다. 실행 파일 빌드는0으로 종료됐으며, 완전 프로세스 스냅샷2회 및 named job 소멸로 별도 종료 확인 후 후보/최종 실행. Camera.Render nographics 충돌 경로는 반복하지 않아 전체 Play suite 통과 주장은 하지 않는다. GPU 픽셀·물리 청감·미감/학습/재미 효과·자연 전투 전체 승패 미검증. 기존 Editor PlayerPrefs의 실행 전 스냅샷도 없어 전체 Editor 설정 불변성 미확인.
- root-closeout-check.json/각 native 기록: D:/CodexBuilds/tasks/presentation-implementation-20261205/15. learning_result=evidence_updated; foundation_result=reused. 기존 Windows job/identity/종료 코어 SHA 고정 재사용, 전역 가드 완화 없음. 합친 문서/정리 명령이 정책 차단되어 파일 삭제는 하지 않고 검증·기록을 분리 진행했다. 현 작업용 build 중복은 유지. 다음16번.


## 2026-12-06 · 결과 자원 원장 재확인 (source-only)

결과 화면의 실제 전투 보상·완료 전후 자원 변동·미기록 손실·다음 레이드 가정을 다시 소스 기준으로 확인했다. `RaidResultResourceLedger`는 전투 진입 시의 지갑/보관함 스냅샷과 결과 시점 스냅샷만 비교하여 `전 + 변화 = 후`로 표시하며, 손실은 데이터가 없으므로 계속 `Battle losses: not recorded`로 남긴다. 다음 레이드 추정치는 별도 `Next raid forecast` 블록이며, 현재 전투 손실이나 실제 정산으로 표시하지 않는다.

- 이번 확인에서 중복 코드 변경은 하지 않았다. 기존 dirty 원장·결과 패널·통합 테스트를 보존했다.
- 새 직접 검증: Unity 2022.3.62f3, `-nographics -noaudio`에서 EditMode 12/12와 `RaidResultUpgradePlayModeTests` 9/9 통과. 후자는 실제 결과 패널의 잔액 표기, 예측과 실제의 분리, live wallet/보관함 불변, 20:9 패널 경계를 확인한다.
- 한계: 결과 원장은 현재 관찰 가능한 잔액 변화만 설명하며 전투별 손실 원장은 여전히 구현하지 않는다. GPU 렌더, 사람 가독성, 자연 전투 전체 승패는 이 확인 범위에 포함하지 않았다. 새 EXE/빌드, Git commit·push, Drive 업로드는 수행하지 않았다.


## 2026-12-06 최신 실제 자원 결과 실행본 0.6.6 검증

이미 승인·커밋된 실제 전투 자원 장부와 결과 패널을 현재 저장된 씬에서 다시 빌드했다. 실제 보유/저장 자원의 전투 전후 값·증감·잔액과 가정된 다음 습격 예측을 분리한다. 고유 GUID 참조가 남고 대체 동일 바이트가 없던 기존 PSD4개와 meta4개는 이전 HEAD의 정확한 바이트로 복원한 상태다. 신규 게임 규칙/유닛/밸런스/아트는 추가 변경하지 않았다. 버전0.6.6과 기존 명시적 결과 QA에만 실제 장부 텍스트·관측 잔액 검증/증거를 보완했다. 정본1906개 입력을 전용 빌드 입력과 대조하고, 설치된 정확한 Unity2022.3.62f3/기존 잠긴4패키지·32기본 모듈을 사용했다. 설치·업데이트·외부 registry 통신은 없다. Edit81개 통과. 첫 Edit 종료에서 일시적인 소유 자식 신원 수렴 실패로 원래 guard는 실패했으며 보존한다. 2회 완전한 새 프로세스 스냅샷·해당 명명 job 부재·리스너0으로 별도 현재 종료를 입증했고 누락된 기존 lock sidecar를 복사해 로컬 패키지 감사도 확인했다. 저장 씬 빌드와 후보/실제 표준 실행본은 원래 엄격 guard 종료를 통과했다. 후보·표준본 각각 기존 출전/실제 이동 뒤 명시적 QA 치명타 승리·패배 fixture로 실제 결과 패널의 Wallet/Stored 전후 행, 기존 실제 획득·다음 습격 분리, 텍스트 컨테이너 적합, 음소거를 확인했다. 통제한 치명타 결과는 자연 승리/패배나 전체 캠페인 인증이 아니다. 숨김/nographics 검증이며 사람의 GPU 화면·청감·재미·학습/장기 플레이는 미검증이다. 전체 최종147개 파일/런타임142개 해시 일치. 실행기 SHA-256 f5f73d8616a2500e0fb0223d83774e2d7f6a74c1bbdad772f4fefc9bf5812036(Unity 공용 실행기), 실제 게임 DLL SHA-256 43a3aed2f75615bf36488e6272ad213ee21e553af5a9f59641641fc98e3b6d73, payload SHA-256 01787140561485e2fedbfad7cf0bc06cd830ec86c996b69c28a444fc49203603. 이전 전체 최종본은 별도 보존했다. 근거: D:/CodexBuilds/tasks/presentation-implementation-20261205/git-drive-20261206/15-new/root-closeout-check.json.
