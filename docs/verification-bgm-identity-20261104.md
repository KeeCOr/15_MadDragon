# 15_MD BGM identity — 2026-11-04

붉은 날개 — 기지·병력 실시간 전략·디스토션 기타와 공격적인 탐

- Replaced the exact runtime assets listed in `audio/BGM_IDENTITY_20261104.json`. Existing save data, gameplay, SFX and original source paths are preserved.
- Original MIDI hooks, game-specific lead rhythm, arrangement, instrumental colors and harmony; GeneralUser GS License v2.0 is included.
- Repeated source render + circular tail, -21 LUFS target, complete Vorbis decode, stereo 44100 Hz, peak and seam checks passed at media creation. Actual per-file measurements are in the manifest.
- Source integration only: existing executable has not been rebuilt. Native hardware listening and blind game identification remain unverified.
- Codex implemented this scope because the user directly requested the music changes. Existing unrelated dirty changes were retained.
- Added one persistent music owner with volume/mute methods and focus handling. Original-source/native tests are recorded separately; asset generation alone does not verify engine playback.
