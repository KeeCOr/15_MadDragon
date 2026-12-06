# MadDragon

<!-- PORTFOLIO-GDD-20261104:START -->
## 2026-11-04 구현 대조 및 GDD 현행화

- **현재 제품 정의**: 배치·타워·버프와 짧은 레이드 결과 판단을 연결하는 Unity전략/디펜스프로토타입.
- **핵심 경험 / 흐름**: 유닛/건물배치 → 제한시간내기지/웨이브전투 → 손실·보상회고 → 성장/재배치.
- **이번 확인 소스**: C:\work\project-resume\games\15_MD
- **소스 버전**: 0.6.2
- **확인 시 Git 기준**: backup/2026-10-02-local / 88874ed031a7549efa65b0cf2c7787391f66c405
- **현재 작업 상태**: 커밋되지 않은 변경 있음. 완료·원격 반영과 구분한다.
- **이번 검증 범위**: 2026-11-04 문서·선택 소스·Git 메타데이터 읽기 확인. 제품 테스트·빌드 재실행 없음. 과거 PASS 날짜를 오늘로 갱신하지 않음.
- **구현 / 문서 근거 [existing_document_report]**: MobileBattleHud상단을TIME25%/OBJECTIVE42%/REWARD33% 세영역으로분리하고BattlePriorityModel이음수보정·시간위험단계를결정한다는2026-09-21기록.
- **근거 파일**: C:/work/project-resume/games/15_MD/docs/MadDragon_GDD.md
- **구현 / 문서 근거 [existing_document_report]**: RaidResultPanelText가레이드손실요약과다음행동힌트를제공한다는기존next instruction기록.
- **근거 파일**: C:/work/project-resume/games/15_MD/docs/next_improvement_instruction.md
- **구현 / 문서 근거 [existing_document_report]**: 위험·자원·즉시행동3영역명세중BattlePriorityModel.Build의추가정보실제연결은후속후보로남아있다.
- **근거 파일**: C:/work/project-resume/games/15_MD/docs/next_improvement_instruction.md
- **이전 검증 기록 (이번 재실행 아님)**: 2026-09-21 순수C#HUD스모크11/11기록; Unity검증아님.
- **이전 검증 기록 (이번 재실행 아님)**: 2026-07-03 기존next instruction은Raid결과4시나리오독립검사, Unitycompile/build return0로그를인용함; 이번감사재실행없음.
- **미완료 / 제한**: TestBootstrap혼합인코딩주의. 기존HOLD문구는2026-11-03Unity재개승인과구분하되실행통과로대체하지않는다.
- **미완료 / 제한**: 16:9/18:9/20:9 실제HUD및현재소스와기존0.6.2EXE대응미검증.
- **다음 행동**: 현재Unity환경에서세영역HUD와결과패널실제씬을먼저확인하고혼합인코딩파일은통째재저장하지않는다.

<!-- PORTFOLIO-GDD-20261104:END -->



- 문서 유형: 게임
- 문서 버전: 1.0
- 프로젝트 버전: v0.6.2 (portable exe 파일명 기준)
- 근거 신뢰도: low-medium: 파일 존재/경로는 확인됨(high), 문서 본문 내용은 이번 세션에서 열람 불가(low) — 하기 섹션 중 사실 확인 불가 항목은 [제안]으로 표기

## 1. 문서 메타데이터와 근거 범례

- [사실] 근거는 파일 경로/파일명 존재 여부로 한정되며, 문서 본문(`MadDragon_기획서.md` 등)은 이번 세션에서 열람 권한이 차단되어 내용 확인 불가.
- [사실] 범례: [사실]=경로/파일 존재로 확인, [제안]=파일명·구조로부터의 추정 또는 향후 검증 필요 가설.
- 본 문서의 수치, 페르소나, KPI, UI 상태 등 세부 항목은 별도 표기가 없는 한 모두 [제안]이며, 향후 `기획서.md` 본문 열람 후 갱신 필요.

## 2. 문제 정의

- [제안] 타워/유닛 방어 전략 장르에서, 짧은 세션(모바일 이동 중) 동안 전략적 의사결정(스킬/버프 배치)을 내리기 어려운 UX 문제를 다룰 가능성이 있음(`maddragon-mobile-loop` 워크트리명 근거).
- [제안] `TestBuffBuildingAI`, `TestMageTowerAI` 존재는 타워/건물 AI의 버프·마법 상호작용이 핵심 검증 대상임을 시사.
- 실제 문제 정의 문장은 `기획서.md` 본문 확인 후 구체화 필요.

## 3. 한 줄 피치와 제품 포지셔닝

[제안] "플레이어는 유닛과 타워를 배치해 마법사 타워의 버프를 활용, 짧은 전투를 반복 승리로 이끄는 모바일 전략 디펜스 게임." (파일명 `TestMageTowerAI`, `TestBuffBuildingAI`, `TestSimpleUnitAI` 조합에 근거한 추정 피치이며 원문 확인 필요).

## 4. 주 페르소나

[제안] 이수민, 29세, 사무직 회사원, 출퇴근 지하철에서 5~10분 단위로 모바일 전략 게임을 플레이하며 복잡한 조작보다 빠른 의사결정과 즉각적 피드백을 선호. `maddragon-mobile-loop` 워크트리명에서 모바일 세션 최적화가 진행 중임을 근거로 설정한 가상 페르소나이며, 실제 페르소나 정의는 `persona_playtest_feedback.md` 원문 확인 후 교체 필요.

## 5. 디자인 기둥과 핵심 재미

- [제안] 유닛 배치(SimpleUnitAI) + 타워 방어(MageTowerAI) + 버프 건물(BuffBuildingAI) 조합에서 나오는 시너지 설계.
- [제안] 짧은 전투(TestBattle 씬 1개 확인)를 중심으로 한 반복 가능한 소규모 전투 루프.
- 핵심 재미 요소의 구체 서술은 원문 미확인으로 추가 검증 필요.

## 6. 핵심 루프

유저가 선택을 하면 결과가 되고, 그 결과 때문에 다시 선택을 한다.

플레이어는 유닛과 타워를 배치한다 → 버프 건물이 인접 유닛/타워를 강화한다 → 적이 접근해 전투가 발생한다 → 전투 결과에 따라 자원/보상을 획득한다 → 획득한 자원으로 다시 배치를 강화한다. (씬/스크립트 파일명 조합에 근거한 [제안] 순환 문장이며 원문 대조 필요)

## 7. 최초 30초 플레이 흐름

- [제안] 0~5초: 05_TestBattle 유사 전투 씬 로드, 초기 유닛 배치 UI 노출.
- [제안] 5~15초: 플레이어가 첫 유닛/타워 1~2개 배치.
- [제안] 15~30초: 첫 적 웨이브 접근, 버프 건물 효과 첫 발동.
- 실제 튜토리얼 흐름은 원문 미확인.

## 8. 게임 규칙과 승패 조건

[제안] 방어 대상(기지/타워)이 파괴되면 패배, 웨이브(들)를 방어하면 승리하는 전형적 타워 디펜스형 규칙으로 추정. `TestMageTowerAI`, `TestBuffBuildingAI`, `TestSimpleUnitAI` 세 종류 AI 스크립트가 각각 방어 유닛, 마법 타워, 버프 건물의 개별 행동 규칙을 담당함을 시사하나, 정확한 승패 조건 수치는 원문 확인 필요.

## 9. 콘텐츠, 진행, 성장, 경제 구조

[제안] SimpleNaturePack(자연 배경 에셋)과 ToonyTinyPeople(캐릭터 에셋)을 활용한 스테이지형 콘텐츠 구조 추정. 성장/경제 시스템(재화, 강화 등)의 구체 내용은 원문 미확인.

## 10. MVP 가설과 검증 방법

- 가설 1: 버프 건물(BuffBuildingAI)의 존재가 유닛 단독 배치 대비 전투 승률을 유의미하게 높인다 — 05_TestBattle 씬에서 버프 유무 A/B 대조로 검증.
- 가설 2: 모바일 세션(1회 5분 이하)에서도 핵심 루프(배치→전투→보상)를 완결할 수 있다 — `maddragon-mobile-loop` 워크트리 결과물로 세션 길이 측정 필요.
- 두 가설 모두 [제안]이며 현재 관측된 테스트 실행 결과(pass/fail)는 확인되지 않음.

## 11. 레퍼런스별 핵심 행동 단계 수와 적용 교훈

[제안] `MadDragon_레퍼런스_플레이예시_구버전.png` 파일 존재로 미루어 과거 레퍼런스 플레이 예시가 문서화된 적 있음이 확인되나, 내부 단계 수·구체 교훈은 이미지 파일 자체를 열람하지 못해 서술 불가. 향후 이미지 열람 후 단계별 행동 수(예: 배치→확인→전투 개시 등)를 구체화 필요.

[제안] 캐주얼 타워 디펜스 벤치마크의 핵심 행동은 유닛·타워 배치 → 전투 결과 확인 → 보상으로 강화의 3단계다. 적용 교훈은 버프 적용 범위와 강화 전후 효과를 배치 화면에서 비교 가능하게 만드는 것이다.

## 12. 수치 KPI와 측정 방법

- [제안 검증 목표] 첫 전투 완료까지 소요 시간 30초 이내 달성률 70% 이상 — 측정: 05_TestBattle 씬 진입~전투 종료 타임스탬프 로깅.
- [제안 검증 목표] 버프 건물 사용률(전체 배치 중 버프 건물 비중) 20% 이상 — 측정: 배치 이벤트 카운트 로그 집계.
- 실측 데이터는 현재 근거에 없으며 목표치는 모두 제안.

## 13. UI, HUD, 컨트롤

- [제안] 상태1 유닛 배치 선택 화면(팔레트 UI).
- [제안] 상태2 배치 확정 후 HUD(자원/타이머 표시).
- [제안] 상태3 전투 진행 중 HUD(체력바, 스킬 쿨다운).
- [제안] 상태4 승리 결과 화면(보상 목록).
- [제안] 상태5 패배/재시도 화면.
- `UI Toolkit` 폴더 존재만 [사실] 확인, 실제 화면 구성은 원문 미확인.

## 14. 로딩·빈 상태·에러·100개 이상 데이터·3배 긴 텍스트 대응

[제안] 현재 근거 자료에서 로딩 화면, 빈 상태(유닛 미배치), 에러 처리, 대량 데이터(적 웨이브 100개 이상), 긴 텍스트(다국어 스킬 설명) 대응에 대한 구체 구현 근거는 확인되지 않음. 향후 원문 및 UI 씬 확인 후 갱신 필요.

## 15. 접근성

[제안] 현재 접근성(색맹 대응, 텍스트 크기 조절, 터치 타깃 크기 등) 관련 구현 근거는 파일 목록에서 확인되지 않음. 모바일 루프 작업(`maddragon-mobile-loop`) 특성상 터치 타깃 크기 검토가 향후 필요.

## 16. 시각·청각·햅틱 피드백

- [사실] `sfx-vfx-candidates-20260808.md` 파일 존재 → SFX/VFX 후보 검토가 진행 중이거나 계획됨을 시사(파일 본문은 미확인).
- [제안] 버프 발동, 전투 승리/패배 시 시각·청각 피드백이 설계 대상일 가능성이 높으나 구체 내용은 원문 확인 필요.

## 17. 구현 상태 매트릭스

| 항목 | 상태(근거) |
|---|---|
| 유닛 AI(TestSimpleUnitAI.cs) | 스크립트 파일 존재(사실), 동작 검증 여부 미확인 |
| 마법 타워 AI(TestMageTowerAI.cs) | 스크립트 파일 존재(사실), 동작 검증 여부 미확인 |
| 버프 건물 AI(TestBuffBuildingAI.cs) | 스크립트 파일 존재(사실), 동작 검증 여부 미확인 |
| 테스트 전투 씬(05_TestBattle.unity) | 씬 파일 존재(사실) |
| 모바일 루프(worktree) | 별도 워크트리 및 v0.5 exe 존재(사실), 병합 여부 미확인 |
| 자연/캐릭터 에셋 | SimpleNaturePack, ToonyTinyPeople 폴더 존재(사실) |

## 18. 빌드·테스트 근거

- [사실] 루트에 `MadDragon_v0.6.2_portable.exe` 빌드 산출물 존재.
- [사실] `unity-build-windows-retry-escalated.log`, `unity-build-windows-retry2-escalated.log` 두 개의 재시도/에스컬레이션 빌드 로그 존재 → 최소 1회 이상 빌드 실패 또는 재시도가 있었음을 시사(로그 상세 원인은 미확인).
- [사실] `.worktrees\maddragon-mobile-loop`에 별도 `MadDragon_v0.5_portable.exe` 존재.
- [사실] `Assets\_Game\Tests` 폴더 및 `TestBootstrap.cs`, `TestBuffBuildingAI.cs`, `TestMageTowerAI.cs`, `TestSimpleUnitAI.cs` 존재 → 테스트 스캐폴딩은 마련되어 있으나, 이번 근거 자료에는 테스트 실행 결과(통과/실패, 커버리지)가 포함되어 있지 않아 확인 불가.

## 19. 알려진 리스크와 실패 시나리오

- [제안] 빌드 재시도 로그가 2개 존재하는 것으로 미루어, Windows 빌드 파이프라인의 불안정성이 반복 리스크일 가능성.
- [제안] 모바일 루프가 별도 워크트리로 분리되어 있어 메인 라인과의 병합 충돌 또는 동기화 지연 리스크.
- [제안] 테스트 스크립트는 존재하나 실행 결과 근거가 없어, 회귀 검증 공백 리스크가 존재.

## 20. 다음 우선순위

1. `MadDragon_기획서.md`, `persona_playtest_feedback.md`, `next_improvement_instruction.md` 원문 열람 권한 확보 후 본 문서 전 섹션 갱신.
2. `unity-build-windows-retry-escalated.log` 원인 분석 및 빌드 안정화.
3. `maddragon-mobile-loop` 워크트리 병합 여부 결정 및 메인 라인 동기화.
4. 테스트(`Tests` 폴더) 실행 결과를 확보해 구현 상태 매트릭스 갱신.


## 2026-09-18 고유 개선 구현 명세

- 3영역 모바일 HUD: 위험·자원·즉시 행동만 상시 노출하고 보조 통계는 펼침 패널로 이동한다.
- 성장 변화량: 피해·생존·공격 주기의 현재값→변경값과 다음 보스 연관성을 선택 전에 표시한다.
- 첫 보스·재도전: 남은 웨이브와 중간 목표를 표시하고 실패 기록 기반 재도전 보너스를 하나 선택한다.

Unity 미실행 원칙에 따라 설계·검증 기준으로 반영했으며 런타임 완료로 표기하지 않는다.

## 2026-09-21 전투 HUD 정보 우선순위 개선

- **목표 상태 예시**: `docs/design-references/2026-09-21-battle-hud-three-zones.png`
- **실제 적용**: 기존 `MobileBattleHud` 상단 표시를 한 문장형 상태값에서 `TIME`(25%) · `OBJECTIVE / BASE HP`(42%) · `REWARD`(33%)의 세 고정 영역으로 분리했다. 기존 `TestBootstrap`의 `Refresh` 호출과 입력값은 변경하지 않았다.
- **재사용 컴포넌트**: `BattlePriorityModel.BuildHudStatus`가 표시 문자열, 음수 보정, 시간 위험 단계를 결정하고 `MobileBattleHud`는 배치와 색상만 담당한다.
- **데이터**: 남은 시간, 목표 기지 HP, 획득 골드, 획득 명예. 남은 시간 31초 이상은 안정, 11~30초는 경고, 0~10초는 위험으로 표시한다.
- **상태 대응**: 입력이 음수이면 0으로 보정한다. 로딩·통신 오류는 로컬 동기 HUD에 해당하지 않는다. 초기값은 `--`/0으로 표시하며, 긴 텍스트는 기존 `resizeTextForBestFit` 규칙을 유지한다. 좁은 화면과 실제 가독성은 Unity 실행 확인이 필요하다.
- **접근성**: 색상만으로 의미를 전달하지 않고 `TIME`, `OBJECTIVE`, `REWARD` 레이블과 숫자를 함께 유지한다.
- **검증**: 순수 C# 독립 스모크에서 표시 문자열·경고 단계·음수 보정 11/11 통과. Unity EditMode 테스트, 씬 실행, Windows 빌드는 이번 실행에서 수행하지 않아 미검증이다.
- **배포 상태**: 기존 `MadDragon_v0.6.2_portable.exe`는 갱신하지 않았다. 이번 소스 변경이 포함된 배포본으로 간주하면 안 된다.


## 2026-11-07 추가 생명주기 검토·최종 전달

기존 BattleFeedback는 OnEnable 이벤트 구독 자체가 없어 중복 구독 문제는 없었다. 초기화 완료/현재 소유자/활성 상태 방어만 추가했다. 볼륨0은 기존 음성을 즉시 Stop하고 이후 무음 cue도 재생하지 않으며, 볼륨 복원은 오래된 음성을 다시 시작하지 않는다. focus와 applicationPaused를 별도로 검사하여 포커스 복귀가 앱 일시정지를 해제하지 않는다. 게임 수치·주문5종·RNG·씬·원본 아트는 변경하지 않았다.

새 PlayMode3개 포함 RED5개 중2실패(volume0와 pause), 수정 후5/5 통과(review-red.xml/review-green.xml). 기존 Edit60/60 기록은 이전 검증이며 이번에 반복하지 않았다. TestBattle 씬에는 카메라가 없고 기존 SetupCamera가 카메라와 AudioListener를 함께 생성한다. 나머지4 활성 씬에도 AudioListener가 존재한다. 리스너 생성 코드는 수정하지 않았으며 실제 실행 로그에 no-listener 경고는 없었다. 실행 중 정확한 리스너 개수 계측은 하지 않았다.

정확한 Unity2022.3.62f3의 기존 MedievalRTS.Editor.MadDragonCliBuild.BuildWindows64 -outputPath를 사용했다. 이 메서드는 기존 enabled scene5개를 읽을 뿐 씬 생성/재작성 없이 빌드한다. 첫 씬 Assets/_Game/Scenes/05_TestBattle.unity 보존. 소스·리소스·씬·Packages·ProjectSettings278개 SHA가 빌드 전후 모두 일치했다. 기존 미커밋 아트/UI 삭제·변경은 보존했다.

최종 경로 D:/CodexOutputs/MadDragon/MadDragon.exe 및 필수 MadDragon_Data/MonoBleedingEdge/UnityPlayer.dll. stage142개 파일 91,642,431bytes를 final에 복사하여142/142 SHA 일치. 트리 SHA256 1548dddf0d8c1b78906beede6ede885e0c0eda71c172173b32c7847795f31233. 이전의 package pending 기록은 이 항목으로 갱신된다. Unity 버전 변경은 없다.

일반 stage EXE PID34424와 final EXE PID85412의 D3D11 메뉴(Play/Prep/Base)를 화면 저장 없이 직접 관찰했다. stage 후속 입력 중 다른 창 화면 전환이 발생하여 즉시 클릭을 중단했다. final은 클릭 없이 메뉴만 확인하고 종료했다. 실제 EXE 전투/주문별 외관과 청음은 미검증이다. 소스 실제 CastSpell/피해/정리 검증5/5와 혼동하지 않는다. final-runtime.log에 exception/error/shader/no-listener 오류는 없었다. QA는 D:/CodexWork/20261107-audio-vfx/15/. 새 wrapper/설치/상업 자산/유료작업/스크린샷 저장/commit/push/publish는 없다. 소유 Unity84032/69108/71712와 stage/final 프로세스만 종료했으며 타 Unity는 건드리지 않았다.


## 2026-11-07 · 전체 게임 실제 화면 UI 재점검

MobileUiFactory의 기존 평면색 버튼을 프로젝트가 보유한 MadDragonArt/Ui 원화로 연결했다. Play/기본 진행은 파랑, Collect 등 보상은 금색, Danger는 빨강, Prep/Base/뒤로 등 보조 탐색은 어두운 패널이다. 9-slice와 텍스트 내부 여백을 적용하고 disabled/hover/pressed 상태를 유지한다. 패널 전체를 같은 장식으로 감싸지 않으며 게임플레이·값·세이브·3D 모델/애니메이션은 변경하지 않았다.

Clash of Clans 공식 App Store 실제 전투 화면: https://apps.apple.com/us/app/clash-of-clans/id529479190 . 채택: 행동/자원/전장 간 위계와 읽기 쉬운 버튼. 회피: 건물·캐릭터·로고 복제. 차별: MadDragon 기존 중세 금속/석재 원화와 RTS 화면 구성 유지.

Unity2022.3.62f3 기존 CLI 빌드 성공. 검증 전용 복사본에서 실제 Hub→Prep→Hub→Base→Back 콜백을 실행하고 960×540,1280×720,1600×900 9장 렌더 및 텍스트 preferred size를 확인했다. Collect/Play로 자원·진행을 변경하지 않았다. 증거: work/ui-svg-recheck/root/15-rendered/ 및 15-rendered-reviewed.log. 원본 UI 파일과 검증 복사본 SHA256 일치. 최종 배포 EXE 교체 없음. 별도 모델/애니메이션 작업 결과와 혼합하지 않는다.

## 2026-11-18 공격 전 정찰

공격 준비에서 병력이 둘 이상이고 정찰병이 편성돼 있으면 한 명을 정찰에 배정할 수 있다. 출정 전 취소할 수 있다. 출정 시 해당 정찰병은 부대에서 빠지고, 공격 전장의 적 접근로 시야를 처음 12초간 추가로 확보한다. 수비 출정에는 비용을 차감하지 않는다. Unity EditMode 61개 통과.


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


## 2026-11-29 NPC 보좌관 행동 안내 — 0.6.3 preview 전달 검증

작업 계약: implementation / 정본 C:/work/project-resume/games/15_MD / 승인된 NPC 추가 기준에 따라 기존 원정 지휘소·명령 HUD에 보좌관 짧은 대사를 제공하고 Windows 최종 EXE까지 검증한다. 기존 아트·병력·명령 잠금·보상·진행·동시 수정은 보존한다. 외부 게시/설치/엔진 업그레이드와 사용자 PC 전면 입력은 범위 밖이다.

원정 지휘소에서는 ‘전투 시작’, 전투에서는 실제 대기 아군의 명령 수락을 기다린다. 적/잠긴 명령·실패·다음 버튼으로는 진행하지 않는다. F2 접기, F3 안내 건너뛰기, F4 다시 보기는 독립 npc-advisor-v1.json만 변경한다. 기존 navy/gold 색과 보좌관 역할을 재사용하며 신규 외부 초상/자산은 없다. 안내 클릭은 전장 명령으로 통과하지 않도록 기존 overUI 판정에 포함한다. 준비/기지 모달을 덮지 않으며 일시정지 소유권은 바꾸지 않는다.

소스 검증: 실제 NUnit RED 1건을 확인한 후 전체 EditMode 68/68 통과(주요 순서·실패·복원·1280×720/1920×1080/960×540 경계). 정확한 Editor 2022.3.62f3 (96770f904ca7), 표준 -buildWindows64Player 성공. C 캐시를 바꾸지 않고 D 전용 mirror에서 Assets/Packages/ProjectSettings 전 파일 SHA-256을 정본과 대조했다. EXE와 Data/DLL을 포함한 137개 런타임 manifest를 검증하고 기존 배포를 보관 후 폴더 교체했다. launcher 해시만으로 변경을 식별하지 않는다.

최종: D:/CodexOutputs/MadDragon/MadDragon.exe, version 0.6.3, preview=true. EXE SHA256 f5f73d8616a2500e0fb0223d83774e2d7f6a74c1bbdad772f4fefc9bf5812036. MedievalRTS.Runtime.dll SHA256 97c6b745ba85a6ff6c3e5b9a9261979a3eee6f543fe7ad9213dc2df2201265d6. build-manifest.json SHA256 b6a04d30a356a25822ad4ed2aaee8783c17104279f39626260e6fcb70267e96d.

실제 최종 EXE headless 실행: 전용 D native-profile에서 실제 Play 버튼 UnityEvent → 실제 EnterBattle → Attack 버튼 UnityEvent → 실제 TestSimpleUnitAI.CommandAttack 수락/잠금 → 안내 완료 7검사 통과. 별도 프로세스 재시작 3검사로 완료 저장 복원을 확인했다. HP/자원/RNG/보상/완료 상태를 대입하지 않았다. 기본 SaveSystem 경로만 전용 profile로 보내고 명시적 사용자 경로는 보존한다. 음량 0 및 -noaudio, qa/automation metrics-root D 경로 사용. Win32 EnumWindows/IsWindowVisible/GetForegroundWindow로 실제 PID 31464(23회),29224(16회) 관측: 모든 소유 창 invisible, foreground=false. 두 실행 exit0, 프로세스 정리 완료.

근거: D:/CodexBuilds/tasks/npc-expansion-20261129/MadDragon/edit-tests.xml, build.log, source-snapshot.json, final-runtime-qa.json, native-profile/native-actions.json 및 native-restart.json. 최종 배포의 build-manifest.json/current-release.json. 예전 배포는 D 작업 폴더 previous-final에 보존했다.

한계: NullGfxDevice headless이므로 shader unsupported 경고가 있으며 GPU 렌더/사람 마우스 드래그/OS 전면 입력/시각 완성도/실제 전투 승리는 검수하지 않았다. 실제 UI callback과 게임 operation 실행을 증명하며 운영체제 입력 자동화와 구분한다. 사람 학습 효과 기준선·관찰 표본은 unknown, 기능 검증을 효과 입증으로 표시하지 않는다. 다음 확인은 사용 가능한 때 일반 실행에서 지휘소/전투 안내의 가독성을 보는 것이다.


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


## 2026-12-06 최신 실제 자원 결과 실행본 0.6.6 검증

이미 승인·커밋된 실제 전투 자원 장부와 결과 패널을 현재 저장된 씬에서 다시 빌드했다. 실제 보유/저장 자원의 전투 전후 값·증감·잔액과 가정된 다음 습격 예측을 분리한다. 고유 GUID 참조가 남고 대체 동일 바이트가 없던 기존 PSD4개와 meta4개는 이전 HEAD의 정확한 바이트로 복원한 상태다. 신규 게임 규칙/유닛/밸런스/아트는 추가 변경하지 않았다. 버전0.6.6과 기존 명시적 결과 QA에만 실제 장부 텍스트·관측 잔액 검증/증거를 보완했다. 정본1906개 입력을 전용 빌드 입력과 대조하고, 설치된 정확한 Unity2022.3.62f3/기존 잠긴4패키지·32기본 모듈을 사용했다. 설치·업데이트·외부 registry 통신은 없다. Edit81개 통과. 첫 Edit 종료에서 일시적인 소유 자식 신원 수렴 실패로 원래 guard는 실패했으며 보존한다. 2회 완전한 새 프로세스 스냅샷·해당 명명 job 부재·리스너0으로 별도 현재 종료를 입증했고 누락된 기존 lock sidecar를 복사해 로컬 패키지 감사도 확인했다. 저장 씬 빌드와 후보/실제 표준 실행본은 원래 엄격 guard 종료를 통과했다. 후보·표준본 각각 기존 출전/실제 이동 뒤 명시적 QA 치명타 승리·패배 fixture로 실제 결과 패널의 Wallet/Stored 전후 행, 기존 실제 획득·다음 습격 분리, 텍스트 컨테이너 적합, 음소거를 확인했다. 통제한 치명타 결과는 자연 승리/패배나 전체 캠페인 인증이 아니다. 숨김/nographics 검증이며 사람의 GPU 화면·청감·재미·학습/장기 플레이는 미검증이다. 전체 최종147개 파일/런타임142개 해시 일치. 실행기 SHA-256 f5f73d8616a2500e0fb0223d83774e2d7f6a74c1bbdad772f4fefc9bf5812036(Unity 공용 실행기), 실제 게임 DLL SHA-256 43a3aed2f75615bf36488e6272ad213ee21e553af5a9f59641641fc98e3b6d73, payload SHA-256 01787140561485e2fedbfad7cf0bc06cd830ec86c996b69c28a444fc49203603. 이전 전체 최종본은 별도 보존했다. 근거: D:/CodexBuilds/tasks/presentation-implementation-20261205/git-drive-20261206/15-new/root-closeout-check.json.
