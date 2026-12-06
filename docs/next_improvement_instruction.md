# MadDragon 다음 개선 지시서

## 현재 상태

- 2026-09-21 소스에서 전투 상단 HUD가 시간·목표 기지 HP·보상 세 영역으로 분리됐다.
- 순수 표시 모델의 독립 스모크는 11/11 통과했지만 Unity EditMode/씬/빌드는 미검증이다.
- 목표 예시 화면은 `docs/design-references/2026-09-21-battle-hud-three-zones.png`에 있다.
- v0.6.2에서 결과 패널이 레이드 손실 요약과 다음 행동 힌트를 표시한다.
- `RaidResultPanelText`, `RaidResultPanelTextTests`가 추가됐다.
- Windows portable 실행파일은 `MadDragon_v0.6.2_portable.exe`로 갱신됐다.

## 검증 근거

- 독립 C# 검증: `_temp/raid_summary_logic_check_20260703` 실행 결과 4개 시나리오 통과.
- Unity batchmode 컴파일: `Logs/EditModeTests_result_panel_final_20260703.log`, `Logs/EditModeTests_result_panel_second_final_20260703.log` 모두 return code 0.
- Unity Windows 빌드: `Logs/BuildWindows_v062_20260703.log` return code 0.

## 남은 개선 후보

1. Unity가 다시 사용 가능할 때 16:9·18:9·20:9에서 세 영역 겹침과 색상 대비를 먼저 확인한다.
2. 이미 존재하는 `BattlePriorityModel.Build`의 위험·자원·즉시 행동 정보를 실제 HUD 또는 지휘 패널에 연결한다.
3. `TestBootstrap.cs`의 오래된 한글 깨짐 문자열은 인코딩을 보존하는 방식으로만 정리한다.

## 주의

- `TestBootstrap.cs`는 혼합 인코딩 흔적이 있어 PowerShell `Set-Content`로 전체 저장하면 파일이 손상될 수 있다.
- 해당 파일 수정은 바이트 기반 치환 또는 Unity/IDE 저장 인코딩 확인 후 진행한다.

## 2026-09-18 프로젝트별 고유 개선 3개
> Unity 제외 조건: 이번 반영은 설계·씬·검증 명세이며 런타임 구현 완료를 뜻하지 않는다.

1. 모바일 HUD를 위험·자원·즉시 행동 세 영역으로 축소
2. 드래곤 성장 선택의 전투 변화량 미리보기
3. 첫 보스까지의 목표와 실패 후 재도전 보너스 명확화


## 2026-12-01 · 로컬 전체 배포 폴더 무결성 재검사
사용자 직접 요청 범위에서 기존 source/dirty를 유지하고 전체 런타임 폴더를 새 D:/CodexBuilds/tasks/drive-release-20261201에 복제·파일별 SHA 대조했다. 표준 D:/CodexOutputs 각게임폴더에 delivery-manifest.json/READ-ME.txt/delivery-qa.json을 추가했다. EXE 단독 배포 금지와 버전/preview/필수 인접 payload를 표시했다. 외부 Drive 쓰기/업로드 없음. 정확한 게임별 실제 동작 통과/미검사 및 기존 빌드 재사용 한계는 C:/Users/bada/Documents/Codex/2026-11-04/new-chat-5/work/drive-improvements-20261201/release-repair-result.md와 각 delivery-qa.json 참조. 현재 소스 재빌드·일반 GPU/사람 입력 검수 완료를 뜻하지 않는다.


## 2026-12-01 · 명시적 QA 이동 검증 보강
기존 NpcAdvisorVerification의 QA-only flow를 보강했다. -npc-verify와 private profile/-batchmode의 기존 opt-in을 유지하며, 실제 생산되어 AwaitingOrders인 플레이어 유닛에 CommandMove(start+forward3u)를 전달하고 실제 Update 이동으로 시작점 대비 >0.5u 이동했을 때만 PASS한다. transform/HP/자원/난수/완료 대입 없음. 일반 플레이 규칙/입력/아트 변경 없음. 기존 attack-command evidence에 이동증거가 없어 acceptance RED, 변경 후 실제 standalone PASS9checks. Unity2022.3.62f3 D warmworkspace 재빌드 성공. 이전 source snapshot 대비 변경은 담당 QA driver1개뿐이다. 최종 D:/CodexOutputs/MadDragon 0.6.3preview revisionqa-movement-20261201,137runtimefiles SHA 대조PASS. 이전전체배포 previous15 보존. D새build와표준final 각각 숨김실행88/49 Win32samples,visible/foregroundfalse,exit0. 최종근거 D:/CodexBuilds/tasks/drive-release-20261201/profiles/15-final-move/native-actions.json. GPU/사람입력 검수·Drive게시 아님.


## 2026-12-02 · 결과 사실/예측 분리와 미구현 강화 구매 방지 (in_progress)
계약: implementation/verification. 담당 improve15, 정본 C:/work/project-resume/games/15_MD, HEAD88874ed031a7549efa65b0cf2c7787391f66c405. 기존 dirty는 other_work로 보존. current_scope: TestBootstrap의 EndGame/GetUpgrades/TryUpgrade/RefreshUpgradeBtns, Economy 결과 표시 모델, 해당 Edit/PlayMode 회귀, QA opt-in, paired 기획/업데이트/버전/inventory. 이외 오디오/NPC/아트/저장 스키마/밸런스는 범위 밖. 목표: 실제 보상과 미래 패배 가정을 구분하고 실효 없는 방어 강화는 무공 차감 없이 차단. RED→GREEN/전체회귀/새 전체 Unity runtime SHA/숨김 무음 final 실행이 완료 근거. 외부 push/commit/Drive/설치 없음.
원인: 실제 획득 카운터는 있으나 EndGame의 ClearFailure forecast는 실제 손실 정산이 아니다. ApplyLoss의 게임 호출 없음. 방어 강화 action은 SetInfo뿐. 기존 HQ 보호율을 강화 효과로 임의 연결하지 않는다. 원본 파일 SHA checkpoint D:/CodexBuilds/tasks/persona-improvements-20261202/15/scope-before.json. 다음: real-function RED.

RED 확인: Unity2022.3.62f3 real NUnit Edit6/6 실패, Play6중4실패/기존정상2통과. 실패는승패모두ClearFailure를실손실표시/미구현강화활성화/음수index예외. 초도실행은테스트float cast누락CS1503로중단(XML없음)되어RED로세지않고수정후재실행했다. 정확한로그는D:/CodexBuilds/tasks/persona-improvements-20261202/15/red-{edit,play}.xml과-fixture-compile-error.log. 현재implemented(미검증):예상가정표시/실제손실미기록/방어강화차단/Stats335px. HQ보호율구매UI없음을추가확인해관련힌트3case RED준비. 전체GREEN/빌드/최종교체는pending.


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

## 2026-12-06 커밋 전 필수 원본 참조 복구

- 현재 정본 1,933파일에서 동일 바이트를 찾지 못한 `Flames_A.psd`, `Smoke_A.psd`, `Smoke_B.psd`, `TT_RTS_Banner_Texture.psd` 4종의 GUID가 기존 재질 4개에 남아 있었다. 중복본을 새로 만들지 않고 해당 HEAD 원본과 `.meta` 8파일만 원래 경로에 복구했다. 모든 복구 바이트의 SHA-256이 HEAD와 일치하고 기존 재질은 바뀌지 않았다.
- 근거: `D:/CodexBuilds/tasks/presentation-implementation-20261205/git-drive-20261206/mad-dragon-referenced-resource-repair.json`. 소스 참조 복구 확인이며 이번 단계에서 Unity 실행·재빌드·새 실행본 검증을 수행하지 않았다. 앞선 0.6.5 최종 실행 검증의 범위를 확대하지 않는다.


## 2026-12-06 최신 실제 자원 결과 실행본 0.6.6 검증

이미 승인·커밋된 실제 전투 자원 장부와 결과 패널을 현재 저장된 씬에서 다시 빌드했다. 실제 보유/저장 자원의 전투 전후 값·증감·잔액과 가정된 다음 습격 예측을 분리한다. 고유 GUID 참조가 남고 대체 동일 바이트가 없던 기존 PSD4개와 meta4개는 이전 HEAD의 정확한 바이트로 복원한 상태다. 신규 게임 규칙/유닛/밸런스/아트는 추가 변경하지 않았다. 버전0.6.6과 기존 명시적 결과 QA에만 실제 장부 텍스트·관측 잔액 검증/증거를 보완했다. 정본1906개 입력을 전용 빌드 입력과 대조하고, 설치된 정확한 Unity2022.3.62f3/기존 잠긴4패키지·32기본 모듈을 사용했다. 설치·업데이트·외부 registry 통신은 없다. Edit81개 통과. 첫 Edit 종료에서 일시적인 소유 자식 신원 수렴 실패로 원래 guard는 실패했으며 보존한다. 2회 완전한 새 프로세스 스냅샷·해당 명명 job 부재·리스너0으로 별도 현재 종료를 입증했고 누락된 기존 lock sidecar를 복사해 로컬 패키지 감사도 확인했다. 저장 씬 빌드와 후보/실제 표준 실행본은 원래 엄격 guard 종료를 통과했다. 후보·표준본 각각 기존 출전/실제 이동 뒤 명시적 QA 치명타 승리·패배 fixture로 실제 결과 패널의 Wallet/Stored 전후 행, 기존 실제 획득·다음 습격 분리, 텍스트 컨테이너 적합, 음소거를 확인했다. 통제한 치명타 결과는 자연 승리/패배나 전체 캠페인 인증이 아니다. 숨김/nographics 검증이며 사람의 GPU 화면·청감·재미·학습/장기 플레이는 미검증이다. 전체 최종147개 파일/런타임142개 해시 일치. 실행기 SHA-256 f5f73d8616a2500e0fb0223d83774e2d7f6a74c1bbdad772f4fefc9bf5812036(Unity 공용 실행기), 실제 게임 DLL SHA-256 43a3aed2f75615bf36488e6272ad213ee21e553af5a9f59641641fc98e3b6d73, payload SHA-256 01787140561485e2fedbfad7cf0bc06cd830ec86c996b69c28a444fc49203603. 이전 전체 최종본은 별도 보존했다. 근거: D:/CodexBuilds/tasks/presentation-implementation-20261205/git-drive-20261206/15-new/root-closeout-check.json.
