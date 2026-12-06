# MadDragon 기획서 v0.4

> 최종 갱신: 2026-09-21

---

## 문제 정의

**어떤 유저가**: 모바일 전략 게임에 익숙한 20~35세 코어 게이머로, 짧은 세션 안에서 의미 있는 선택을 원하는 플레이어.

**어떤 상황에서**: 출퇴근 중 또는 짧은 여가 시간(5~15분)에 게임을 켜는데, 기존 방치형 게임은 선택이 없어 지루하고 풀 RTS는 너무 복잡하여 진입 장벽이 높은 상황.

**어떤 Pain이 있는가**: 방치형 게임을 켜도 선택할 게 없어 "그냥 보고만 있다"는 공허함으로 이탈하고, RTS를 시도하면 첫 5분 안에 조작 복잡도에 압도되어 전략적 판단 자체를 경험하지 못한 채 삭제한다. 배치와 결과 사이의 인과가 느껴지지 않아 "내 선택이 무의미했다"는 무력감이 반복 플레이 의지를 꺾는다.

---

## 주 페르소나

**이름**: 이동현 (가상)
**나이**: 34세
**직업**: 중견 제조업 영업직
**CoC 경험**: Clash of Clans를 3년 이상 플레이한 모바일 전략 게임 베테랑. 기지 배치와 병력 조합의 최적화 과정에서 진짜 재미를 느끼며, 라이브 운영(시즌 패스·이벤트)보다 단판 전략 쾌감을 선호한다.
**현재 게임 습관**:
- 평일 출퇴근 지하철에서 하루 20~30분 모바일 게임
- 주말 오전 30분 내외로 전략 게임 집중 플레이
- 광고 강제 노출·과금 유도에 즉시 이탈. CoC도 "과금 없이 즐길 수 있는 선까지"만 플레이한다.

**이 게임을 플레이하는 맥락**:
- 출퇴근 지하철 10분 세션: 웨이브 방어 1판 완료
- 점심시간 15분 세션: 기지 배치 설계 + 유닛 조합 실험
- 게임을 끊기 전에 "다음엔 저 유닛 배치 써봐야지"라는 생각이 남아야 리텐션 성립

---

## 핵심 루프

```
유저가 전장 상황(적 웨이브·기지 상태)을 확인한다
  → 유닛 배치·마법·방어 건물을 선택·배치한다
  → 전투가 실시간으로 전개되어 승패·손실이 즉시 갱신된다
  → 결과(보상/손실)를 받아 다음 빌드 전략을 수정한다
  → 다시 전장 상황 확인으로 돌아간다
```

세부 4단계:
1. **확인** — 현재 목표, 보유 자원, 임박한 위험을 한눈에 파악
2. **선택** — 5개 이하의 명확한 행동 중 하나를 결정 (유닛/마법/건물/명령/이동)
3. **결과** — 전투·점수·자원·성장 상태가 즉시 변화하여 선택의 손맛을 전달
4. **준비** — 획득 보상·변화 상태를 바탕으로 다음 선택을 설계하며 루프 반복

---

## MVP 가설

| # | 핵심 기능 | 검증할 가설 | 검증 방법 |
|---|-----------|-------------|-----------|
| 1 | 핵심 전투/운영 루프 | 한 판 안에서 선택 결과를 이해한 플레이어는 다음 판을 자발적으로 시작한다 | 1회 플레이 후 재시작률 60% 이상 |
| 2 | 위험/보상 동시 표시 HUD | 위험과 보상이 함께 보이면 선택 시간이 줄고 결과 납득도가 오른다 | 주요 선택 평균 8초 이내, 결과 불만 피드백 20% 이하 |
| 3 | 세션 간 성장 보상 | 보상이 다음 전략 빌드를 바꿀 수 있으면 반복 플레이 피로가 낮아진다 | 3판 내 서로 다른 유닛 조합 선택률 50% 이상 |
| 4 | 수비↔공격 전환 구조 | 내 기지를 직접 공략해보는 경험이 기지 설계 동기를 높인다 | "내 기지 공략" 기능 이용률 세션당 30% 이상 |
| 5 | 5파 웨이브 구성 | 파수가 증가할수록 긴장감이 높아지고 마지막 파에서 가장 높은 집중도를 보인다 | 5파 생존 시도 횟수가 1파 대비 70% 이상 유지 |

---

## 레퍼런스 분석

### 1. Mad Rocket: Fog of War (직접 레퍼런스)
- **첫 재미 경험까지 UX 단계 수**: 튜토리얼 → 첫 배치 → 첫 발사 → 결과 확인 = **4단계**
- **특징**: 안개 전쟁(FOW)으로 정보 제한 → 탐색 욕구 자극, 실시간 포격 피드백으로 즉각적 손맛
- **적용 교훈**: 안개 시스템은 정보 비대칭을 활용한 전략 깊이를 만든다. MadDragon은 이를 중세 판타지로 재해석하여 척후병 유닛이나 마법 투시로 FOW를 해소하는 선택지 구조에 적용한다.

### 2. Clash of Clans
- **첫 재미 경험까지 UX 단계 수**: 튜토리얼 빌드 → 첫 방어 성공 → 보상 획득 = **3단계, 약 2분**
- **특징**: 비동기 PvP로 오프라인 중에도 공격당하는 긴장 구조, 빌더 분리로 항상 진행감 유지
- **적용 교훈**: 첫 성공 경험을 3단계 이내로 설계하여 진입 장벽을 낮춘다. MadDragon은 튜토리얼 웨이브 1파를 반드시 플레이어가 이기도록 난이도 조정 후 즉각 보상을 지급한다.

### 3. Into the Breach (턴제 전략)
- **첫 재미 경험까지 UX 단계 수**: 배치 → 예측 화살표 확인 → 이동 결정 → 결과 = **4단계, 30초**
- **특징**: 모든 적 행동이 사전 공개되어 "완벽한 해결책"을 찾는 퍼즐 쾌감 제공
- **적용 교훈**: 적 웨이브의 진입 경로와 목표를 전투 시작 전에 힌트로 공개하면, 플레이어가 배치 단계에서 전략적 우위감을 느낀다. MadDragon의 Intel 패널에 적용한다.

---

## 성공 KPI

| 지표 | 목표 수치 | 측정 방법 |
|------|-----------|-----------|
| 첫 세션 평균 플레이 시간 | **8분 이상** | 세션 로그 평균값 |
| 첫 세션 내 2회차 진입률 | **55% 이상** | 1판 완료 후 재시작 버튼 탭률 |
| D1 리텐션 | **30% 이상** | 설치 다음날 재접속 유저 비율 |
| 핵심 선택 화면 이탈률 | **15% 이하** | 배치 화면 이탈 로그 |
| 5파 생존 성공률 (3판 이후) | **40% 이상** | 웨이브 완료 로그 |
| 3판 내 상이한 빌드 선택률 | **50% 이상** | 유닛 조합 다양성 로그 |

---

## 게임 소개

공격과 방어, 자원 약탈을 순환시키는 모바일 전략 게임.

MadDragon의 핵심 매력은 한 번의 선택이 다음 장면의 위험도, 보상, 성장 방향으로 이어지는 구조다. 이 문서는 처음 보는 사람에게 게임의 재미와 현재 방향을 빠르게 소개하기 위한 단일 기획서이며, 세부 변경 이력은 별도 업데이트 내역서에서 관리한다.

---

## 게임 플레이 예시

- **1단계**: 플레이어가 MadDragon의 현재 목표, 보유 자원, 즉시 대응해야 할 위험을 확인한다.
- **2단계**: 카드, 유닛, 배치, 명령, 이동 중 현재 상황에 맞는 핵심 행동을 선택한다.
- **3단계**: 선택 결과가 전투, 운영, 보상, 손실로 즉시 갱신되고 다음 판단의 근거가 된다.
- **4단계**: 획득한 보상이나 변화한 상태를 바탕으로 다음 선택을 준비하며 핵심 루프를 반복한다.
- **플레이 감각**: 짧은 세션 안에서 상황 파악, 의미 있는 선택, 즉각적인 피드백, 다음 목표 제시가 끊기지 않는 흐름을 지향한다.

---

## 핵심 재미

- **읽기 쉬운 상황 판단**: 지금 위험한 요소와 얻을 수 있는 보상이 한눈에 들어온다.
- **직접적인 선택 피드백**: 선택 직후 전투, 점수, 자원, 성장 상태가 변해 손맛을 만든다.
- **누적되는 성장감**: 반복 플레이가 단순 재시작이 아니라 다음 전략의 재료로 이어진다.

---

## 주요 시스템

- **핵심 선택 시스템**: 현재 국면에서 가능한 행동을 5개 이하의 명확한 선택지로 제시한다.
- **위험/보상 피드백**: 행동 전후의 이득, 손실, 위협 변화를 빠르게 보여준다.
- **레이드/기지 방어 피드백**: 현재 구현은 약탈 손실 계산, 본부 보호율, 저장 자원, 예상 손실 표시를 제공한다. 다음 개선은 공격력/방어력/마진/티어 결과 요약과 보호/노출 자원 분리를 추가해 승패 이유와 손실 위험을 한눈에 읽히게 하는 것이다.
- **성장과 해금**: 세션 결과가 능력, 카드, 유닛, 건물, 장비, 스테이지 등 다음 플레이의 선택지를 넓힌다.
- **상태별 UX**: 로딩, 빈 상태, 오류, 많은 데이터, 긴 텍스트 상황에서도 레이아웃이 무너지지 않도록 관리한다.
- **실행 안정성**: 테스트와 빌드 산출물을 기준으로 현재 플레이 가능한 범위를 계속 확인한다.

---

## 게임 구성과 규칙 (GDD 통합)

- **통합 기준 문서**: `15_MD_GDD.html`, `superpowers/specs/2026-04-30-medieval-rts-design.md`, `superpowers/specs/2026-05-15-maddragon-mobile-loop-layout-design.md`

### 화면/플레이 구조

- **개요**: Medieval RTS — 실시간 전략 · 기지 방어
- **플레이 모드**: 1인 플레이 / 비동기 PvP (예정)
- **진행 구조**: 준비 단계(병력·기지 구성) → 전투 → 결과 → 반복
- **실험 구조**: 내가 만든 수비 기지를 공격 모드로 직접 공략해볼 수 있음

### 유닛 스탯 (훈련소 Lv0 기준)

| 이름 | 역할 | HP | 데미지 | 사거리 | 속도 | 쿨다운 | 비용 | 건물 배율 | 해금 조건 |
|------|------|----|--------|--------|------|--------|------|-----------|-----------|
| 기사 | 근접 탱커 | - | - | 1.8m | - | 2.5s | 1.0s | - | 기본 제공 |
| 궁수 | 원거리 딜러 | - | - | 7.0m | - | 3.0s | 1.2s | - | 훈련소 Lv1 |
| 마법사 | 마법 광역 | - | - | 5.5m | - | 2.0s | 1.5s | - | 훈련소 Lv2 |

훈련소 업그레이드 시 HP·데미지에 배율 적용.

### 적 웨이브

| 파수 | 대기 시간 | 유닛 수 | 유닛 범위 |
|------|-----------|---------|-----------|
| 1파 | 5초 | 5기 | 인덱스 0~0 (기사) |
| 2파 | 25초 | 7기 | 인덱스 0~1 |
| 3파 | 25초 | 9기 | 인덱스 0~2 |
| 4파 | 25초 | 11기 | 인덱스 0~3 |
| 5파 (최종) | 25초 | 13기 | 인덱스 0~4 |

5파 전부 격퇴 후 22초 생존 시 승리.

### Attack Prep UI

- 유닛: 5개의 분대 슬롯으로 편성 (무제한 구매 버튼 아님)
- 마법: 전투 장착 마법은 2~3개로 제한
- Intel 패널: 적 위협 요약, 경로 힌트, 추천 카운터 표시

---

## 조작과 UX 원칙

- 주요 버튼은 44px 이상으로 유지하고, 화면당 CTA 강조색은 하나만 사용한다.
- 버튼/선택지는 한 번에 5개 이하로 노출해 판단 부담을 줄인다.
- 로딩, 빈 상태, 에러, 많은 데이터, 긴 텍스트 상태를 각각 별도 화면/컴포넌트로 확인한다.
- HUD 동일 레이어 요소는 겹치지 않게 배치하고, 겹침이 필요한 효과는 별도 depth/z-order를 쓴다.
- 400ms 이내 모든 선택에 시각적 피드백을 제공한다.

---

## 기술 스택

| 항목 | 선택 |
|------|------|
| Unity 버전 | Unity 2022.3.62f3 LTS (현재) / Unity 6 LTS (목표) |
| Render Pipeline | URP (Universal Render Pipeline) |
| Input System | New Input System (터치 + 마우스) |
| 언어 | C# / MonoBehaviour |
| 빌드 타겟 | Windows Standalone, Android, WebGL |
| 테스트 | NUnit (편집 모드 테스트) |

---

## 현재 개발 상태 (2026-07-02 기준)

| 항목 | 체감도 |
|------|--------|
| 완성 목표 대비 구현 | 약 57% |
| 첫 세션 핵심 루프 전달 가능성 | 약 63% |
| UI/리소스 일관성 | 약 53% |
| 콘텐츠와 반복 플레이 분량 | 약 53% |
| 빌드/실행 안정성 | 약 67% |

> 실제 플레이 테스트 후 ±15%p 보정 예정.

레이드/기지 방어 가독성 현재 상태:
- 구현 확인: `RaidLossCalculator`, `RaidForecast`, `ResourceStorageSystem`이 저장 자원/보유 지갑 손실과 보호율을 계산한다.
- UI 확인: 캠페인 허브와 기지 관리 화면이 저장 골드, 지갑 골드, 본부 레벨, 저장 한도, 예상 약탈 손실을 표시한다.
- 테스트 근거: `RaidLossCalculatorTests`, `ResourceStorageSystemTests`, `CampaignHubScreenTests`가 손실률, 보호율, 저장/수거, 허브 버튼 흐름을 검증한다.
- 남은 공백: 공격 결과 화면의 공격력/방어력/마진/레이드 티어, 보호 자원/노출 자원 분리, 최근 자원 변화 로그는 아직 명확한 완성 UI로 확인되지 않았다.

---

## 남은 리스크와 다음 우선순위

- 첫 화면에서 게임의 목표와 다음 행동이 5초 안에 보이는지 확인한다.
- 주요 선택의 결과 예측과 실제 결과가 어긋나는 지점을 플레이 테스트로 수집한다.
- 레이드 결과 패널에 공격력, 방어력, 마진, 승패, 레이드 티어, 획득/놓친 자원을 한 줄 요약으로 추가한다.
- 기지 관리/공격 준비 흐름에서 보호된 자원, 노출된 자원, 예상 손실, 손실 감소 행동을 분리해 보여준다.
- 자원 변화는 before/delta/after 또는 최근 이벤트 목록으로 감사 가능하게 만들어 손실 후 납득도를 높인다.
- 기획서에 남아 있던 변경 이력성 내용은 업데이트 내역서로 계속 이동해 소개 문서의 밀도를 유지한다.

---

## AI 생성 에셋 목록

| 파일명 | 용도 추정 |
|--------|-----------|
| maddragon_building_atlas.png | 건물 스프라이트 아틀라스 (불투명) |
| maddragon_building_atlas_transparent.png | 건물 스프라이트 아틀라스 (투명 배경) |
| maddragon_icon_atlas.png | UI 아이콘 모음 아틀라스 (불투명) |
| maddragon_icon_atlas_transparent.png | UI 아이콘 모음 아틀라스 (투명 배경) |
| maddragon_ui_kit_atlas.png | UI 컴포넌트 키트 아틀라스 (불투명) |
| maddragon_ui_kit_atlas_transparent.png | UI 컴포넌트 키트 아틀라스 (투명 배경) |
| maddragon_unit_card_atlas.png | 유닛 카드 일러스트 아틀라스 (불투명) |
| maddragon_unit_card_atlas_transparent.png | 유닛 카드 일러스트 아틀라스 (투명 배경) |

---

## 적용 리소스

- 런타임에 쓰이는 대표 이미지와 UI 리소스는 `Assets/Resources/MadDragonArt/` 경로를 기준으로 관리한다.
- 새 이미지가 필요할 때는 프로젝트 접두어 `maddragon_`을 포함한 lowercase kebab-case 파일명을 사용한다.
- 최종 런타임 비주얼은 PNG/WebP 등 비트맵 자산을 우선 사용하고, SVG 또는 코드 드로잉은 문서/임시 참조로만 남긴다.

---

## 빌드, 테스트, 릴리스

- Unity Editor 빌드 또는 CLI 배치 빌드를 통해 `release/MadDragon.exe` 생성.
- 빌드 성공 후 `MadDragon_v{버전}_portable.exe`를 프로젝트 루트에 배치.
- 문서 전용 갱신에서는 실행 파일을 새로 생성하지 않는다.
- 레이드/자원 로직의 가까운 검증 명령은 Unity EditMode 테스트에서 `RaidLossCalculatorTests`, `ResourceStorageSystemTests`, `CampaignHubScreenTests`를 실행하는 것이다.

---

## 개선 제안

> 아래 제안은 현재 기획을 바탕으로 도출한 우선순위별 개선 방향입니다.

### 🎮 게임플레이 / 핵심 기능
| 우선순위 | 제안 | 기대 효과 |
|---------|------|---------|
| 높음 | 웨이브 시작 전 3초 카운트다운 동안 적 진입 경로를 반투명 화살표로 미리 표시하여 배치 수정 기회 제공 | 배치 화면 이탈률 15% 목표 달성 가속, "결과 예측과 실제 결과 어긋남" 리스크 직접 해소 |
| 높음 | 전투 패배 후 결과 화면에서 "이 웨이브를 막으려면 [유닛명] 1개를 [위치]에 배치하면 어땠을까" 형태의 AI 힌트 한 줄 표시 | 다음 판 재시작률 상승 (1판 완료 후 재시작률 60% 목표 지원), 전략 학습 곡선 완만화 |
| 중간 | 수비 기지 공략 모드(내 기지를 공격) 완료 시 "방어 취약 구역 히트맵" 제공 — 가장 많이 뚫린 방어선 위치를 색상 강도로 표시 | "내 기지 공략" 이용률 30% 목표 달성, 기지 재설계 동기 유발 |
| 중간 | 5파 도중 특정 조건(예: 마법 3회 사용, 유닛 전멸 없이 3파 통과)을 달성하면 즉시 보너스 보상을 지급하는 도전 목표 시스템 | 5파 생존 시도 횟수 70% 유지 목표 지원, 중간 이탈 방지 |
| 낮음 | 3개 이상의 상이한 유닛 조합으로 승리 기록 보관 및 각 조합별 승률 통계 화면 제공 | 3판 내 상이한 빌드 선택률 50% 목표 지원, 전략 메타 탐색 동기 부여 |

### 🖥️ UX / UI
- **배치 단계의 정보 과부하**: Intel 패널(적 위협·경로·카운터 추천)과 유닛 슬롯이 동시에 노출되면 시선이 분산된다. Intel 패널을 탭으로 접을 수 있는 토글 버튼을 우상단에 배치하되 첫 3판은 자동 펼침으로 튜토리얼 역할을 겸하게 한다.
- **결과 화면의 정보 밀도**: 패배 후 손실(유닛 수, 피해량)과 획득 보상이 같은 공간에 나열되어 다음 행동 방향이 불명확하다. "다음엔 이렇게 해봐" CTA를 결과 화면 최하단 단독 강조색으로 고정 배치한다.
- **웨이브 진행 중 선택지 제한 위반 리스크**: 전투 중 마법 발동·유닛 추가 등 동시 선택 가능 항목이 5개를 초과할 수 있다. 전투 단계에서는 마법 2~3개 슬롯만 활성화하고 나머지는 비활성 잠금 처리하여 Hick's Law 기준을 유지한다.

### 💰 수익화 전략
- **시즌 패스 (배틀패스형)**: 4~6주 단위로 테마별 유닛 스킨·건물 외형 세트를 제공. MadDragon은 세션 반복 구조가 명확하므로 "판 수 달성" 기반 미션 트랙이 일상 접속 동기로 작동한다. 유닛 성능 변화 없는 외형만 보상으로 제한해 과금 강요 이탈 방지.
- **원타임 스타터 팩**: 첫 3판 완료 후 한 번만 노출되는 저가(1,200~2,500원) 팩. 기사·궁수·마법사 스킨 1종 + 훈련소 즉시 업그레이드 1회권 구성. 코어 게이머의 "광고·과금 강요 이탈" 특성을 고려해 팝업이 아닌 결과 화면 내 배너로 노출.
- **광고 선택형 (Rewarded Ad)**: 패배 후 "광고 시청 → 직전 파수부터 재시작" 선택지. 강제 노출 없이 절박한 순간에만 노출해 이탈보다 광고 시청을 선택하게 유도.

### 📦 콘텐츠 확장
- **단기(1~2개월):** 중세 판타지 테마 적 유닛 2종 추가(트롤 돌격병·흑마법사 원거리) + Intel 패널 카운터 추천 연동. 기존 5파 웨이브 구조를 유지하면서 유닛 범위 인덱스(0~4)를 6~7로 확장해 전략 조합 경우의 수를 2배 이상 확대.
- **중기(3~6개월):** 비동기 PvP 구현 — 상대방이 오프라인일 때 설계한 기지를 공격하고 결과를 다음 접속 시 확인하는 구조. 랭크 점수 시스템과 주간 리더보드를 연동해 D7 리텐션 기반을 형성.
- **장기(6개월+):** 중세 세계관 챕터 스토리 캠페인(10~15스테이지) 추가. 각 스테이지에서 보스 웨이브 전용 특수 지형(성벽 파괴, 좁은 협곡)을 도입해 기지 배치 전략에 새로운 제약과 쾌감을 부여.

### ⚙️ 기술적 개선
- **웨이브 데이터 외부화**: 현재 파수별 유닛 수·대기 시간이 코드에 하드코딩되어 있을 가능성이 높다. ScriptableObject 또는 JSON 파일로 외부화하면 콘텐츠 확장 시 재빌드 없이 웨이브 파라미터 조정이 가능해 라이브 밸런싱 속도가 3배 이상 단축된다.
- **Unity Analytics 통합**: Firebase Analytics 또는 Unity Gaming Services Analytics를 조기 연동하여 KPI(재시작률·이탈 화면·빌드 다양성)를 실데이터로 수집한다. 현재 체감도 기반 추정치(±15%p)를 실측 데이터로 대체해 다음 스프린트 우선순위를 객관화한다.
- **NUnit 편집 모드 테스트 확대**: 현재 전투 판정(피해 계산·사거리 판정)이 런타임에서만 검증된다면, MonoBehaviour 의존성을 분리한 순수 C# 전투 로직 클래스를 도입하고 최소 5개 이상의 단위 테스트를 추가한다. 빌드 안정성 67% → 80%+ 개선 목표.

---

## 2026-06-28 v0.6.1 런타임 성 리소스 갱신
- 적용 자산: `Assets/Resources/MadDragonArt/Buildings/player_castle.png`
- 적용 범위: `GeneratedArtLibrary.LoadSprite("Buildings/player_castle")` 경로로 로드되는 플레이어 성/기지 대표 비주얼을 더 밝고 입체적인 418x418 PNG로 교체했다.
- 참조 안정성: 동일 경로 교체로 런타임 로더와 Unity `.meta`를 유지했고, 원본은 `_temp/asset_backups/2026-06-28_player_castle/player_castle.original.png`에 보관했다.
- 검증 상태: PNG 크기/해시와 `.meta` 무변경을 확인했다. Unity 배치 빌드는 라이선스/에디터 상태에 따라 별도 검증한다.

---

## 평가 결정 (2026-07-01)

**결정**: 보류
**종합 점수**: 5.5/10

### 핵심 강점
- 기지 배치 + 웨이브 방어라는 CoC 친숙 구조로 진입 장벽이 낮음
- v0.6.1까지 아트 리소스가 꾸준히 갱신되고 있어 비주얼 완성도 향상 중
- 비동기 PvP(기지 공격) 계획이 D7 리텐션 기반을 만들 수 있는 구조

### 치명적 약점
- CoC와 직접 경쟁 구도이며 차별점(드래곤 MadDragon 테마)이 기획서에 불충분하게 명시됨
- 유닛 수치(공격력·사거리·쿨다운)가 기획서에 미기입 상태 — 밸런싱 기준 없음
- Unity 에디터 라이선스 문제로 빌드 안정성 67% 수준 유지

### 보류 재착수 조건
- 유닛 5종 이상의 수치표(공격력·사거리·비용·쿨다운) 완성
- CoC 대비 차별점 1가지 구체화 (예: "드래곤이 매 파수마다 변형되는 동적 보스" 또는 "기지 공격이 퍼즐 형태로 전개")
- Unity 빌드 환경 정상화 (에디터 라이선스 확보 또는 빌드 서버 설정)
- PokerStrike·LotteryFantasy 중 1개 출시 완료 후 재착수
---
## 포트폴리오 리뷰 개선 계획 (2026-07-01)
**종합 평가**: 5.5/10 | **결정**: 🔶 보류

### 보류 이유
- 유닛 HP/데미지 수치 미기입 — 핵심 콘텐츠 미완
- Clash of Clans 직접 경쟁 → 고유 훅 부재

### 재착수 조건
- [ ] 유닛 3종 스탯 수치 전부 확정
- [ ] "안개 전쟁" or "공수 순환" 중 핵심 차별 훅 1개 완성
- [ ] 5웨이브 완성 플레이 테스트 통과

## 2026-07-02 레이드 결과 요약 모델

- 추가 구현: `Assets/_Game/Scripts/Economy/RaidResultSummaryModel.cs`
- 테스트 추가: `Assets/_Game/Tests/EditMode/RaidResultSummaryModelTests.cs`
- 역할: 기존 `RaidForecast`를 결과 라벨, 본부 보호율, 저장 자원 손실, 지갑 자원 손실, 총 손실, 다음 행동 힌트로 바꿔 결과 화면 연결 전에도 문구 정책을 테스트 가능하게 만든다.
- 검증: Unity 2022.3.62f3 batchmode에서 스크립트 컴파일은 성공했다. 다만 현재 CLI 실행은 테스트 결과 XML을 생성하지 않아 Unity Test Runner 재실행이 필요하다.

## 2026-07-02 실행파일 최신화

- 이번 배치에서 레이드 결과 요약 런타임 모델을 추가한 뒤 Unity `BuildWindows64` 배치 빌드를 실행했다.
- 빌드 로그 기준 `Build Finished, Result: Success.`를 확인했고, `release/MadDragon_Data/Managed/MedievalRTS.Runtime.dll`이 새 런타임 모델을 포함한 크기 131,584바이트로 갱신됐다.
- `MadDragon_v0.6.1_portable.exe`와 `MadDragon_v0.6.1_portable_Data`를 프로젝트 루트와 `release/`에 재배치했고, Google Drive 실행파일 폴더의 `15_MadDragon_v0.6.1_portable.exe`도 교체했다.
- 제한: Unity `-runTests`는 이번 CLI 세션에서 결과 XML을 생성하지 않아 EditMode 테스트 최종 인증은 Unity Test Runner 재실행이 필요하다.


## 2026-09-18 고유 개선 구현 명세

- 3영역 모바일 HUD: 위험·자원·즉시 행동만 상시 노출하고 보조 통계는 펼침 패널로 이동한다.
- 성장 변화량: 피해·생존·공격 주기의 현재값→변경값과 다음 보스 연관성을 선택 전에 표시한다.
- 첫 보스·재도전: 남은 웨이브와 중간 목표를 표시하고 실패 기록 기반 재도전 보너스를 하나 선택한다.

Unity 미실행 원칙에 따라 설계·검증 기준으로 반영했으며 런타임 완료로 표기하지 않는다.

## 2026-09-21 전투 HUD 3영역 적용

- 예시 화면: `docs/design-references/2026-09-21-battle-hud-three-zones.png`
- 전투 중 가장 먼저 읽어야 할 정보를 `시간 → 방어 목표 HP → 누적 보상` 순서로 분리했다. 상단 바는 좌측 25%, 중앙 42%, 우측 33%의 고정 영역을 사용한다.
- `BattlePriorityModel.BuildHudStatus`가 표시용 데이터와 시간 상태를 만들고, `MobileBattleHud`가 세 영역에 배치한다. 30초 이하 경고, 10초 이하 위험 색상으로 전환한다.
- 기본 상태는 `TIME --`, `OBJECTIVE BASE HP --`, `REWARD +0G +0 HONOR`이며 음수 입력은 0으로 보정한다. 긴 문자열은 기존 자동 축소를 사용한다.
- 독립 순수 C# 검증은 11/11 통과했다. Unity EditMode/씬/빌드 및 좁은 모바일 화면 검증은 수행하지 않았으므로 완료로 기록하지 않는다.
- 현재 배포본은 여전히 v0.6.2이며 이번 변경을 포함하지 않는다.


## 2026-11-04 UI 프레임·문자·버튼 역할 점검

사용자 직접 요청에 따라 Codex가 현재 소스를 수정했다. 주 행동 Play/Collect는 기존 채움형을 유지하고 Prep/Base/Hub 등 보조·복귀 버튼에 윤곽선 변형을 적용했다. 기존 액션 콜백·재화·수치·배치는 유지한다. 소유 변경은 MobileUiFactory와 세 화면의 SecondaryButton 호출부다. 실제 최종 검증 결과는 전체 UI 감사 보고서의15번 항목을 참조한다. 배포본은 교체하지 않았다.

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

## 2026-11-21 애니메이션 실제 연결 감사 — 기존 Toony RTS Animator 연결 유지

기존 6개 Knight/Archer/Mage/Scout/Cavalry/Catapult controller와 Unit의 실제 move/Attack/Hit/Death hook, root motion off를 검토했다. 14의 새 graph를 중복 추가하지 않았다.

정본 SHA와 일치하는 격리 사본에서 PlayMode 1/1 통과. 6개 실제 Unit/controller의 5상태씩 30clip pose를 샘플링하고 24개 이동·공격·피격·사망 연결, root motion 6개 off와 피격 후 HP99를 확인했다. Catapult idle은 의도적인 정지이며 Walk/Attack의 관절 변화는 확인됐다. headless Unit.Update/Animator.Update 통제 fixture로, GPU/native 자연 전투 화면 검수가 아니다. 정본 runtime/settings는 변경하지 않았으며 animation-15-audit.json에 사본과 9개 source/controller SHA를 기록했다.

검증 한계: 기존 정식 MadDragon 빌드는 변경하지 않았다. 새 전체 캠페인·장시간 전투 검증은 아니다.


## 2026-11-29 NPC 보좌관 행동 안내 — 0.6.3 preview 전달 검증

작업 계약: implementation / 정본 C:/work/project-resume/games/15_MD / 승인된 NPC 추가 기준에 따라 기존 원정 지휘소·명령 HUD에 보좌관 짧은 대사를 제공하고 Windows 최종 EXE까지 검증한다. 기존 아트·병력·명령 잠금·보상·진행·동시 수정은 보존한다. 외부 게시/설치/엔진 업그레이드와 사용자 PC 전면 입력은 범위 밖이다.

원정 지휘소에서는 ‘전투 시작’, 전투에서는 실제 대기 아군의 명령 수락을 기다린다. 적/잠긴 명령·실패·다음 버튼으로는 진행하지 않는다. F2 접기, F3 안내 건너뛰기, F4 다시 보기는 독립 npc-advisor-v1.json만 변경한다. 기존 navy/gold 색과 보좌관 역할을 재사용하며 신규 외부 초상/자산은 없다. 안내 클릭은 전장 명령으로 통과하지 않도록 기존 overUI 판정에 포함한다. 준비/기지 모달을 덮지 않으며 일시정지 소유권은 바꾸지 않는다.

소스 검증: 실제 NUnit RED 1건을 확인한 후 전체 EditMode 68/68 통과(주요 순서·실패·복원·1280×720/1920×1080/960×540 경계). 정확한 Editor 2022.3.62f3 (96770f904ca7), 표준 -buildWindows64Player 성공. C 캐시를 바꾸지 않고 D 전용 mirror에서 Assets/Packages/ProjectSettings 전 파일 SHA-256을 정본과 대조했다. EXE와 Data/DLL을 포함한 137개 런타임 manifest를 검증하고 기존 배포를 보관 후 폴더 교체했다. launcher 해시만으로 변경을 식별하지 않는다.

최종: D:/CodexOutputs/MadDragon/MadDragon.exe, version 0.6.3, preview=true. EXE SHA256 f5f73d8616a2500e0fb0223d83774e2d7f6a74c1bbdad772f4fefc9bf5812036. MedievalRTS.Runtime.dll SHA256 97c6b745ba85a6ff6c3e5b9a9261979a3eee6f543fe7ad9213dc2df2201265d6. build-manifest.json SHA256 b6a04d30a356a25822ad4ed2aaee8783c17104279f39626260e6fcb70267e96d.

실제 최종 EXE headless 실행: 전용 D native-profile에서 실제 Play 버튼 UnityEvent → 실제 EnterBattle → Attack 버튼 UnityEvent → 실제 TestSimpleUnitAI.CommandAttack 수락/잠금 → 안내 완료 7검사 통과. 별도 프로세스 재시작 3검사로 완료 저장 복원을 확인했다. HP/자원/RNG/보상/완료 상태를 대입하지 않았다. 기본 SaveSystem 경로만 전용 profile로 보내고 명시적 사용자 경로는 보존한다. 음량 0 및 -noaudio, qa/automation metrics-root D 경로 사용. Win32 EnumWindows/IsWindowVisible/GetForegroundWindow로 실제 PID 31464(23회),29224(16회) 관측: 모든 소유 창 invisible, foreground=false. 두 실행 exit0, 프로세스 정리 완료.

근거: D:/CodexBuilds/tasks/npc-expansion-20261129/MadDragon/edit-tests.xml, build.log, source-snapshot.json, final-runtime-qa.json, native-profile/native-actions.json 및 native-restart.json. 최종 배포의 build-manifest.json/current-release.json. 예전 배포는 D 작업 폴더 previous-final에 보존했다.

한계: NullGfxDevice headless이므로 shader unsupported 경고가 있으며 GPU 렌더/사람 마우스 드래그/OS 전면 입력/시각 완성도/실제 전투 승리는 검수하지 않았다. 실제 UI callback과 게임 operation 실행을 증명하며 운영체제 입력 자동화와 구분한다. 사람 학습 효과 기준선·관찰 표본은 unknown, 기능 검증을 효과 입증으로 표시하지 않는다. 다음 확인은 사용 가능한 때 일반 실행에서 지휘소/전투 안내의 가독성을 보는 것이다.

## 2026-12-01 · 명시적 QA 이동 검증 보강
기존 NpcAdvisorVerification의 QA-only flow를 보강했다. -npc-verify와 private profile/-batchmode의 기존 opt-in을 유지하며, 실제 생산되어 AwaitingOrders인 플레이어 유닛에 CommandMove(start+forward3u)를 전달하고 실제 Update 이동으로 시작점 대비 >0.5u 이동했을 때만 PASS한다. transform/HP/자원/난수/완료 대입 없음. 일반 플레이 규칙/입력/아트 변경 없음. 기존 attack-command evidence에 이동증거가 없어 acceptance RED, 변경 후 실제 standalone PASS9checks. Unity2022.3.62f3 D warmworkspace 재빌드 성공. 이전 source snapshot 대비 변경은 담당 QA driver1개뿐이다. 최종 D:/CodexOutputs/MadDragon 0.6.3preview revisionqa-movement-20261201,137runtimefiles SHA 대조PASS. 이전전체배포 previous15 보존. D새build와표준final 각각 숨김실행88/49 Win32samples,visible/foregroundfalse,exit0. 최종근거 D:/CodexBuilds/tasks/drive-release-20261201/profiles/15-final-move/native-actions.json. GPU/사람입력 검수·Drive게시 아님.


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

<!-- RESULT-RESOURCE-LEDGER-20261206:START -->
## 2026-12-06 · 결과 자원 원장 — 정본 반영

이 결과 원장은 방금 끝난 전투의 관측 가능한 자원 변화와 다음 레이드의 가정을 같은 숫자로 혼동하지 않게 한다. 2026-12-06에 정본 코드·문서에 반영됐다. 무음 Unity 대상 검증은 PlayMode 9/9, EditMode 2/2 및 4/4를 통과했다. 새 실행 파일·패키지·릴리스는 만들지 않았다.

### 결과 화면이 표시하는 사실

- 전투 시작 시점에 보유 지갑과 보관 자원을 분리 복사하고, 결과 표시 시점에 다시 분리 복사한다. 두 스냅샷이 모두 있으면 `before +signed delta = after` 형식으로 **Wallet Gold**, **Wallet Honor**, **Stored Gold**의 실제 관측 변화를 표시한다.
- 스냅샷이 없으면 `Actual battle resource record: unavailable.`로 남긴다. 0 보상·0 손실·임의의 손실을 채워 넣지 않는다.
- 전투별 손실 원장이 없으므로 `Battle losses: not recorded`를 유지한다. 이는 손실이 0이라는 뜻이 아니라 현재 기록되지 않았다는 뜻이다.

### 미래 예측과의 분리

- `Next raid forecast`와 그 `Estimated`/가정 문구는 다음 레이드에 대한 예상일 뿐, 방금 끝난 전투의 정산이 아니다.
- 결과 표시가 live 지갑, 골드/무공 스칼라, 보관 자원 또는 `BuildCurrentRaidForecast()`의 입력·출력을 바꾸지 않는다. 결과는 복사본으로만 만든다.

### 검증 범위와 20:9 한계

- 대상 PlayMode는 전후 지갑·스칼라·보관 자원·forecast가 같으면서도 `100 +30 = 130`, `7 -3 = 4`, `20 +5 = 25`를 표시하는지 확인한다.
- Unity 2022.3.62f3의 일반 그래픽 batch runner에서는 `Screen.SetResolution(1280,576)`와 시작 화면 플래그 뒤에도 `Screen.width`가 640으로 남았다. 따라서 네이티브 ScreenSpaceOverlay 1280×576 화면을 확인했다고 주장하지 않는다.
- 대신 production CanvasScaler 설정(1280×720 기준, match 0.5)을 복제한 제어 Canvas/CanvasScaler fixture에서 1280×576의 `sqrt(0.8)` scale factor와 실제 Canvas root, 결과 패널·버튼·텍스트 bounds를 검사한다. 전체 PlayMode suite 통과 주장은 하지 않는다.
<!-- RESULT-RESOURCE-LEDGER-20261206:END -->


## 2026-12-06 최신 실제 자원 결과 실행본 0.6.6 검증

이미 승인·커밋된 실제 전투 자원 장부와 결과 패널을 현재 저장된 씬에서 다시 빌드했다. 실제 보유/저장 자원의 전투 전후 값·증감·잔액과 가정된 다음 습격 예측을 분리한다. 고유 GUID 참조가 남고 대체 동일 바이트가 없던 기존 PSD4개와 meta4개는 이전 HEAD의 정확한 바이트로 복원한 상태다. 신규 게임 규칙/유닛/밸런스/아트는 추가 변경하지 않았다. 버전0.6.6과 기존 명시적 결과 QA에만 실제 장부 텍스트·관측 잔액 검증/증거를 보완했다. 정본1906개 입력을 전용 빌드 입력과 대조하고, 설치된 정확한 Unity2022.3.62f3/기존 잠긴4패키지·32기본 모듈을 사용했다. 설치·업데이트·외부 registry 통신은 없다. Edit81개 통과. 첫 Edit 종료에서 일시적인 소유 자식 신원 수렴 실패로 원래 guard는 실패했으며 보존한다. 2회 완전한 새 프로세스 스냅샷·해당 명명 job 부재·리스너0으로 별도 현재 종료를 입증했고 누락된 기존 lock sidecar를 복사해 로컬 패키지 감사도 확인했다. 저장 씬 빌드와 후보/실제 표준 실행본은 원래 엄격 guard 종료를 통과했다. 후보·표준본 각각 기존 출전/실제 이동 뒤 명시적 QA 치명타 승리·패배 fixture로 실제 결과 패널의 Wallet/Stored 전후 행, 기존 실제 획득·다음 습격 분리, 텍스트 컨테이너 적합, 음소거를 확인했다. 통제한 치명타 결과는 자연 승리/패배나 전체 캠페인 인증이 아니다. 숨김/nographics 검증이며 사람의 GPU 화면·청감·재미·학습/장기 플레이는 미검증이다. 전체 최종147개 파일/런타임142개 해시 일치. 실행기 SHA-256 f5f73d8616a2500e0fb0223d83774e2d7f6a74c1bbdad772f4fefc9bf5812036(Unity 공용 실행기), 실제 게임 DLL SHA-256 43a3aed2f75615bf36488e6272ad213ee21e553af5a9f59641641fc98e3b6d73, payload SHA-256 01787140561485e2fedbfad7cf0bc06cd830ec86c996b69c28a444fc49203603. 이전 전체 최종본은 별도 보존했다. 근거: D:/CodexBuilds/tasks/presentation-implementation-20261205/git-drive-20261206/15-new/root-closeout-check.json.
