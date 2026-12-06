# MadDragon local combat feedback — 2026-11-07

Codex implementation explicitly authorized by the user in the root game-art/music chat. Source: C:/work/project-resume/games/15_MD, origin https://github.com/KeeCOr/15_MadDragon.git, branch backup/2026-10-02-local; not found in the source registry. Existing project instructions and shared rules read. Existing concurrent UI/art/docs edits preserved.

## Original audio and visual implementation

Assets/_Game/Scripts/Feedback/BattleFeedback.cs generates eight deterministic original sound waveforms using oscillators, seeded noise and envelopes. No commercial sound sample, paid service, install or copied reference asset is used. Eight cached AudioClip objects and eight AudioSource voices are scene-owned; per-cue60ms rate limit and voice replacement prevent audio backlog. Clips are destroyed with the owner. SFX volume/mute keys15_MD.sfx.volume and15_MD.sfx.muted are independent of existing BGM keys.

Attack uses a short directional trail, hit uses a small light burst, death uses rising/falling debris, fireball has a wider orange radial explosion, lightning a vertical zigzag, healing rising green crosses, freeze cyan spikes and rage rising red streaks. The existing character art, camera, HUD and target/range indicator retain their roles. At most24 effects; lifetimes0.22/0.32/0.65seconds; cached shared material, bounded transient meshes, no colliders or gameplay transforms. Pause, focus loss, disable and scene destruction clear pending visuals/voices; restored focus never replays them.

Confirmed event wiring: TestSimpleUnitAI, TestTowerAI and TestMageTowerAI actual attacks; Unit/Building actual HP decrease and first death; Unit positive HP restoration; TestBootstrap charge-confirmed fireball, actual lightning target, affected freeze/rage units. Spell values, charges, range, target selection and wait durations are unchanged.

## Actual reference screens inspected before implementation

- Clash of Clans: official Supercell-published App Store screenshot1, https://apps.apple.com/us/app/clash-of-clans/id529479190 (image retrieved via official iTunes metadata). Adopt readable local attack direction/impact, avoid broad screen flash and cloning visual assets. Gameplay remains MadDragon's existing rules; UI arrangement is preserved.
- Kingdom Rush: official Ironhide snow battle screenshot, https://files.ironhidegames.com/ironhidegames-www-upfiles/original/Games/78a19c0b-b011-4401-a0ad-fd872181a5fb.jpg . Adopt thin local tower bolts and keeping target silhouettes/HUD visible; avoid transferring tower-defense paths/rules or comic text. MadDragon keeps its Toony RTS3D identity and original effects/sound.

Only sampled still screens were reviewed, not full reference gameplay or reference audio.

## Native test evidence

Unity installed2022.3.62f3 matches ProjectVersion. Native runs serialized with game14/52; own Unity PIDs64040/22316(RED),41596/56380/28128(Edit),76728/39744/70864(Play) exited. No uncertain editor or user window was terminated.

- RED:4/4 expected failures for missing actual cue events and empty synthesis samples. Test fixture initialization issues were corrected separately.
- Final EditMode60/60 pass, using -batchmode -nographics -projectPath C:/work/project-resume/games/15_MD -executeMethod MadDragonEditModeTestRunner.Run -mdTestResults <chat-work>/md-feedback/green.xml.
- Final PlayMode2/2 pass, using -batchmode -nographics -projectPath C:/work/project-resume/games/15_MD -runTests -testPlatform PlayMode -testFilter BattleFeedbackPlayModeTests -testResults <chat-work>/md-feedback/play.xml (no -quit; natural exit).
- Edit integration checks real unit attack/HP/death/heal, zero/dead replay suppression; all eight short waveform hashes and local geometric shapes differ and are bounded.
- Play checks actual TestBootstrap.CastSpell fireball/lightning/heal/freeze/rage and invalid duplicate charge attempts, HP1000→680 enemy/1000→600→900 ally, cached8clips/8voices, max24effects, expiry, pause/focus suppression and cleanup. Existing identity BGM owner loaded a looping AudioClip longer than30seconds.

## Delivery limitations

Native tests are headless. GPU final composition and listening through the actual audio output are unverified. All large-battle hardware/skill combinations are unverified. Post-test RAM3781MiB, C24.88GiB and D240.95GiB; build/GPU peak headroom was not safely established, so those jobs were not launched. The established final destination is D:/CodexOutputs/MadDragon/MadDragon.exe plus required Unity Data/DLL helpers, via existing MadDragonCliBuild.BuildWindows64 -outputPath override. No alternate legacy C:/Development output or duplicated EXE was created. Package remains pending; source tests do not certify old executables.

No commit, push, publish, dependency install, security/configuration change or paid generation. No verification screenshot deliverable was made.


## Superseding delivery evidence

2026-11-07 추가 생명주기 검토·최종 전달

기존 BattleFeedback는 OnEnable 이벤트 구독 자체가 없어 중복 구독 문제는 없었다. 초기화 완료/현재 소유자/활성 상태 방어만 추가했다. 볼륨0은 기존 음성을 즉시 Stop하고 이후 무음 cue도 재생하지 않으며, 볼륨 복원은 오래된 음성을 다시 시작하지 않는다. focus와 applicationPaused를 별도로 검사하여 포커스 복귀가 앱 일시정지를 해제하지 않는다. 게임 수치·주문5종·RNG·씬·원본 아트는 변경하지 않았다.

새 PlayMode3개 포함 RED5개 중2실패(volume0와 pause), 수정 후5/5 통과(review-red.xml/review-green.xml). 기존 Edit60/60 기록은 이전 검증이며 이번에 반복하지 않았다. TestBattle 씬에는 카메라가 없고 기존 SetupCamera가 카메라와 AudioListener를 함께 생성한다. 나머지4 활성 씬에도 AudioListener가 존재한다. 리스너 생성 코드는 수정하지 않았으며 실제 실행 로그에 no-listener 경고는 없었다. 실행 중 정확한 리스너 개수 계측은 하지 않았다.

정확한 Unity2022.3.62f3의 기존 MedievalRTS.Editor.MadDragonCliBuild.BuildWindows64 -outputPath를 사용했다. 이 메서드는 기존 enabled scene5개를 읽을 뿐 씬 생성/재작성 없이 빌드한다. 첫 씬 Assets/_Game/Scenes/05_TestBattle.unity 보존. 소스·리소스·씬·Packages·ProjectSettings278개 SHA가 빌드 전후 모두 일치했다. 기존 미커밋 아트/UI 삭제·변경은 보존했다.

최종 경로 D:/CodexOutputs/MadDragon/MadDragon.exe 및 필수 MadDragon_Data/MonoBleedingEdge/UnityPlayer.dll. stage142개 파일 91,642,431bytes를 final에 복사하여142/142 SHA 일치. 트리 SHA256 1548dddf0d8c1b78906beede6ede885e0c0eda71c172173b32c7847795f31233. 이전의 package pending 기록은 이 항목으로 갱신된다. Unity 버전 변경은 없다.

일반 stage EXE PID34424와 final EXE PID85412의 D3D11 메뉴(Play/Prep/Base)를 화면 저장 없이 직접 관찰했다. stage 후속 입력 중 다른 창 화면 전환이 발생하여 즉시 클릭을 중단했다. final은 클릭 없이 메뉴만 확인하고 종료했다. 실제 EXE 전투/주문별 외관과 청음은 미검증이다. 소스 실제 CastSpell/피해/정리 검증5/5와 혼동하지 않는다. final-runtime.log에 exception/error/shader/no-listener 오류는 없었다. QA는 D:/CodexWork/20261107-audio-vfx/15/. 새 wrapper/설치/상업 자산/유료작업/스크린샷 저장/commit/push/publish는 없다. 소유 Unity84032/69108/71712와 stage/final 프로세스만 종료했으며 타 Unity는 건드리지 않았다.
