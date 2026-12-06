// Assets/_Game/Scripts/Testing/TestBootstrap.cs
// ─ 준비 화면: 골드로 병력 구성
// ─ 출전 시: 병력 전체 도열 (황색 링 = 명령 대기)
// ─ 좌클릭 선택 → 우클릭 목적지/적 → 명령 잠금 (재지정 불가)
// ─ 방향 버튼: 대기 중인 병력 일괄 파견
// ─ 시야 시스템: 아군 시야 밖 적 유닛 은폐
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MedievalRTS.Core;
using MedievalRTS.Data;
using MedievalRTS.Units;
using MedievalRTS.Buildings;
using MedievalRTS.Battle;
using MedievalRTS.Economy;
using MedievalRTS.UI;
using MedievalRTS.Visuals;
using MedievalRTS.Feedback;
using LocalGameMetrics;

namespace MedievalRTS.Testing
{
    public class TestBootstrap : MonoBehaviour
    {
        private GameMetrics _metrics;
        private string _metricsRunId;
        public string MetricsFilePath => _metrics?.FilePath;
        // ═══════════════════════════════════════════════════════
        //  유닛 정의
        // ═══════════════════════════════════════════════════════
        private struct UnitDef
        {
            public string name, assetName, desc;
            public int    hp, dmg, cost;
            public float  speed, atkRange, cooldown, threat, bldgMult;
            public Color  color;
            public int    valorToUnlock;
        }

        private static readonly UnitDef[] Defs =
        {
            new UnitDef{name="기사",  assetName="Knight",  desc="탱커 근접",  hp=150,dmg=22,cost=50, speed=2.5f,atkRange=1.8f,cooldown=1.0f,threat=6f, bldgMult=1.0f,color=new Color(0.2f,0.4f,1f),   valorToUnlock=0},
            new UnitDef{name="궁수",  assetName="Archer",  desc="원거리 딜",  hp=70, dmg=30,cost=35, speed=3.0f,atkRange=7.0f,cooldown=1.2f,threat=9f, bldgMult=1.0f,color=new Color(0.2f,0.8f,0.8f), valorToUnlock=0},
            new UnitDef{name="마법사",assetName="Mage",    desc="건물 마법",  hp=90, dmg=55,cost=75, speed=2.0f,atkRange=5.5f,cooldown=1.5f,threat=7f, bldgMult=1.8f,color=new Color(0.7f,0.1f,0.9f), valorToUnlock=0},
            new UnitDef{name="정찰병",assetName="Scout",   desc="저렴·고속",  hp=50, dmg=18,cost=25, speed=5.5f,atkRange=1.5f,cooldown=0.8f,threat=5f, bldgMult=1.0f,color=new Color(0.3f,0.8f,0.3f), valorToUnlock=0},
            new UnitDef{name="기병",  assetName="Cavalry", desc="돌격대",     hp=130,dmg=32,cost=70, speed=6.0f,atkRange=1.8f,cooldown=0.9f,threat=7f, bldgMult=1.0f,color=new Color(1f,0.85f,0.1f),  valorToUnlock=1},
            new UnitDef{name="공성기",assetName="Catapult",desc="건물 특화",  hp=50, dmg=85,cost=110,speed=1.2f,atkRange=10f, cooldown=2.5f,threat=6f, bldgMult=3.5f,color=new Color(1f,0.45f,0.1f),  valorToUnlock=2},
        };

        // ═══════════════════════════════════════════════════════
        //  게임 상태
        // ═══════════════════════════════════════════════════════
        private enum Phase { Prep, Battle, GameOver }
        private Phase _phase = Phase.Prep;

        private const float BattleTimeLimit = 180f;
        private const float RaidScoutDuration = 12f;
        private const int RaidScoutIndex = 3;
        private bool _raidScoutAssigned;
        private bool _raidScoutActive;

        private int   _gold  = 999999;
        private int   _valor = 0;
        private float _elapsed;
        private float _dmgMult = 1f;
        private readonly int[]        _roster   = new int[6];
        private readonly HashSet<int> _unlocked = new HashSet<int>();

        // 전투 중 획득 통계
        private int _earnedGold, _earnedValor, _destroyedBuildings;

        // 모드 선택
        private bool _defenseMode = false;

        // ═══════════════════════════════════════════════════════
        //  씬 오브젝트
        // ═══════════════════════════════════════════════════════
        private Building _enemyCastle;
        private Building _playerCastle;
        private readonly List<Building>         _enemyBarracks     = new List<Building>();
        private readonly List<Building>         _allEnemyBuildings = new List<Building>();
        private readonly List<Building>         _allPlayerBuildings = new List<Building>();
        private readonly List<TestSimpleUnitAI> _playerUnits       = new List<TestSimpleUnitAI>();
        private readonly List<TestSimpleUnitAI> _selectedUnits     = new List<TestSimpleUnitAI>();
        private readonly List<GameObject>       _wallSegments      = new List<GameObject>();
        private int _gateIndex = 2; // 동쪽 성벽 중 어느 칸이 문인지

        // 수비 진형 구성
        private bool _defenseSetupActive;
        private int  _selectedPlaceBldg = -1; // 0=방어탑, 1=성벽
        private GameObject _dsHud;
        private Text _dsGoldText, _dsStatusText;
        private readonly Button[] _dsPalBtns  = new Button[2];
        private readonly Text[]   _dsPalLbls  = new Text[2];
        private readonly Button[] _dsUnitBtns = new Button[6];
        private readonly Text[]   _dsUnitLbls = new Text[6];
        private readonly Button[] _dsSpecBtns = new Button[6];
        private readonly Text[]   _dsSpecLbls = new Text[6];
        private Button _startBattleBtn, _enterSetupBtn;
        private int _stagingCol, _stagingRow;

        private static readonly (string label, int cost)[] _placeDefs =
        {
            ("방어탑", 80),
            ("성벽",   20),
        };

        // ═══════════════════════════════════════════════════════
        //  UI
        // ═══════════════════════════════════════════════════════
        private Font       _font;
        private GameObject _canvas;
        private GameObject _prepPanel, _battleHud, _upgradePanel, _resultPanel;
        private GameObject _rightPanel;
        private GameObject _spellSectionRoot; // 마법 구매 섹션 전체 (레이블 + 버튼)

        // 준비 화면
        private Text   _prepGoldText, _rosterText;
        private Button _modeToggleBtn;
        private Text   _modeToggleLbl;
        private readonly Button[] _buyBtns   = new Button[6];
        private readonly Text[]   _buyLabels = new Text[6];

        // 전투 HUD
        private Text       _valorHudText;
        private GameObject _unitTypeBar, _spellTray, _tacticsTray, _selectionBox;
        private Vector2    _dragStart;
        private bool       _isDragging;
        private readonly HashSet<GameObject>  _revealedBuildings = new HashSet<GameObject>();
        private readonly HashSet<Vector2Int>  _revealedCells     = new HashSet<Vector2Int>();
        private readonly List<FowVisualCell>  _fowVisualCells    = new List<FowVisualCell>();
        private const float FowCellSize = 2f;
        private const float FowMinX = -30f;
        private const float FowMaxX = 30f;
        private const float FowMinZ = -15f;
        private const float FowMaxZ = 15f;
        private LineRenderer _spellRangeCircle;
        private GameObject _fowVisualRoot;
        private Material _fowVisualMaterial;

        private struct FowVisualCell
        {
            public Vector2Int cell;
            public Vector3 worldCenter;
            public Renderer renderer;
        }

        // 기지 개발
        private readonly Button[] _upgBtns = new Button[4];

        // 결과
        private Text _resultText, _resultStatsText;

        // 전투 중 자원 현황 패널

        // 특수 건물 UI (준비 화면 우측)
        private readonly Button[] _specialBldgBtns = new Button[6];
        private readonly Text[]   _specialBldgLbls = new Text[6];

        // 마법 구매 UI (준비 화면 우측)
        private readonly Button[] _spellBuyBtns = new Button[5];
        private readonly Text[]   _spellBuyLbls = new Text[5];

        // 마법 전투 버튼
        private int _pendingSpell = -1;
        private readonly Button[] _spellBattleBtns      = new Button[5];
        private readonly Text[]   _spellBattleChargeLbls = new Text[5];
        private ResourceWallet _ownedResources;
        private ResourceStorageSystem _resourceStorage;
        private ResourceWallet _battleStartOwnedResources;
        private ResourceWallet _battleStartStoredResources;
        private CampaignHubScreen _campaignHubScreen;
        private BaseManagementScreen _baseManagementScreen;
        private AttackPrepScreen _attackPrepScreen;
        private MobileBattleHud _mobileBattleHud;

        // ═══════════════════════════════════════════════════════
        //  라이프사이클
        // ═══════════════════════════════════════════════════════
        private void Start()
        {
            _metrics=UnityMetrics.Create("game-15","metrics-15-20261121-v2",new Dictionary<string,Dictionary<string,string>> {
                {"run_started",GameMetrics.Fields("scout_assigned","boolean","unit_count","number")},
                {"run_ended",GameMetrics.Fields("earned_gold","number","earned_valor","number","destroyed_buildings","number","end_reason","string")},
                {"resource_collected",GameMetrics.Fields("transaction_id","string","resource_id","string","amount","number","after","number","before","number","mode_id","string")},
                {"upgrade_committed",GameMetrics.Fields("upgrade_id","string","valor_cost","number","before","number","after","number","mode_id","string")}
            });
            BuildingEffectSystem.Reset();
            SpellSystem.Reset();
            _ownedResources = new ResourceWallet();
            _ownedResources.Add(ResourceType.Gold, _gold);
            _resourceStorage = new ResourceStorageSystem(1);
            _resourceStorage.AddProducer(new ResourceProductionBuilding("GoldMine", ResourceType.Gold, 8f, 1200));
            BuildWorld();
            BuildUI();
            BuildMobileLoopScreens();
            ShowCampaignHub();
            RefreshMobileLoopScreens();
            EventBus.Subscribe<BuildingDestroyedEvent>(OnBuildingDestroyed);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<BuildingDestroyedEvent>(OnBuildingDestroyed);
        }

        private void Update()
        {
            if (_resourceStorage != null)
            {
                _resourceStorage.TickProduction(Time.deltaTime);
                RefreshMobileLoopScreens();
            }

            // 수비 진형 구성 중: 유닛 선택·명령 + 건물 배치
            if (_phase == Phase.Prep && _defenseSetupActive)
            {
                _playerUnits.RemoveAll(u => u == null || !u.GetComponent<Unit>().IsAlive);
                _selectedUnits.RemoveAll(u => u == null);
                HandleInput();
                return;
            }

            if (_phase != Phase.Battle) return;

            _elapsed += Time.deltaTime;
            float remaining = BattleTimeLimit - _elapsed;
            int remSec = Mathf.CeilToInt(Mathf.Max(remaining, 0f));
            _mobileBattleHud?.Refresh(
                remSec,
                _defenseMode ? (_playerCastle != null ? _playerCastle.CurrentHp : 0) : (_enemyCastle != null ? _enemyCastle.CurrentHp : 0),
                _earnedGold,
                _earnedValor,
                _defenseMode);

            HandleInput();
            _playerUnits.RemoveAll(u => u == null || !u.GetComponent<Unit>().IsAlive);
            _selectedUnits.RemoveAll(u => u == null);

            // ── 종료 조건 체크 ──────────────────────────────
            if (remaining <= 0f) { EndGame(!_defenseMode, "시간 초과"); return; }
            if (!_defenseMode && _playerUnits.Count == 0) { EndGame(false, "전군 전멸"); return; }
        }

        // ═══════════════════════════════════════════════════════
        //  월드 구성
        // ═══════════════════════════════════════════════════════
        private void BuildWorld()
        {
            SetupCamera();
            SetupLight();
            SetupGround();
            BuildBrightArenaDetails();

            // 1선: 성벽 (x=2) — 고체력 장벽
            MakeWall("Wall_L",  new Vector3(2, 1f,  6));
            MakeWall("Wall_C",  new Vector3(2, 1f,  0));
            MakeWall("Wall_R",  new Vector3(2, 1f, -6));

            // 2선: 망루 (x=5) — 전방 공격 타워
            MakeTower("Tower_F1", new Vector3(5, 1f,  5));
            MakeTower("Tower_F2", new Vector3(5, 1f, -5));

            // 3선: 병영 + 봉화대 (x=9)
            _enemyBarracks.Add(MakeBarracks("Barracks_L", new Vector3(9, 0.6f,  5)));
            _enemyBarracks.Add(MakeBarracks("Barracks_R", new Vector3(9, 0.6f, -5)));
            MakeBuffBuilding("Shrine", new Vector3(9, 0.75f, 0));

            // 4선: 마법사 탑 (x=13)
            MakeMageTower("MageTower_L", new Vector3(13, 1.4f,  4));
            MakeMageTower("MageTower_R", new Vector3(13, 1.4f, -4));

            // 5선: 후방 망루 (x=16)
            MakeTower("Tower_B1", new Vector3(16, 1f,  6));
            MakeTower("Tower_BC", new Vector3(16, 1f,  0));
            MakeTower("Tower_B2", new Vector3(16, 1f, -6));

            // 적 성 (x=21)
            _enemyCastle = MakeBuilding("EnemyCastle", new Vector3(21, 1.5f, 0), 900, false,
                MobileVisualStyle.EnemyRed, new Vector3(4, 3, 4));
            AddToonyDecoration("red_banner", new Vector3(18.5f, 0f, 2.9f), Vector3.one * 0.9f, 180f);
            AddToonyDecoration("red_banner", new Vector3(18.5f, 0f, -2.9f), Vector3.one * 0.9f, 180f);
        }

        private void BuildBrightArenaDetails()
        {
            MakeFlatDetail("MainPath", new Vector3(0f, 0.03f, 0f), new Vector3(3.6f, 0.04f, 18f), MobileVisualStyle.PathStone);
            MakeFlatDetail("CrossPath", new Vector3(9f, 0.04f, 0f), new Vector3(18f, 0.04f, 3.2f), MobileVisualStyle.PathStone);
            MakeFlatDetail("ForestBed_N", new Vector3(0f, 0.02f, 12.4f), new Vector3(56f, 0.03f, 4.6f), MobileVisualStyle.ForestDeep);
            MakeFlatDetail("ForestBed_S", new Vector3(0f, 0.02f, -12.4f), new Vector3(56f, 0.03f, 4.6f), MobileVisualStyle.ForestDeep);
            MakeFlatDetail("OuterGrass_N", new Vector3(0f, 0.025f, 9.7f), new Vector3(58f, 0.03f, 1.4f), MobileVisualStyle.GrassPatch);
            MakeFlatDetail("OuterGrass_S", new Vector3(0f, 0.025f, -9.7f), new Vector3(58f, 0.03f, 1.4f), MobileVisualStyle.GrassPatch);
            MakeFlatDetail("Creek", new Vector3(-12f, 0.035f, -8.8f), new Vector3(13f, 0.035f, 0.75f), MobileVisualStyle.WaterBlue);
            MakeFlatDetail("CreekBank_A", new Vector3(-12f, 0.04f, -8.25f), new Vector3(13.5f, 0.035f, 0.16f), MobileVisualStyle.DirtWarm);
            MakeFlatDetail("CreekBank_B", new Vector3(-12f, 0.04f, -9.35f), new Vector3(13.5f, 0.035f, 0.16f), MobileVisualStyle.DirtWarm);

            for (int i = 0; i < 9; i++)
            {
                float x = -24f + i * 6f;
                MakeTree($"Pine_N_{i}", new Vector3(x, 0f, 10.8f));
                MakeTree($"Pine_S_{i}", new Vector3(x + 2f, 0f, -10.8f));
            }

            for (int i = 0; i < 8; i++)
            {
                float x = -24f + i * 7f;
                MakeForestCluster($"Forest_N_{i}", new Vector3(x, 0f, 12.1f), i);
                MakeForestCluster($"Forest_S_{i}", new Vector3(x + 3.5f, 0f, -12.0f), i + 8);
            }

            for (int i = 0; i < 10; i++)
            {
                float x = -25f + i * 5.5f;
                MakeGrassTuft($"Grass_N_{i}", new Vector3(x, 0f, 8.8f + (i % 3) * 0.35f), 0.9f + (i % 2) * 0.2f);
                MakeGrassTuft($"Grass_S_{i}", new Vector3(x + 1.8f, 0f, -8.8f - (i % 3) * 0.35f), 0.85f + (i % 2) * 0.18f);
            }

            MakeFlowerPatch("Flowers_Left", new Vector3(-22f, 0f, -7.3f), 7);
            MakeFlowerPatch("Flowers_Right", new Vector3(18f, 0f, 7.4f), 9);
            MakeBackgroundRidge("Ridge_Back_N", new Vector3(0f, 0f, 14.6f));
            MakeBackgroundRidge("Ridge_Back_S", new Vector3(0f, 0f, -14.6f));

            MakeRockCluster("Rock_L", new Vector3(-18f, 0f, 8.4f));
            MakeRockCluster("Rock_C", new Vector3(0f, 0f, -9.2f));
            MakeRockCluster("Rock_R", new Vector3(18f, 0f, 8.4f));
        }

        private void MakeWall(string n, Vector3 pos)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = n; go.transform.position = pos;
            go.transform.localScale = new Vector3(0.8f, 2f, 3.5f);
            Paint(go, MobileVisualStyle.StoneWarm);
            AddWallCap(go);
            ApplyBuildingVisual(go, "wall", "Buildings/wall", new Vector3(0f, 1.2f, -0.15f), new Vector2(3.6f, 3.6f), -0.95f, Vector3.one * 1.25f);
            var data = ScriptableObject.CreateInstance<BuildingData>();
            data.buildingName = n; data.maxHp = 600;
            var b = go.AddComponent<Building>();
            b.Initialize(data, isPlayerBuilding: false);
            _allEnemyBuildings.Add(b);
        }

        private void MakeMageTower(string n, Vector3 pos)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = n; go.transform.position = pos;
            go.transform.localScale = new Vector3(1.2f, 1.4f, 1.2f);
            Paint(go, MobileVisualStyle.MageViolet);
            AddMageTowerDecor(go);
            ApplyBuildingVisual(go, "mage_tower", "Buildings/mage_tower", new Vector3(0f, 1.35f, -0.15f), new Vector2(3.4f, 3.4f), -0.7f, Vector3.one * 1.2f);
            var data = ScriptableObject.CreateInstance<BuildingData>();
            data.buildingName = n; data.maxHp = 180;
            var b = go.AddComponent<Building>();
            b.Initialize(data, isPlayerBuilding: false);
            _allEnemyBuildings.Add(b);
            go.AddComponent<TestMageTowerAI>().Setup(false, 14f, 35, 2.5f, 2);
        }

        private void MakeBuffBuilding(string n, Vector3 pos)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = n; go.transform.position = pos;
            go.transform.localScale = new Vector3(1.8f, 1.5f, 1.8f);
            Paint(go, MobileVisualStyle.GoldAccent);
            AddGoldCacheDecor(go);
            ApplyBuildingVisual(go, "elixir_well", "Buildings/elixir_well", new Vector3(0f, 1.05f, -0.15f), new Vector2(3.0f, 3.0f), -0.75f, Vector3.one * 1.1f);
            var data = ScriptableObject.CreateInstance<BuildingData>();
            data.buildingName = n; data.maxHp = 150;
            var b = go.AddComponent<Building>();
            b.Initialize(data, isPlayerBuilding: false);
            _allEnemyBuildings.Add(b);
            go.AddComponent<TestBuffBuildingAI>().Setup(false);
        }

        private void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var g = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = g.AddComponent<Camera>(); g.AddComponent<AudioListener>();
            }
            MobileVisualStyle.ApplyCamera(cam, _defenseMode);
        }

        private void SetupLight()
        {
            var l = FindObjectOfType<Light>();
            if (l == null) { var g = new GameObject("Sun"); l = g.AddComponent<Light>(); l.type = LightType.Directional; }
            MobileVisualStyle.ApplyLight(l);
        }

        private void SetupGround()
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Plane);
            g.name = "Ground"; g.transform.localScale = new Vector3(6, 1, 3);
            Paint(g, MobileVisualStyle.GrassBase);
        }

        private void MakeFlatDetail(string name, Vector3 position, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            Paint(go, color);
            RemoveCollider(go);
        }

        private void MakeTree(string name, Vector3 position)
        {
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = name;
            trunk.transform.position = position + new Vector3(0f, 0.45f, 0f);
            trunk.transform.localScale = new Vector3(0.28f, 0.45f, 0.28f);
            Paint(trunk, MobileVisualStyle.WoodWarm);
            RemoveCollider(trunk);

            var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = name + "_Crown";
            crown.transform.position = position + new Vector3(0f, 1.15f, 0f);
            crown.transform.localScale = new Vector3(1.0f, 0.9f, 1.0f);
            Paint(crown, MobileVisualStyle.GrassDark);
            RemoveCollider(crown);
        }

        private void MakeForestCluster(string name, Vector3 position, int seed)
        {
            MakeTree(name + "_TreeA", position + new Vector3(-0.75f, 0f, 0.2f));
            MakeTree(name + "_TreeB", position + new Vector3(0.55f, 0f, -0.35f));
            MakeBush(name + "_BushA", position + new Vector3(1.35f, 0f, 0.45f), 0.8f);
            MakeBush(name + "_BushB", position + new Vector3(-1.35f, 0f, -0.35f), 0.65f);
            if (seed % 2 == 0) MakeRockCluster(name + "_Rocks", position + new Vector3(0.3f, 0f, 1.0f));
        }

        private void MakeBush(string name, Vector3 position, float scale)
        {
            var bush = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bush.name = name;
            bush.transform.position = position + new Vector3(0f, 0.28f * scale, 0f);
            bush.transform.localScale = new Vector3(1.25f * scale, 0.55f * scale, 0.85f * scale);
            Paint(bush, MobileVisualStyle.GrassLight);
            RemoveCollider(bush);
        }

        private void MakeGrassTuft(string name, Vector3 position, float scale)
        {
            for (int i = 0; i < 4; i++)
            {
                var blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
                blade.name = $"{name}_{i}";
                blade.transform.position = position + new Vector3((i - 1.5f) * 0.18f * scale, 0.16f * scale, (i % 2 == 0 ? 0.1f : -0.1f) * scale);
                blade.transform.localScale = new Vector3(0.08f * scale, 0.32f * scale, 0.08f * scale);
                blade.transform.rotation = Quaternion.Euler(0f, i * 28f, i % 2 == 0 ? 10f : -10f);
                Paint(blade, i % 2 == 0 ? MobileVisualStyle.GrassLight : MobileVisualStyle.GrassPatch);
                RemoveCollider(blade);
            }
        }

        private void MakeFlowerPatch(string name, Vector3 position, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var flower = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                flower.name = $"{name}_{i}";
                flower.transform.position = position + new Vector3((i % 4) * 0.48f, 0.18f, (i / 4) * 0.45f);
                flower.transform.localScale = new Vector3(0.18f, 0.12f, 0.18f);
                Paint(flower, i % 2 == 0 ? MobileVisualStyle.FlowerPink : MobileVisualStyle.FlowerYellow);
                RemoveCollider(flower);
            }
        }

        private void MakeBackgroundRidge(string name, Vector3 position)
        {
            for (int i = 0; i < 7; i++)
            {
                var ridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ridge.name = $"{name}_{i}";
                ridge.transform.position = position + new Vector3(-24f + i * 8f, 0.22f, 0f);
                ridge.transform.localScale = new Vector3(6f, 0.42f + (i % 3) * 0.12f, 0.7f);
                Paint(ridge, MobileVisualStyle.GrassDark);
                RemoveCollider(ridge);
            }
        }

        private void MakeRockCluster(string name, Vector3 position)
        {
            for (int i = 0; i < 3; i++)
            {
                var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name = $"{name}_{i}";
                rock.transform.position = position + new Vector3(i * 0.55f, 0.2f, (i % 2 == 0 ? 0.25f : -0.25f));
                rock.transform.localScale = new Vector3(0.75f - i * 0.12f, 0.38f, 0.55f);
                Paint(rock, i == 1 ? MobileVisualStyle.StoneShadow : MobileVisualStyle.StoneWarm);
                RemoveCollider(rock);
            }
        }

        private void AddBuildingDecor(GameObject root, Color roofColor, bool large)
        {
            float roofY = 0.58f;
            float roofScale = large ? 0.82f : 0.74f;
            AddDecorBlock(root, "Roof", PrimitiveType.Cube, new Vector3(0f, roofY, 0f), new Vector3(roofScale, 0.18f, roofScale), roofColor);
            AddDecorBlock(root, "Trim", PrimitiveType.Cube, new Vector3(0f, 0.18f, 0f), new Vector3(1.08f, 0.08f, 1.08f), MobileVisualStyle.GoldAccent);
            AddDecorBlock(root, "Door", PrimitiveType.Cube, new Vector3(0f, -0.12f, -0.51f), new Vector3(0.28f, 0.42f, 0.04f), MobileVisualStyle.WoodWarm);

            if (large)
            {
                AddDecorBlock(root, "KeepTop", PrimitiveType.Cube, new Vector3(0f, 0.78f, 0f), new Vector3(0.42f, 0.2f, 0.42f), roofColor);
                AddDecorBlock(root, "Banner", PrimitiveType.Cube, new Vector3(0f, 0.42f, -0.56f), new Vector3(0.16f, 0.52f, 0.04f), roofColor);
            }
        }

        private void AddTowerDecor(GameObject root, Color roofColor)
        {
            AddDecorBlock(root, "TowerRoof", PrimitiveType.Cube, new Vector3(0f, 0.58f, 0f), new Vector3(0.92f, 0.18f, 0.92f), roofColor);
            AddDecorBlock(root, "Torch", PrimitiveType.Sphere, new Vector3(0f, 0.82f, -0.28f), new Vector3(0.18f, 0.18f, 0.18f), MobileVisualStyle.TorchOrange);
            AddPointGlow(root.transform, new Vector3(0f, 0.82f, -0.28f), MobileVisualStyle.TorchOrange, 0.65f, 2.2f);
        }

        private void AddMageTowerDecor(GameObject root)
        {
            AddDecorBlock(root, "Crystal", PrimitiveType.Sphere, new Vector3(0f, 0.72f, 0f), new Vector3(0.35f, 0.5f, 0.35f), MobileVisualStyle.MageViolet);
            AddPointGlow(root.transform, new Vector3(0f, 0.75f, 0f), MobileVisualStyle.MageViolet, 0.75f, 3f);
        }

        private void AddGoldCacheDecor(GameObject root)
        {
            AddDecorBlock(root, "GoldPile", PrimitiveType.Sphere, new Vector3(0f, 0.55f, 0f), new Vector3(0.65f, 0.25f, 0.65f), MobileVisualStyle.GoldAccent);
            AddDecorBlock(root, "WoodBase", PrimitiveType.Cube, new Vector3(0f, -0.2f, 0f), new Vector3(1.1f, 0.12f, 1.1f), MobileVisualStyle.WoodWarm);
        }

        private void AddWallCap(GameObject root)
        {
            AddDecorBlock(root, "WallCap", PrimitiveType.Cube, new Vector3(0f, 0.56f, 0f), new Vector3(1.14f, 0.16f, 1.05f), MobileVisualStyle.StoneShadow);
        }

        private void ApplyGeneratedFacade(GameObject root, string artKey, Vector3 localPosition, Vector2 worldSize)
        {
            var sprite = GeneratedArtLibrary.LoadSprite(artKey, 160f);
            if (sprite == null) return;

            foreach (var meshRenderer in root.GetComponentsInChildren<MeshRenderer>())
                meshRenderer.enabled = false;

            var go = new GameObject("GeneratedFacade");
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = new Vector3(worldSize.x, worldSize.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 10;
            go.AddComponent<GeneratedArtBillboard>();
        }

        private void ApplyToonyUnitVisual(GameObject root, UnitDef def)
        {
            var prefab = ToonyRtsVisualLibrary.LoadUnit(def.assetName);
            var visual = ToonyRtsVisualApplier.Attach(root, prefab, new Vector3(0f, -0.48f, 0f), Vector3.one * 0.88f, Quaternion.identity);
            if (visual != null)
                ToonyRtsVisualApplier.HideRootRenderers(root);
        }

        private void ApplyBuildingVisual(GameObject root, string key, string fallbackArtKey, Vector3 fallbackLocalPosition, Vector2 fallbackWorldSize, float groundOffsetY, Vector3 worldScale)
        {
            if (ApplyToonyBuildingVisual(root, key, groundOffsetY, worldScale, fallbackWorldSize))
                return;

            ApplyGeneratedFacade(root, fallbackArtKey, fallbackLocalPosition, fallbackWorldSize);
        }

        private bool ApplyToonyBuildingVisual(GameObject root, string key, float groundOffsetY, Vector3 worldScale, Vector2 targetFootprint)
        {
            var prefab = ToonyRtsVisualLibrary.LoadBuilding(key);
            var visual = ToonyRtsVisualApplier.Attach(root, prefab, new Vector3(0f, groundOffsetY, 0f), worldScale, Quaternion.identity);
            if (visual == null) return false;

            ToonyRtsVisualApplier.FitFootprintToWorldSize(visual, targetFootprint, 0.45f, 3.5f);
            ToonyRtsVisualApplier.AlignBottomToWorldY(visual, root.transform.position.y + groundOffsetY);
            ToonyRtsVisualApplier.HideRootRenderers(root);
            return true;
        }

        private void AddToonyDecoration(string key, Vector3 position, Vector3 worldScale, float yaw)
        {
            var prefab = ToonyRtsVisualLibrary.LoadDecoration(key);
            if (prefab == null) return;

            var root = new GameObject($"Toony_{key}");
            root.transform.position = position;
            ToonyRtsVisualApplier.Attach(root, prefab, Vector3.zero, worldScale, Quaternion.Euler(0f, yaw, 0f));
        }

        private GameObject AddDecorBlock(GameObject root, string name, PrimitiveType primitive, Vector3 localPosition, Vector3 localScale, Color color)
        {
            var go = GameObject.CreatePrimitive(primitive);
            go.name = name;
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            Paint(go, color);
            RemoveCollider(go);
            return go;
        }

        private void AddPointGlow(Transform parent, Vector3 localPosition, Color color, float intensity, float range)
        {
            var go = new GameObject("Glow");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
        }

        private static void RemoveCollider(GameObject go)
        {
            var collider = go.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        private Building MakeBuilding(string n, Vector3 pos, int hp,
            bool isPlayer, Color col, Vector3? scale = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = n; go.transform.position = pos;
            go.transform.localScale = scale ?? Vector3.one;
            Paint(go, col);
            AddBuildingDecor(go, isPlayer ? MobileVisualStyle.FriendlyBlue : MobileVisualStyle.EnemyRed, hp >= 800);
            ApplyBuildingVisual(
                go,
                hp >= 800 ? (isPlayer ? "player_castle" : "enemy_castle") : "barracks",
                hp >= 800 ? (isPlayer ? "Buildings/player_castle" : "Buildings/enemy_castle") : "Buildings/barracks",
                new Vector3(0f, hp >= 800 ? 1.75f : 1.0f, -0.2f),
                hp >= 800 ? new Vector2(5.4f, 5.4f) : new Vector2(3.4f, 3.4f),
                -(scale ?? Vector3.one).y * 0.5f,
                hp >= 800 ? Vector3.one * 1.8f : Vector3.one * 1.25f);
            var data = ScriptableObject.CreateInstance<BuildingData>();
            data.buildingName = n; data.maxHp = hp;
            var b = go.AddComponent<Building>();
            b.Initialize(data, isPlayer);
            if (!isPlayer) _allEnemyBuildings.Add(b);
            return b;
        }

        private Building MakeBarracks(string n, Vector3 pos)
        {
            return MakeBuilding(n, pos, 300, false,
                MobileVisualStyle.EnemyRed, new Vector3(2.5f, 1.2f, 2.5f));
        }

        private void MakeTower(string n, Vector3 pos)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = n; go.transform.position = pos;
            go.transform.localScale = new Vector3(1.5f, 2f, 1.5f);
            Paint(go, MobileVisualStyle.EnemyRed);
            AddTowerDecor(go, MobileVisualStyle.EnemyRed);
            ApplyBuildingVisual(go, "tower", "Buildings/tower", new Vector3(0f, 1.35f, -0.15f), new Vector2(3.0f, 3.0f), -1f, Vector3.one * 1.2f);
            var data = ScriptableObject.CreateInstance<BuildingData>();
            data.buildingName = n; data.maxHp = 220;
            var tb = go.AddComponent<Building>();
            tb.Initialize(data, isPlayerBuilding: false);
            _allEnemyBuildings.Add(tb);
            go.AddComponent<TestTowerAI>().Setup(false, 9f, 18, 1.2f);
        }

        // ═══════════════════════════════════════════════════════
        //  모드 전환
        // ═══════════════════════════════════════════════════════
        private void ToggleMode()
        {
            _defenseMode = !_defenseMode;
            if (_modeToggleLbl != null)
                _modeToggleLbl.text = _defenseMode ? "수비 모드 🛡" : "공격 모드 ▶";
            _modeToggleBtn.GetComponent<Image>().color = _defenseMode
                ? new Color(0.4f, 0.15f, 0.15f)
                : new Color(0.15f, 0.4f, 0.15f);
            ApplyModePrepVisibility();
        }

        /// <summary>공격/수비 모드에 따라 준비 화면 섹션 가시성을 조정합니다.</summary>
        private void ApplyModePrepVisibility()
        {
            // 공격 모드: 마법 섹션·출전 버튼 / 수비 모드: 진형 구성 시작 버튼
            if (_spellSectionRoot != null)  _spellSectionRoot.SetActive(!_defenseMode);
            if (_rightPanel != null)        _rightPanel.SetActive(false); // 수비 특수건물은 진형 구성 HUD에 표시
            if (_startBattleBtn != null)    _startBattleBtn.gameObject.SetActive(!_defenseMode);
            if (_enterSetupBtn != null)     _enterSetupBtn.gameObject.SetActive(_defenseMode);
        }

        // ═══════════════════════════════════════════════════════
        //  페이즈 전환
        // ═══════════════════════════════════════════════════════
        private void EnterBattle()
        {
            bool metricsAlreadyInBattle = _phase == Phase.Battle;
            if (!metricsAlreadyInBattle) CaptureBattleResourceSnapshots();
            _raidScoutActive = _raidScoutAssigned && CanAssignRaidScout();
            _raidScoutAssigned = false;
            if (_raidScoutActive) _roster[RaidScoutIndex]--;
            int total = 0;
            foreach (var c in _roster) total += c;
            // 공격 모드는 유닛 필요, 수비 모드는 타워만으로도 가능
            if (total == 0 && !_defenseMode)
            {
                _roster[0] = 3;
                total = 3;
                UpdateRosterText();
                RefreshMobileLoopScreens();
            }

            _prepPanel.SetActive(false);
            if (_dsHud != null) _dsHud.SetActive(false);
            _campaignHubScreen?.SetVisible(false);
            _baseManagementScreen?.SetVisible(false);
            _attackPrepScreen?.SetVisible(false);
            _mobileBattleHud?.SetVisible(true);
            _battleHud.SetActive(true);
            _upgradePanel.SetActive(false);
            ShowBattleTray(_unitTypeBar);
            _phase = Phase.Battle;
            MedievalRTS.UI.NpcAdvisor.Record("launch");
            if(!metricsAlreadyInBattle) _metricsRunId=_metrics?.StartRun(GameMetrics.Params("mode_id",_defenseMode?"defense":"attack",
                "scout_assigned",_raidScoutActive,"unit_count",total));
            BuildingEffectSystem.TreasuryAlive = BuildingEffectSystem.GetLevel(SpecialBuildingType.Treasury) > 0;
            RefreshSpellBattleBtns();

            if (_defenseMode)
            {
                if (_defenseSetupActive)
                {
                    // 진형 구성에서 전환 — 건물·유닛 이미 배치됨
                    BuildUnitTypeButtons();
                    SetInfo("전투 시작! 적이 오른쪽에서 공격합니다.");
                }
                else
                {
                    // 준비 패널에서 바로 시작 (폴백)
                    BuildDefenseBase();
                    DeployDefenseArmy();
                }
                StartCoroutine(DefenseEnemyWaveRoutine());
            }
            else
            {
                EnsureFogVisualLayer();
                DeployArmy();
                if (_raidScoutActive) SetInfo("Scout intel active: enemy approach revealed for 12 seconds.");
                StartCoroutine(SpawnInitialEnemyForce());
                StartCoroutine(FogOfWarRoutine());
            }
        }

        // ═══════════════════════════════════════════════════════
        //  병력 도열
        // ═══════════════════════════════════════════════════════
        private void DeployArmy()
        {
            // 4열 종대로 좌측 배치
            int col = 0, row = 0;
            for (int i = 0; i < Defs.Length; i++)
            {
                for (int k = 0; k < _roster[i]; k++)
                {
                    // x: -14부터 뒤로, z: 중앙 기준 좌우
                    float x = -14f - col * 2.2f;
                    float z = (row - 1) * 2.4f;
                    var ai = SpawnUnit(i, true, new Vector3(x, 0, z));
                    ai.SetAwaitingOrders();
                    _playerUnits.Add(ai);
                    if (++row >= 3) { row = 0; col++; }
                }
            }
            BuildUnitTypeButtons();
            SetInfo("병력이 도열했습니다 — 드래그·클릭으로 선택 후 우클릭 또는 방향 버튼");
        }

        // ═══════════════════════════════════════════════════════
        //  유닛 스폰
        // ═══════════════════════════════════════════════════════
        private TestSimpleUnitAI SpawnUnit(int idx, bool isPlayer, Vector3 pos)
        {
            var def = Defs[idx];
            var prefab = FindUnitPrefab(def.assetName);
            GameObject go;
            if (prefab != null)
            {
                // NavMeshAgent OnEnable 방지: 비활성 상태로 복사 → 컴포넌트 제거 → 활성화
                bool wasActive = prefab.activeSelf;
                prefab.SetActive(false);
                go = Instantiate(prefab);
                prefab.SetActive(wasActive);
                go.transform.position = pos + Vector3.up * 0.5f;
                var mainAI = go.GetComponent<Units.UnitAI>();
                if (mainAI != null) DestroyImmediate(mainAI);
                var nav = go.GetComponent<UnityEngine.AI.NavMeshAgent>();
                if (nav != null) DestroyImmediate(nav);
                go.SetActive(true);
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                go.transform.position = pos + new Vector3(
                    Random.Range(-0.2f, 0.2f), 0.5f, Random.Range(-0.2f, 0.2f));
                go.transform.localScale = Vector3.one * 0.8f;
                Paint(go, def.color);
            }
            go.name = $"{(isPlayer ? "P" : "E")}_{def.name}";
            ApplyToonyUnitVisual(go, def);

            // 공격 모드 적 유닛: FOW 적용 전까지 숨겨서 깜박임 방지
            // 수비 모드: FOW 없음 → 적 유닛 즉시 표시
            if (!isPlayer && !_defenseMode)
            {
                foreach (var rnd in go.GetComponentsInChildren<Renderer>()) rnd.enabled = false;
                foreach (var col in go.GetComponentsInChildren<Collider>())  col.enabled = false;
            }

            var unit = go.GetComponent<Unit>() ?? go.AddComponent<Unit>();
            var data = ScriptableObject.CreateInstance<UnitData>();
            data.unitName = def.name;
            if (isPlayer)
            {
                float sm = BuildingEffectSystem.GetUnitStatMultiplier();
                data.maxHp  = Mathf.RoundToInt(def.hp  * sm);
                data.damage = Mathf.RoundToInt(def.dmg  * _dmgMult * sm);
            }
            else
            {
                data.maxHp  = def.hp;
                data.damage = def.dmg;
            }
            unit.Initialize(data, isPlayerUnit: isPlayer);

            var ai = go.GetComponent<TestSimpleUnitAI>() ?? go.AddComponent<TestSimpleUnitAI>();
            ai.Setup(def.speed, def.atkRange, def.cooldown, def.threat, def.bldgMult);
            return ai;
        }

        private static GameObject FindUnitPrefab(string assetName)
        {
#if UNITY_EDITOR
            var ud = UnityEditor.AssetDatabase.LoadAssetAtPath<UnitData>(
                $"Assets/_Game/ScriptableObjects/Units/{assetName}.asset");
            if (ud != null && ud.prefab != null) return ud.prefab;
            foreach (var guid in UnityEditor.AssetDatabase.FindAssets($"t:Prefab {assetName}", new[] { "Assets" }))
            {
                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                if (string.Equals(System.IO.Path.GetFileNameWithoutExtension(path),
                    assetName, System.StringComparison.OrdinalIgnoreCase))
                    return UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
            }
#endif
            return null;
        }

        // ═══════════════════════════════════════════════════════
        //  공격 모드 — 초기 적 배치 (수비측은 재생산 없음)
        // ═══════════════════════════════════════════════════════
        private IEnumerator SpawnInitialEnemyForce()
        {
            yield return new WaitForSeconds(2f);
            // 1선 수비 유닛 (기사 + 궁수)
            var line1 = new[] {
                new Vector3(4,0,4), new Vector3(4,0,0), new Vector3(4,0,-4),
                new Vector3(5,0,7), new Vector3(5,0,-7),
            };
            foreach (var p in line1)
            {
                SpawnUnit(Random.Range(0, 2), false, p);
                yield return new WaitForSeconds(0.2f);
            }
            yield return new WaitForSeconds(1f);
            // 2선: 마법사 + 정찰병
            var line2 = new[] {
                new Vector3(8,0,5), new Vector3(8,0,0), new Vector3(8,0,-5),
            };
            foreach (var p in line2)
            {
                SpawnUnit(Random.Range(1, 4), false, p);
                yield return new WaitForSeconds(0.25f);
            }
            // 3선 (성 근처): 강한 유닛
            yield return new WaitForSeconds(2f);
            var line3 = new[] {
                new Vector3(17,0,4), new Vector3(17,0,-4),
                new Vector3(19,0,0),
            };
            foreach (var p in line3)
            {
                SpawnUnit(Random.Range(3, Defs.Length), false, p);
                yield return new WaitForSeconds(0.25f);
            }
        }

        // ═══════════════════════════════════════════════════════
        //  수비 모드 — 기지 구축 + 성벽 생성
        // ═══════════════════════════════════════════════════════
        private void BuildDefenseBase()
        {
            // 플레이어 성 (왼쪽 끝)
            _playerCastle = MakePlayerBuilding("PlayerCastle", new Vector3(-21, 1.5f, 0), 900,
                MobileVisualStyle.FriendlyBlue, new Vector3(4, 3, 4));
            AddToonyDecoration("blue_banner", new Vector3(-18.5f, 0f, 2.9f), Vector3.one * 0.9f, 0f);
            AddToonyDecoration("blue_banner", new Vector3(-18.5f, 0f, -2.9f), Vector3.one * 0.9f, 0f);

            // 플레이어 타워 (성 앞)
            MakePlayerTower("PTower_L",  new Vector3(-16, 1f,  6));
            MakePlayerTower("PTower_C",  new Vector3(-16, 1f,  0));
            MakePlayerTower("PTower_R",  new Vector3(-16, 1f, -6));
            MakePlayerTower("PTower_F1", new Vector3(-13, 1f,  4));
            MakePlayerTower("PTower_F2", new Vector3(-13, 1f, -4));

            // 자동 성벽 생성 (x=-10 라인, z=-8~8)
            GenerateAutoWall(-10f, -8f, 8f);

            // 적 방향 (오른쪽) 표시용 표지
            SetInfo("수비 준비 완료 — 적이 오른쪽에서 공격합니다! 방향 버튼으로 병력 배치");
        }

        private Building MakePlayerBuilding(string n, Vector3 pos, int hp, Color col, Vector3? scale = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = n; go.transform.position = pos;
            go.transform.localScale = scale ?? Vector3.one;
            Paint(go, col);
            AddBuildingDecor(go, MobileVisualStyle.FriendlyBlue, hp >= 800);
            ApplyBuildingVisual(
                go,
                hp >= 800 ? "player_castle" : "barracks",
                hp >= 800 ? "Buildings/player_castle" : "Buildings/barracks",
                new Vector3(0f, hp >= 800 ? 1.75f : 1.0f, -0.2f),
                hp >= 800 ? new Vector2(5.4f, 5.4f) : new Vector2(3.4f, 3.4f),
                -(scale ?? Vector3.one).y * 0.5f,
                hp >= 800 ? Vector3.one * 1.8f : Vector3.one * 1.25f);
            var data = ScriptableObject.CreateInstance<BuildingData>();
            data.buildingName = n; data.maxHp = hp;
            var b = go.AddComponent<Building>();
            b.Initialize(data, isPlayerBuilding: true);
            _allPlayerBuildings.Add(b);
            return b;
        }

        private void MakePlayerTower(string n, Vector3 pos)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = n; go.transform.position = pos;
            go.transform.localScale = new Vector3(1.5f, 2f, 1.5f);
            Paint(go, MobileVisualStyle.FriendlyBlue);
            AddTowerDecor(go, MobileVisualStyle.FriendlyBlue);
            ApplyBuildingVisual(go, "tower", "Buildings/tower", new Vector3(0f, 1.35f, -0.15f), new Vector2(3.0f, 3.0f), -1f, Vector3.one * 1.2f);
            var data = ScriptableObject.CreateInstance<BuildingData>();
            data.buildingName = n; data.maxHp = 220;
            var b = go.AddComponent<Building>();
            b.Initialize(data, isPlayerBuilding: true);
            _allPlayerBuildings.Add(b);
            // 타워 AI (아군이므로 isPlayerSide=true → 적 유닛 공격)
            go.AddComponent<TestTowerAI>().Setup(true, 9f, 18, 1.2f);
        }

        private void GenerateAutoWall(float wallX, float zMin, float zMax)
        {
            _wallSegments.Clear();
            float segH = 2f; // 각 성벽 세그먼트 높이
            float segW = 0.8f;
            int count = Mathf.RoundToInt((zMax - zMin) / 2.5f) + 1;
            for (int i = 0; i < count; i++)
            {
                float z = Mathf.Lerp(zMin, zMax, (float)i / (count - 1));
                bool isGate = (i == _gateIndex);
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = $"Wall_{i}";
                go.transform.position = new Vector3(wallX, segH * 0.5f, z);
                go.transform.localScale = new Vector3(segW, segH, 2.3f);
                Paint(go, isGate ? MobileVisualStyle.GoldAccent : MobileVisualStyle.StoneWarm);
                AddWallCap(go);
                ApplyBuildingVisual(go, "wall", "Buildings/wall", new Vector3(0f, 1.2f, -0.15f), new Vector2(3.0f, 3.0f), -1f, Vector3.one * 1.15f);
                // 문(gate)은 통과 가능 (콜라이더 없앰)
                if (isGate) { Destroy(go.GetComponent<Collider>()); }
                _wallSegments.Add(go);

                // 문 클릭 이벤트용 태그 (BuildingData 없이 단순 오브젝트)
                if (isGate) go.name = "Gate";
            }
        }

        private void MoveGate(int newIdx)
        {
            if (newIdx < 0 || newIdx >= _wallSegments.Count) return;
            // 기존 문 → 일반 성벽으로 복원
            var old = _wallSegments[_gateIndex];
            if (old != null)
            {
                Paint(old, MobileVisualStyle.StoneWarm);
                if (old.GetComponent<Collider>() == null) old.AddComponent<BoxCollider>();
                old.name = $"Wall_{_gateIndex}";
            }
            _gateIndex = newIdx;
            var gateGo = _wallSegments[_gateIndex];
            if (gateGo != null)
            {
                Paint(gateGo, MobileVisualStyle.GoldAccent);
                Destroy(gateGo.GetComponent<Collider>());
                gateGo.name = "Gate";
            }
        }

        private void DeployDefenseArmy()
        {
            // 성벽 안쪽(서쪽)에 4열 배치
            int col = 0, row = 0;
            for (int i = 0; i < Defs.Length; i++)
            {
                for (int k = 0; k < _roster[i]; k++)
                {
                    float x = -12f - col * 2.2f;
                    float z = (row - 1) * 2.4f;
                    var ai = SpawnUnit(i, true, new Vector3(x, 0, z));
                    ai.SetAwaitingOrders();
                    _playerUnits.Add(ai);
                    if (++row >= 3) { row = 0; col++; }
                }
            }
            BuildUnitTypeButtons();
        }

        private IEnumerator DefenseEnemyWaveRoutine()
        {
            int wave = 0;
            var waveSpawnX = new[] { 20f, 18f, 16f };
            while (_phase == Phase.Battle)
            {
                yield return new WaitForSeconds(wave == 0 ? 5f : 25f);
                if (_phase != Phase.Battle) yield break;
                wave++;
                int unitCount = 3 + wave * 2;
                int maxUnitIdx = Mathf.Min(wave, Defs.Length - 1);
                ShowResourcePopup(new Vector3(0, 3, 0), $"제{wave}파 공격!");
                SetInfo($"제{wave}파 적이 공격합니다!");
                for (int i = 0; i < unitCount; i++)
                {
                    float z = Random.Range(-7f, 7f);
                    float x = waveSpawnX[Random.Range(0, waveSpawnX.Length)];
                    SpawnUnit(Random.Range(0, maxUnitIdx + 1), false, new Vector3(x, 0, z));
                    yield return new WaitForSeconds(0.4f);
                }
                if (wave >= 5)
                {
                    // 마지막 파 처리 후 일정 시간 대기 → 승리
                    yield return new WaitForSeconds(22f);
                    if (_phase == Phase.Battle) EndGame(true, "전 파 격퇴!");
                    yield break;
                }
            }
        }

        // ═══════════════════════════════════════════════════════
        //  시야 시스템 (FOW)
        // ═══════════════════════════════════════════════════════
        private IEnumerator FogOfWarRoutine()
        {
            var wait = new WaitForSeconds(0.12f);
            while (_phase == Phase.Battle)
            {
                yield return wait;
                var sources = new List<(Vector3 p, float r)>();
                if (_raidScoutActive && _elapsed < RaidScoutDuration)
                    sources.Add((new Vector3(9f, 0f, 0f), 10f));
                foreach (var ai in _playerUnits)
                {
                    if (ai == null) continue;
                    var u = ai.GetComponent<Unit>();
                    if (u != null && u.IsAlive) sources.Add((ai.transform.position, 10f));
                }
                // 시야 도달 셀 기록 — 마법 사용 가능 구역 누적
                foreach (var (p, r) in sources) MarkRevealed(p, r);
                ApplyFog("EnemyUnit", sources, 10f);
                ApplyFogBuildings(sources, 14f);
                UpdateFogVisualLayer(sources);
            }
        }

        // Visual layer: unexplored cells are dark, explored cells stay lightly misted.
        private void EnsureFogVisualLayer()
        {
            if (_defenseMode) return;
            if (_fowVisualRoot != null)
            {
                SetFogVisualLayerVisible(true);
                return;
            }

            _fowVisualRoot = new GameObject("FogOfWarVisualLayer");
            _fowVisualMaterial = CreateFogVisualMaterial();
            _fowVisualCells.Clear();

            int minCellX = Mathf.FloorToInt(FowMinX / FowCellSize);
            int maxCellX = Mathf.CeilToInt(FowMaxX / FowCellSize);
            int minCellZ = Mathf.FloorToInt(FowMinZ / FowCellSize);
            int maxCellZ = Mathf.CeilToInt(FowMaxZ / FowCellSize);

            for (int x = minCellX; x <= maxCellX; x++)
            for (int z = minCellZ; z <= maxCellZ; z++)
            {
                var tile = GameObject.CreatePrimitive(PrimitiveType.Quad);
                tile.name = $"FogCell_{x}_{z}";
                tile.transform.SetParent(_fowVisualRoot.transform, false);
                tile.transform.position = new Vector3(x * FowCellSize, 0.13f, z * FowCellSize);
                tile.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                tile.transform.localScale = Vector3.one * (FowCellSize * 1.08f);
                RemoveCollider(tile);

                var renderer = tile.GetComponent<Renderer>();
                renderer.sharedMaterial = _fowVisualMaterial;
                renderer.sortingOrder = 20;
                _fowVisualCells.Add(new FowVisualCell
                {
                    cell = new Vector2Int(x, z),
                    worldCenter = tile.transform.position,
                    renderer = renderer
                });
            }
        }

        private Material CreateFogVisualMaterial()
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit")
                      ?? Shader.Find("Unlit/Transparent")
                      ?? Shader.Find("Sprites/Default")
                      ?? Shader.Find("Standard");
            var mat = new Material(shader);
            mat.name = "FOW_DarkMist";
            mat.renderQueue = 3000;
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.color = new Color(0.02f, 0.035f, 0.055f, 0.7f);
            return mat;
        }

        private void SetFogVisualLayerVisible(bool visible)
        {
            if (_fowVisualRoot != null)
                _fowVisualRoot.SetActive(visible && !_defenseMode);
        }

        private void UpdateFogVisualLayer(List<(Vector3 p, float r)> sources)
        {
            if (_fowVisualRoot == null) return;
            SetFogVisualLayerVisible(true);

            foreach (var cell in _fowVisualCells)
            {
                if (cell.renderer == null) continue;

                bool currentlyVisible = IsWithinAnySightSource(cell.worldCenter, sources, 0.6f);
                bool explored = _revealedCells.Contains(cell.cell);
                if (currentlyVisible)
                {
                    cell.renderer.enabled = false;
                    continue;
                }

                cell.renderer.enabled = true;
                cell.renderer.material.color = explored
                    ? new Color(0.04f, 0.055f, 0.07f, 0.36f)
                    : new Color(0.01f, 0.018f, 0.032f, 0.72f);
            }
        }

        private bool IsWithinAnySightSource(Vector3 point, List<(Vector3 p, float r)> sources, float feather)
        {
            foreach (var (p, r) in sources)
            {
                float radius = r + feather;
                Vector2 delta = new Vector2(point.x - p.x, point.z - p.z);
                if (delta.sqrMagnitude <= radius * radius)
                    return true;
            }

            return false;
        }

        // 건물: 한 번 본 것은 영구 표시
        private void ApplyFogBuildings(List<(Vector3 p, float r)> sources, float sightRadius)
        {
            foreach (var go in GameObject.FindGameObjectsWithTag("EnemyBuilding"))
            {
                if (go == null) continue;
                if (_revealedBuildings.Contains(go))
                {
                    // 이미 발견된 건물 — 항상 표시
                    foreach (var rnd in go.GetComponentsInChildren<Renderer>()) rnd.enabled = true;
                    foreach (var col in go.GetComponentsInChildren<Collider>())  col.enabled = true;
                    continue;
                }
                bool vis = false;
                foreach (var (p, r) in sources)
                    if (Vector3.Distance(go.transform.position, p) <= sightRadius) { vis = true; break; }
                if (vis) _revealedBuildings.Add(go); // 첫 발견 시 등록
                foreach (var rnd in go.GetComponentsInChildren<Renderer>()) rnd.enabled = vis;
                foreach (var col in go.GetComponentsInChildren<Collider>())  col.enabled = vis;
            }
        }

        private static void ApplyFog(string tag, List<(Vector3 p, float r)> sources, float sightRadius)
        {
            foreach (var go in GameObject.FindGameObjectsWithTag(tag))
            {
                if (go == null) continue;
                bool vis = false;
                foreach (var (p, r) in sources)
                    if (Vector3.Distance(go.transform.position, p) <= sightRadius) { vis = true; break; }
                foreach (var rnd in go.GetComponentsInChildren<Renderer>())
                    rnd.enabled = vis;
                // 콜라이더도 비활성화해서 시야 밖 건물 클릭 방지
                foreach (var col in go.GetComponentsInChildren<Collider>())
                    col.enabled = vis;
            }
        }

        // ═══════════════════════════════════════════════════════
        //  전투 입력 처리
        // ═══════════════════════════════════════════════════════
        private void HandleInput()
        {
            bool lmbDown = Input.GetMouseButtonDown(0);
            bool lmbHeld = Input.GetMouseButton(0);
            bool lmbUp   = Input.GetMouseButtonUp(0);
            bool rmb     = Input.GetMouseButtonDown(1);

            bool overUI = MedievalRTS.UI.NpcAdvisor.PointerOverGuide || (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject());

            // ── 수비 진형 구성: 건물 배치 선택 취소 (우클릭) ──────────
            if (_defenseSetupActive && _selectedPlaceBldg >= 0 && rmb)
            {
                _selectedPlaceBldg = -1;
                for (int i = 0; i < _dsPalBtns.Length; i++)
                    if (_dsPalBtns[i] != null)
                        _dsPalBtns[i].GetComponent<Image>().color = new Color(0.15f, 0.25f, 0.4f);
                SetDsStatus("선택 해제 — 건물을 선택하거나 유닛을 생산하세요");
                return;
            }

            // ── 수비 진형 구성: 지면 클릭 → 건물 배치 ────────────────
            if (_defenseSetupActive && _selectedPlaceBldg >= 0 && lmbDown && !overUI)
            {
                var pr = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(pr, out RaycastHit ph, 200f))
                {
                    // 성벽 칸 클릭 시 문 이동으로 처리
                    int wi = _wallSegments.IndexOf(ph.collider.gameObject);
                    if (wi >= 0) { MoveGate(wi); SetDsStatus($"문 위치 변경 → 칸 {wi}"); return; }

                    Vector3 pos = ph.point;
                    if (pos.x > -10.5f)
                        SetDsStatus("성벽 안쪽에만 배치 가능합니다");
                    else if (pos.x < -24f)
                        SetDsStatus("배치 가능 범위를 벗어났습니다");
                    else
                    {
                        int cost = _placeDefs[_selectedPlaceBldg].cost;
                        if (_gold < cost)
                            SetDsStatus($"골드 부족 (필요: {cost}G)");
                        else
                        {
                            _gold -= cost;
                            if (_selectedPlaceBldg == 0) PlacePlayerTower(pos);
                            else                          PlacePlayerWall(pos);
                            RefreshDsGold();
                            RefreshDsUnitBtns();
                            RefreshDsSpecBtns();
                        }
                    }
                }
                return;
            }

            // ── 수비 모드: 성벽 클릭 → 문 위치 변경 ─────────────────
            if (_defenseMode && lmbDown && !overUI && _wallSegments.Count > 0)
            {
                var wr = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(wr, out RaycastHit wh, 200f))
                {
                    int wi = _wallSegments.IndexOf(wh.collider.gameObject);
                    if (wi >= 0) { MoveGate(wi); SetInfo($"문 위치 변경 → 칸 {wi}"); return; }
                }
            }

            // ── 마법 시전 대기 ─────────────────────────────────
            if (_pendingSpell >= 0)
            {
                // 매 프레임: 마우스 위치에 범위 표시기 갱신
                if (!overUI && Camera.main != null)
                {
                    var rangeRay = Camera.main.ScreenPointToRay(Input.mousePosition);
                    if (Physics.Raycast(rangeRay, out RaycastHit rh, 200f))
                    {
                        float rad  = GetSpellIndicatorRadius(_pendingSpell);
                        bool global = rad < 0.1f;
                        bool vis   = _defenseMode || global || IsAreaRevealed(rh.point);
                        Color col  = SpellSystem.Defs[_pendingSpell].uiColor;
                        if (global) HideSpellRangeCircle();
                        else        UpdateSpellRangeCircle(rh.point, rad,
                                        vis ? col : new Color(0.55f, 0.1f, 0.1f));
                        string hint = vis ? $"[{SpellSystem.Defs[_pendingSpell].name}] — 위치를 드래그·클릭 후 놓으세요  (우클릭: 취소)"
                                          : "시야가 닿지 않은 지역 — 마법 사용 불가";
                        SetInfo(hint);
                    }
                    else HideSpellRangeCircle();
                }

                // 우클릭: 취소
                if (rmb)
                {
                    HideSpellRangeCircle();
                    _pendingSpell = -1;
                    SetInfo("마법 시전 취소");
                    return;
                }

                // 마우스 버튼 릴리즈(드래그 끝 or 단순 클릭): 시전
                if (lmbUp && !overUI && Camera.main != null)
                {
                    HideSpellRangeCircle();
                    var castRay = Camera.main.ScreenPointToRay(Input.mousePosition);
                    if (Physics.Raycast(castRay, out RaycastHit ch, 200f))
                    {
                        bool global  = GetSpellIndicatorRadius(_pendingSpell) < 0.1f;
                        bool revealed = _defenseMode || global || IsAreaRevealed(ch.point);
                        if (revealed) CastSpell(_pendingSpell, ch.point);
                        else          SetInfo("시야가 닿지 않은 지역에는 마법을 사용할 수 없습니다");
                    }
                    _pendingSpell = -1;
                    return;
                }
                return;
            }

            // ── 드래그 선택 ─────────────────────────────────
            if (lmbDown && !overUI)
                _dragStart = Input.mousePosition;

            if (lmbHeld && !_isDragging && !overUI &&
                Vector2.Distance(Input.mousePosition, _dragStart) > 12f)
                _isDragging = true;

            if (_isDragging)
            {
                if (lmbUp)
                {
                    _isDragging = false;
                    if (_selectionBox != null) _selectionBox.SetActive(false);
                    FinalizeDrag(_dragStart, Input.mousePosition);
                }
                else UpdateDragBox();
                return;
            }

            if (!lmbDown && !rmb) return;
            if (overUI) return;

            var ray  = Camera.main.ScreenPointToRay(Input.mousePosition);
            var hits = Physics.RaycastAll(ray, 200f);
            if (hits.Length == 0) return;

            // 거리순 정렬 후 Unit/Building이 있는 히트를 우선 선택
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            RaycastHit hit = hits[0];
            foreach (var h in hits)
            {
                if (h.collider.GetComponentInParent<Unit>() != null ||
                    h.collider.GetComponentInParent<Building>() != null)
                {
                    hit = h;
                    break;
                }
            }

            var hitUnit = hit.collider.GetComponentInParent<Unit>();
            var hitAI   = hit.collider.GetComponentInParent<TestSimpleUnitAI>();
            var hitBldg = hit.collider.GetComponentInParent<Building>();

            if (lmbDown)
            {
                // 아군 유닛 클릭 → 선택 (다른 유닛이 선택된 상태에서도 전환 가능)
                if (hitAI != null && hitUnit != null && hitUnit.IsPlayerUnit)
                {
                    if (!Input.GetKey(KeyCode.LeftShift)) DeselectAll();
                    Select(hitAI);
                    string hint = hitAI.AwaitingOrders ? "탭/우클릭으로 목표 지정" : "명령 수행 중";
                    SetInfo($"[{hitUnit.Data.unitName}] 선택됨 — {hint}");
                    return;
                }

                // 유닛이 선택된 상태 → 탭/클릭이 명령으로 동작 (터치 우클릭 대체)
                if (_selectedUnits.Count > 0)
                {
                    if ((hitUnit != null && !hitUnit.IsPlayerUnit) ||
                        (hitBldg != null && !hitBldg.IsPlayerBuilding))
                    {
                        foreach (var u in _selectedUnits) u.CommandAttack(hit.collider.transform);
                        SetInfo("공격 명령 발령 — 명령은 변경할 수 없습니다");
                        DeselectAll();
                        return;
                    }
                    // 빈 지면 → 이동 명령
                    Vector3 dest = hit.point;
                    int i = 0;
                    foreach (var u in _selectedUnits)
                    {
                        float off = (i % 3 - 1) * 2f;
                        u.CommandMove(dest + new Vector3(0, 0, off));
                        i++;
                    }
                    SetInfo("이동 명령 발령 — 명령은 변경할 수 없습니다");
                    DeselectAll();
                    return;
                }

                DeselectAll();
                return;
            }

            // 우클릭 — 명시적 명령 (마우스 전용, 기존 동작 유지)
            if (rmb && _selectedUnits.Count > 0)
            {
                if ((hitUnit != null && !hitUnit.IsPlayerUnit) ||
                    (hitBldg != null && !hitBldg.IsPlayerBuilding))
                {
                    foreach (var u in _selectedUnits) u.CommandAttack(hit.collider.transform);
                    SetInfo("공격 명령 발령 — 명령은 변경할 수 없습니다");
                }
                else
                {
                    Vector3 dest = hit.point;
                    int i = 0;
                    foreach (var u in _selectedUnits)
                    {
                        float off = (i % 3 - 1) * 2f;
                        u.CommandMove(dest + new Vector3(0, 0, off));
                        i++;
                    }
                    SetInfo("이동 명령 발령 — 명령은 변경할 수 없습니다");
                }
                DeselectAll();
            }
        }

        private void UpdateDragBox()
        {
            if (_selectionBox == null) return;
            Vector2 cur = Input.mousePosition;
            float scale = _canvas.GetComponent<Canvas>().scaleFactor;
            Vector2 min = Vector2.Min(_dragStart, cur) / scale;
            Vector2 max = Vector2.Max(_dragStart, cur) / scale;
            var rt = _selectionBox.GetComponent<RectTransform>();
            rt.anchoredPosition = min;
            rt.sizeDelta = max - min;
            _selectionBox.SetActive(true);
        }

        private void FinalizeDrag(Vector2 screenA, Vector2 screenB)
        {
            Vector2 min = Vector2.Min(screenA, screenB);
            Vector2 max = Vector2.Max(screenA, screenB);
            Rect rect = new Rect(min, max - min);
            DeselectAll();
            foreach (var u in _playerUnits)
            {
                if (u == null || !u.AwaitingOrders) continue;
                Vector3 sp = Camera.main.WorldToScreenPoint(u.transform.position);
                if (rect.Contains(sp)) Select(u);
            }
            int count = _selectedUnits.Count;
            SetInfo(count > 0
                ? $"{count}기 선택됨 — 우클릭으로 목표 지정 또는 방향 버튼"
                : "영역에 선택 가능한 유닛 없음");
        }

        // ── 유닛 종류 버튼 (전투 시작 후 동적 생성) ──────────────
        private void BuildUnitTypeButtons()
        {
            // 기존 버튼 제거
            foreach (Transform c in _unitTypeBar.transform) Destroy(c.gameObject);

            var types = new List<int>();
            for (int i = 0; i < Defs.Length; i++)
                if (_roster[i] > 0) types.Add(i);
            if (types.Count == 0) return;

            Lbl(_unitTypeBar, "TypeLbl", new Vector2(0f, 1f), new Vector2(24, -12),
                new Vector2(600, 26), "병력 선택  ·  같은 종류의 대기 병력을 선택합니다", 18, Color.white);

            float btnW = 182f, gap = 12f;

            for (int ti = 0; ti < types.Count; ti++)
            {
                int idx = types[ti];
                float x = 24 + ti * (btnW + gap);
                var button = Btn(_unitTypeBar, $"Type{idx}", Vector2.zero,
                    new Vector2(x, 14), new Vector2(btnW, 76),
                    $"{Defs[idx].name}\n{_roster[idx]}명", MobileHudTheme.SecondaryButton,
                    () => SelectUnitsByType(idx));
                button.GetComponentInChildren<Text>().fontSize = 18;
                AddButtonArt(button, UnitArtKey(idx), new Vector2(-58,0), new Vector2(48,64), true);
            }
        }

        private void SelectUnitsByType(int defIdx)
        {
            DeselectAll();
            string typeName = Defs[defIdx].name;
            foreach (var u in _playerUnits)
            {
                if (u == null || !u.AwaitingOrders) continue;
                var unit = u.GetComponent<Unit>();
                if (unit != null && unit.Data.unitName == typeName) Select(u);
            }
            int count = _selectedUnits.Count;
            SetInfo(count > 0
                ? $"{Defs[defIdx].name} {count}기 선택됨 — 우클릭 목표 지정 또는 방향 버튼"
                : $"대기 중인 {Defs[defIdx].name} 없음");
        }

        private void BuildSelectionBox()
        {
            _selectionBox = new GameObject("SelectionBox");
            _selectionBox.transform.SetParent(_canvas.transform, false);
            var img = _selectionBox.AddComponent<Image>();
            img.color = new Color(0.3f, 0.7f, 1f, 0.18f);
            var rt = _selectionBox.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
            _selectionBox.SetActive(false);
        }

        private void Select(TestSimpleUnitAI ai)
        {
            if (_selectedUnits.Contains(ai)) return;
            _selectedUnits.Add(ai); ai.IsSelected = true;
        }

        private void DeselectAll()
        {
            foreach (var u in _selectedUnits) if (u != null) u.IsSelected = false;
            _selectedUnits.Clear();
        }

        // ═══════════════════════════════════════════════════════
        //  방향 버튼 (대기 중인 전체 병력 일괄 파견)
        // ═══════════════════════════════════════════════════════
        private void OrderAwaitingUnits(System.Action<TestSimpleUnitAI> cmd)
        {
            foreach (var u in _playerUnits)
                if (u != null && u.AwaitingOrders) cmd(u);
            SetInfo("명령 발령 완료");
        }

        // ═══════════════════════════════════════════════════════
        //  이벤트 처리
        // ═══════════════════════════════════════════════════════
        private void OnBuildingDestroyed(BuildingDestroyedEvent evt)
        {
            if (_phase == Phase.GameOver) return;
            var b = evt.Building;

            // 수비 모드: 플레이어 건물 파괴 처리
            if (_defenseMode && b.IsPlayerBuilding)
            {
                _destroyedBuildings++;
                RefreshStatPanel();
                ShowResourcePopup(b.transform.position, "건물 파괴!");
                if (b == _playerCastle) { EndGame(false, "아군 성 함락!"); return; }
                return;
            }

            if (b.IsPlayerBuilding) return;

            int gold  = b.Data.maxHp / 5;
            int valor = b == _enemyCastle ? 3 : 1;
            _gold         += gold;
            _valor        += valor;
            SyncOwnedResources();
            _earnedGold   += gold;
            _earnedValor  += valor;
            _destroyedBuildings++;

            RefreshUpgradeBtns();
            RefreshStatPanel();
            ShowResourcePopup(b.transform.position, $"+{gold}G  +{valor}무공");
            SetInfo($"건물 파괴! +{gold}G  +{valor} 무공");

            if (b == _enemyCastle) { EndGame(true, "적 성 점령!"); return; }

            // 남은 적 건물이 없으면 승리
            bool allGone = true;
            foreach (var eb in _allEnemyBuildings)
                if (eb != null && eb.IsAlive) { allGone = false; break; }
            if (allGone) EndGame(true, "완전 정복!");
        }

        private void EndGame(bool victory, string reason = "")
        {
            if (_phase == Phase.GameOver) return;
            _phase = Phase.GameOver;
            string reasonId=reason=="시간 초과"?"timeout":reason=="전군 전멸"?"army_lost":reason=="전 파 격퇴!"?"waves_defeated":
                reason=="아군 성 함락!"?"castle_lost":reason=="적 성 점령!"?"castle_captured":reason=="완전 정복!"?"all_captured":"other";
            _metrics?.EndRun(victory?"win":"loss",GameMetrics.Params("earned_gold",_earnedGold,"earned_valor",_earnedValor,
                "destroyed_buildings",_destroyedBuildings,"end_reason",reasonId),new MetricContext {RunId=_metricsRunId,ScreenId="result"});
            SetFogVisualLayerVisible(false);
            Time.timeScale = 0.25f;
            _mobileBattleHud?.SetVisible(false);
            _battleHud.SetActive(false);
            _upgradePanel.SetActive(false);
            _resultPanel.SetActive(true);
            _resultPanel.transform.SetAsLastSibling();
            var futureForecast = BuildCurrentRaidForecast();
            var raidSummary = futureForecast == null ? null : RaidResultSummaryModel.Create(futureForecast);
            var resourceLedger = RaidResultResourceLedger.Create(
                _battleStartOwnedResources,
                CreateLedgerWalletSnapshot(),
                _battleStartStoredResources,
                _resourceStorage?.Stored?.Copy());
            var resultText = RaidResultPanelText.Create(
                victory,
                reason,
                _destroyedBuildings,
                _earnedGold,
                _earnedValor,
                raidSummary,
                resourceLedger);

            _resultText.text = resultText.Title;
            _resultText.color = victory ? Color.yellow : Color.red;
            if (_resultStatsText != null)
                _resultStatsText.text = resultText.Body;
        }

        // ═══════════════════════════════════════════════════════
        //  기지 개발
        // ═══════════════════════════════════════════════════════
        private struct UpgDef { public string label; public int cost; public System.Action action; }

        private UpgDef[] GetUpgrades() => new[]
        {
            new UpgDef{label="기병 해금\n무공 1",  cost=1, action=()=>{ _unlocked.Add(4); }},
            new UpgDef{label="공성기 해금\n무공 2", cost=2, action=()=>{ _unlocked.Add(5); }},
            new UpgDef{label="전술 훈련 · 공격력 +30%\n무공 1",   cost=1, action=()=>{ _dmgMult += 0.3f; SetInfo("공격력 +30%!"); }},
            new UpgDef{label="방어 강화\n효과 준비 중 · 구매 불가", cost=2, action=null},
        };

        private void TryUpgrade(int idx)
        {
            var d = GetUpgrades();
            if (idx < 0 || idx >= d.Length) return;
            if (d[idx].action == null) { SetInfo("방어 강화는 아직 효과가 없어 구매할 수 없습니다."); return; }
            if (_valor < d[idx].cost) return;
            _valor -= d[idx].cost;
            d[idx].action();
            _metrics?.Record("upgrade_committed",GameMetrics.Params("upgrade_id","upgrade_"+idx,"valor_cost",d[idx].cost,
                "before",_valor+d[idx].cost,"after",_valor,"mode_id",_defenseMode?"defense":"attack"),new MetricContext {RunId=_metricsRunId,ScreenId="battle"});
            RefreshUpgradeBtns();
        }

        // ═══════════════════════════════════════════════════════
        //  UI 구성
        // ═══════════════════════════════════════════════════════
        private void BuildUI()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>(); es.AddComponent<StandaloneInputModule>();
            }
            _canvas = new GameObject("Canvas");
            var cv = _canvas.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = _canvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            _canvas.AddComponent<GraphicRaycaster>();
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            BuildPrepPanel();
            BuildBattleHud();
            BuildUpgradePanel();
            BuildResultPanel();
            BuildSelectionBox();
            BuildDefenseSetupHud();
            CreateSpellRangeCircle();

            _prepPanel.SetActive(true);
            _battleHud.SetActive(false);
            _upgradePanel.SetActive(false);
            _resultPanel.SetActive(false);
        }

        private void BuildMobileLoopScreens()
        {
            _campaignHubScreen = new CampaignHubScreen(_canvas, _font, EnterBattle, ShowAttackPrep, ShowBaseManagement);
            _baseManagementScreen = new BaseManagementScreen(_canvas, _font, CollectStoredResources, ShowCampaignHub);
            _attackPrepScreen = new AttackPrepScreen(_canvas, _font, EnterBattle, ShowArmyEditor, ShowBaseManagement, ShowCampaignHub, ToggleRaidScout);
            _mobileBattleHud = new MobileBattleHud(_canvas, _font);
            _mobileBattleHud.SetCommandHandler(HandleMobileBattleCommand);
            _campaignHubScreen.SetVisible(false);
            _baseManagementScreen.SetVisible(false);
            _attackPrepScreen.SetVisible(false);
            _mobileBattleHud.SetVisible(false);
        }

        private void HandleMobileBattleCommand(MobileBattleHud.CommandKind command)
        {
            if (_phase != Phase.Battle) return;
            _pendingSpell = -1;
            HideSpellRangeCircle();
            if (command == MobileBattleHud.CommandKind.Army) { ToggleBattleTray(_unitTypeBar); return; }
            if (command == MobileBattleHud.CommandKind.Tactics) { ToggleBattleTray(_tacticsTray); return; }
            if (command == MobileBattleHud.CommandKind.Upgrades) { ToggleBattleTray(_upgradePanel); return; }
            if (command != MobileBattleHud.CommandKind.Spells) ShowBattleTray(null);

            switch (command)
            {
                case MobileBattleHud.CommandKind.Rally:
                    DeselectAll();
                    foreach (var unit in _playerUnits)
                    {
                        if (unit != null && unit.AwaitingOrders) Select(unit);
                    }
                    SetInfo(_selectedUnits.Count > 0
                        ? $"Mobile rally selected {_selectedUnits.Count} units. Tap a target or Attack."
                        : "No awaiting units to rally.");
                    break;

                case MobileBattleHud.CommandKind.Attack:
                    var target = _defenseMode ? _playerCastle : _enemyCastle;
                    if (target == null)
                    {
                        SetInfo("No priority target available.");
                        break;
                    }
                    if (_selectedUnits.Count > 0)
                    {
                        foreach (var unit in _selectedUnits) unit.CommandAttack(target.transform);
                        DeselectAll();
                    }
                    else
                    {
                        OrderAwaitingUnits(unit => unit.CommandAttack(target.transform));
                    }
                    SetInfo("Mobile attack command issued.");
                    break;

                case MobileBattleHud.CommandKind.Hold:
                    foreach (var unit in _selectedUnits) unit.SetAwaitingOrders();
                    DeselectAll();
                    SetInfo("Mobile hold command armed. Units are waiting for a new order.");
                    break;

                case MobileBattleHud.CommandKind.Spells:
                    bool openingSpells = !_spellTray.activeSelf;
                    ToggleBattleTray(_spellTray);
                    if (!openingSpells) return;
                    for (int i = 0; i < SpellSystem.Defs.Length; i++)
                    {
                        if (!SpellSystem.HasCharge((SpellType)i)) continue;
                        ActivateSpell(i);
                        return;
                    }
                    SetInfo("No spell charges available.");
                    break;
            }
        }

        private void ToggleBattleTray(GameObject tray) { ShowBattleTray(tray.activeSelf ? null : tray); }

        private void ShowBattleTray(GameObject tray)
        {
            _unitTypeBar.SetActive(tray == _unitTypeBar);
            _spellTray.SetActive(tray == _spellTray);
            _tacticsTray.SetActive(tray == _tacticsTray);
            _upgradePanel.SetActive(tray == _upgradePanel);
        }
        private void ShowCampaignHub()
        {
            if (_phase != Phase.Prep) return;
            _prepPanel.SetActive(false);
            if (_dsHud != null) _dsHud.SetActive(false);
            _campaignHubScreen?.SetVisible(true);
            _baseManagementScreen?.SetVisible(false);
            _attackPrepScreen?.SetVisible(false);
            RefreshMobileLoopScreens();
        }

        private void ShowAttackPrep()
        {
            if (_phase != Phase.Prep) return;
            _campaignHubScreen?.SetVisible(false);
            _baseManagementScreen?.SetVisible(false);
            _attackPrepScreen?.SetVisible(true);
            _prepPanel.SetActive(false);
            RefreshMobileLoopScreens();
        }

        private bool CanAssignRaidScout()
        {
            if (_phase != Phase.Prep || _defenseMode || _roster[RaidScoutIndex] == 0) return false;
            int available = 0;
            foreach (int count in _roster) available += count;
            return available > 1;
        }

        private void ToggleRaidScout()
        {
            if (!CanAssignRaidScout()) return;
            _raidScoutAssigned = !_raidScoutAssigned;
            RefreshMobileLoopScreens();
        }

        private void ShowArmyEditor()
        {
            if (_phase != Phase.Prep) return;
            _campaignHubScreen?.SetVisible(false);
            _baseManagementScreen?.SetVisible(false);
            _attackPrepScreen?.SetVisible(false);
            _prepPanel.SetActive(true);
            RefreshPrepGold();
        }

        private void ShowBaseManagement()
        {
            if (_phase != Phase.Prep) return;
            _prepPanel.SetActive(false);
            if (_dsHud != null) _dsHud.SetActive(false);
            _campaignHubScreen?.SetVisible(false);
            _baseManagementScreen?.SetVisible(true);
            _attackPrepScreen?.SetVisible(false);
            RefreshMobileLoopScreens();
        }

        private RaidForecast BuildCurrentRaidForecast()
        {
            if (_resourceStorage == null || _ownedResources == null) return null;
            return RaidLossCalculator.Calculate(
                _resourceStorage.Stored,
                _ownedResources,
                RaidOutcome.ClearFailure,
                _resourceStorage.ProtectionRate);
        }

        private void CaptureBattleResourceSnapshots()
        {
            _battleStartOwnedResources = CreateLedgerWalletSnapshot();
            _battleStartStoredResources = _resourceStorage?.Stored?.Copy();
        }

        private ResourceWallet CreateLedgerWalletSnapshot()
        {
            if (_ownedResources == null) return null;

            // The result ledger is display-only. Keep forecast inputs and the live wallet untouched.
            var snapshot = _ownedResources.Copy();
            snapshot.Set(ResourceType.Gold, _gold);
            snapshot.Set(ResourceType.Honor, _valor);
            return snapshot;
        }

        private void RefreshMobileLoopScreens()
        {
            if (_ownedResources == null || _resourceStorage == null) return;

            SyncOwnedResources();
            var forecast = BuildCurrentRaidForecast();
            _campaignHubScreen?.Refresh(_ownedResources, _resourceStorage.Stored, forecast, BuildRosterSummary(), _defenseMode);
            _attackPrepScreen?.Refresh(
                BuildRosterSummary(),
                BuildSpellSummary(),
                CanAssignRaidScout()
                    ? (_raidScoutAssigned ? "정찰병 1명 배정됨. 출전 병력에서 제외되며 적 접근로를 12초간 밝힙니다." : "정찰병 1명을 배정하면 적 접근로를 12초간 밝힙니다. 해당 정찰병은 전투에 배치되지 않습니다.")
                    : "공격 모드에서 정찰병과 다른 병력이 있어야 배정할 수 있습니다.");
            if (!CanAssignRaidScout()) _raidScoutAssigned = false;
            _attackPrepScreen?.RefreshScout(_raidScoutAssigned, CanAssignRaidScout());
            _baseManagementScreen?.Refresh(
                _ownedResources,
                _resourceStorage.Stored,
                forecast,
                _resourceStorage.HeadquartersLevel,
                _resourceStorage.GetHeadquartersCapacity(ResourceType.Gold));
        }

        private void CollectStoredResources()
        {
            if (_resourceStorage == null || _ownedResources == null) return;

            var metricsBefore=_ownedResources.Copy();
            var metricsCollected=_resourceStorage.CollectAll(_ownedResources);
            string transactionId=System.Guid.NewGuid().ToString("D");
            foreach(var pair in metricsCollected.Amounts)
                if(pair.Value>0) _metrics?.Record("resource_collected",GameMetrics.Params("transaction_id",transactionId,
                    "resource_id",pair.Key.ToString().ToLowerInvariant(),"amount",_ownedResources.Get(pair.Key)-metricsBefore.Get(pair.Key),"after",_ownedResources.Get(pair.Key),
                    "before",metricsBefore.Get(pair.Key),"mode_id",_defenseMode?"defense":"attack"),new MetricContext {ScreenId="base"});
            _gold = _ownedResources.Get(ResourceType.Gold);
            RefreshPrepGold();
            RefreshBuyBtns();
            RefreshSpecialBldgUI();
            RefreshSpellBuyUI();
            RefreshMobileLoopScreens();
        }

        private string BuildRosterSummary()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Defs.Length; i++)
            {
                if (_roster[i] <= 0) continue;
                if (sb.Length > 0) sb.Append(" / ");
                sb.Append($"{Defs[i].name} x{_roster[i]}");
            }
            return sb.Length == 0 ? "편성 병력 없음" : sb.ToString();
        }

        private string BuildSpellSummary()
        {
            var text = new StringBuilder();
            for (int i = 0; i < SpellSystem.Defs.Length; i++)
            {
                if (i > 0) text.Append("\n");
                text.Append($"{SpellSystem.Defs[i].name}  {SpellSystem.GetCharges((SpellType)i)}회");
            }
            return text.ToString();
        }

        // ── 준비 화면 ─────────────────────────────────────────
        // 모든 요소: anchor=(0.5,1), pivot=(0.5,1) — 패널 상단 중앙 기준 Y 누적
        private void BuildPrepPanel()
        {
            _prepPanel = NewFillPanel(_canvas, "PrepPanel", new Color(0.04f, 0.04f, 0.10f, 0.93f));

            var a = new Vector2(0.5f, 1f); // 상단 중앙 앵커

            Lbl(_prepPanel, "Title", a, new Vector2(0, -24),
                new Vector2(480, 44), "병력 편성", 28, Color.white);

            _prepGoldText = Lbl(_prepPanel, "Gold", a, new Vector2(440, -34),
                new Vector2(260, 38), $"{_gold}", 24, Color.yellow);
            AddLabelArt(_prepGoldText, "Icons/gold", new Vector2(-48f, 0f), new Vector2(30f, 30f));

            // 공격/수비 모드 토글
            _modeToggleBtn = Btn(_prepPanel, "ModeToggle", a, new Vector2(0, -90),
                new Vector2(260, 60), "공격 모드 ▶", new Color(0.15f, 0.4f, 0.15f), ToggleMode);
            _modeToggleLbl = _modeToggleBtn.GetComponentInChildren<Text>();
            _modeToggleLbl.fontSize = 18;

            // 유닛 구매 버튼 — 3열 2행
            Vector2 btnSize = new Vector2(260, 80);
            float colW = 276f, startX = -276f;
            float row1Y = -170f, row2Y = -258f;

            for (int i = 0; i < Defs.Length; i++)
            {
                int idx = i;
                int col = i % 3, row = i / 3;
                float x = startX + col * colW;
                float y = row == 0 ? row1Y : row2Y;
                var b = Btn(_prepPanel, $"Buy{i}", a, new Vector2(x, y), btnSize,
                    BuildBuyLabel(i), BuyColor(i), () => BuyUnit(idx));
                AddButtonArt(b, UnitArtKey(i), new Vector2(-96f, 0f), new Vector2(58f, 76f), reserveLeftTextSpace: true);
                b.GetComponentInChildren<Text>().fontSize = 18;
                _buyBtns[i]   = b;
                _buyLabels[i] = b.GetComponentInChildren<Text>();
            }

            // 마법 구매 섹션 — 공격 모드 전용 (컨테이너로 묶어서 한번에 토글)
            _spellSectionRoot = new GameObject("SpellSection");
            _spellSectionRoot.transform.SetParent(_prepPanel.transform, false);
            var ssRt = _spellSectionRoot.AddComponent<RectTransform>();
            ssRt.anchorMin = ssRt.anchorMax = ssRt.pivot = a;
            ssRt.anchoredPosition = Vector2.zero; ssRt.sizeDelta = Vector2.zero;

            Lbl(_spellSectionRoot, "SpellSec", a, new Vector2(0, -350),
                new Vector2(400, 30), "마법 준비", 17, new Color(0.55f, 0.78f, 1f));

            float spellRow1Y = -390f, spellRow2Y = -478f;
            for (int i = 0; i < 5; i++)
            {
                int si = i;
                float sx = i < 3 ? startX + i * colW : startX + (i - 3) * colW + colW * 0.5f;
                float sy = i < 3 ? spellRow1Y : spellRow2Y;
                var sb = Btn(_spellSectionRoot, $"SpellBuy{i}", a, new Vector2(sx, sy), btnSize,
                    BuildSpellBuyLabel(i), SpellBuyColor(i), () => TryBuySpell(si));
                AddButtonArt(sb, SpellArtKey(i), new Vector2(-96f, 0f), new Vector2(58f, 58f), reserveLeftTextSpace: true);
                sb.GetComponentInChildren<Text>().fontSize = 18;
                _spellBuyBtns[i] = sb;
                _spellBuyLbls[i] = sb.GetComponentInChildren<Text>();
            }

            _rosterText = Lbl(_prepPanel, "Roster", a, new Vector2(0, -574),
                new Vector2(720, 36), "병력 없음", 20, new Color(0.9f, 0.9f, 0.8f));
            if (_rosterText != null) _rosterText.alignment = TextAnchor.UpperCenter;

            Btn(_prepPanel, "HubBtn", new Vector2(0f, 1f), new Vector2(70f, -34f),
                new Vector2(120f, 60f), "지휘소", MobileHudTheme.SecondaryButton, ShowCampaignHub);
            Btn(_prepPanel, "BaseBtn", new Vector2(0f, 1f), new Vector2(200f, -34f),
                new Vector2(120f, 60f), "기지", MobileHudTheme.PrimaryButton, ShowBaseManagement);

            _startBattleBtn = Btn(_prepPanel, "StartBtn", a, new Vector2(0, -636),
                new Vector2(250, 66), "출전! ▶", new Color(0.1f, 0.55f, 0.15f), EnterBattle);
            _enterSetupBtn = Btn(_prepPanel, "SetupBtn", a, new Vector2(0, -636),
                new Vector2(250, 66), "진형 구성 시작 ▶", new Color(0.55f, 0.3f, 0.05f), EnterDefenseSetup);

            _startBattleBtn.GetComponentInChildren<Text>().fontSize = 20;
            _enterSetupBtn.GetComponentInChildren<Text>().fontSize = 20;

            // 우측 패널 — 특수 건물 (수비 모드 전용)
            _rightPanel = NewAnchoredPanel(_prepPanel, "PrepRightPanel",
                new Vector2(1, 0), new Vector2(1, 1),
                new Vector2(-390, 50), new Vector2(-5, -5),
                new Color(0.06f, 0.06f, 0.18f, 0.92f));
            BuildSpecialBldgPanel(_rightPanel);

            // 초기 가시성: 공격 모드 기본
            ApplyModePrepVisibility();
        }

        private string BuildBuyLabel(int i)
        {
            var d = Defs[i];
            bool locked = i >= 4 && !BuildingEffectSystem.IsUnitUnlocked(i) && !_unlocked.Contains(i);
            int  effCost = Mathf.RoundToInt(d.cost * BuildingEffectSystem.GetCostMultiplier());
            string lockInfo = i == 4 ? "여인숙 Lv1+" : "여인숙 Lv2+";
            string sub = locked ? $"잠김: {lockInfo}" : $"{effCost}G";
            return $"{d.name} · {d.desc}\n{sub}   보유 {_roster[i]}";
        }

        private Color BuyColor(int i)
        {
            bool locked = i >= 4 && !BuildingEffectSystem.IsUnitUnlocked(i) && !_unlocked.Contains(i);
            if (locked) return new Color(0.22f, 0.14f, 0.14f);
            int effCost = Mathf.RoundToInt(Defs[i].cost * BuildingEffectSystem.GetCostMultiplier());
            return _gold >= effCost ? new Color(0.12f, 0.22f, 0.38f) : new Color(0.26f, 0.26f, 0.28f);
        }

        private void BuyUnit(int idx)
        {
            bool locked = idx >= 4 && !BuildingEffectSystem.IsUnitUnlocked(idx) && !_unlocked.Contains(idx);
            int  effCost = Mathf.RoundToInt(Defs[idx].cost * BuildingEffectSystem.GetCostMultiplier());
            if (locked || _gold < effCost) return;
            _gold -= effCost;
            _roster[idx]++;
            RefreshPrepGold();
            RefreshBuyBtns();
            RefreshSpecialBldgUI();
            RefreshSpellBuyUI();
            UpdateRosterText();
        }

        private void RefreshPrepGold()
        {
            SyncOwnedResources();
            if (_prepGoldText != null) _prepGoldText.text = $"{_gold}";
            RefreshMobileLoopScreens();
        }

        private void SyncOwnedResources()
        {
            if (_ownedResources == null) return;
            _ownedResources.Set(ResourceType.Gold, _gold);
            _ownedResources.Set(ResourceType.Honor, _valor);
        }

        private void RefreshBuyBtns()
        {
            for (int i = 0; i < Defs.Length; i++)
            {
                if (_buyLabels[i] != null) _buyLabels[i].text = BuildBuyLabel(i);
                if (_buyBtns[i]   != null) _buyBtns[i].GetComponent<Image>().color = BuyColor(i);
            }
        }

        private void UpdateRosterText()
        {
            var sb = new StringBuilder("보유 병력:  ");
            bool any = false;
            for (int i = 0; i < Defs.Length; i++)
            {
                if (_roster[i] <= 0) continue;
                if (any) sb.Append("   ");
                sb.Append($"{Defs[i].name} ×{_roster[i]}");
                any = true;
            }
            if (_rosterText != null) _rosterText.text = any ? sb.ToString() : "병력 없음";
        }

        // ── 특수 건물 패널 ─────────────────────────────────────
        private void BuildSpecialBldgPanel(GameObject parent)
        {
            var a = new Vector2(0.5f, 1f);
            Lbl(parent, "BldgTitle", a, new Vector2(0, -12), new Vector2(370, 28),
                "─── 특수 건물 업그레이드 ───", 15, new Color(0.95f, 0.85f, 0.5f));

            for (int i = 0; i < 6; i++)
            {
                int idx = i;
                float y = -46f - i * 54f;
                var b = Btn(parent, $"SBldg{i}", a, new Vector2(0, y), new Vector2(370, 50),
                    BuildSpecialBldgLabel((SpecialBuildingType)i),
                    SpecialBldgColor((SpecialBuildingType)i),
                    () => TryUpgradeSpecialBuilding(idx));
                _specialBldgBtns[i] = b;
                _specialBldgLbls[i] = b.GetComponentInChildren<Text>();
            }
        }

        private string BuildSpecialBldgLabel(SpecialBuildingType t)
        {
            int lv = BuildingEffectSystem.GetLevel(t);
            bool maxed = lv >= BuildingEffectSystem.MaxLevel;
            bool unlocked = BuildingEffectSystem.IsBuildingUnlocked(t);
            string levelStr = maxed ? "Lv MAX" : (unlocked ? $"Lv {lv} → {lv + 1}" : "🔒 공방 필요");
            string costStr  = (maxed || !unlocked) ? "" : $"  |  {BuildingEffectSystem.GetUpgradeCost(t)}G";
            return $"[{BuildingEffectSystem.Names[(int)t]}] {BuildingEffectSystem.EffectDescs[(int)t]}\n{levelStr}{costStr}";
        }

        private Color SpecialBldgColor(SpecialBuildingType t)
        {
            if (!BuildingEffectSystem.IsBuildingUnlocked(t)) return new Color(0.14f, 0.10f, 0.10f);
            int lv = BuildingEffectSystem.GetLevel(t);
            if (lv >= BuildingEffectSystem.MaxLevel) return new Color(0.12f, 0.24f, 0.12f);
            return _gold >= BuildingEffectSystem.GetUpgradeCost(t)
                ? new Color(0.18f, 0.22f, 0.42f)
                : new Color(0.18f, 0.18f, 0.26f);
        }

        private void TryUpgradeSpecialBuilding(int idx)
        {
            var type = (SpecialBuildingType)idx;
            if (!BuildingEffectSystem.IsBuildingUnlocked(type)) return;
            if (!BuildingEffectSystem.CanUpgrade(type)) return;
            int cost = BuildingEffectSystem.GetUpgradeCost(type);
            if (_gold < cost) return;
            _gold -= cost;
            BuildingEffectSystem.Upgrade(type);
            RefreshPrepGold();
            RefreshSpecialBldgUI();
            RefreshBuyBtns();     // Blacksmith 변경 → 유닛 비용 표시 갱신
            RefreshSpellBuyUI();  // 골드 변경
        }

        private void RefreshSpecialBldgUI()
        {
            for (int i = 0; i < 6; i++)
            {
                var t = (SpecialBuildingType)i;
                if (_specialBldgLbls[i] != null) _specialBldgLbls[i].text  = BuildSpecialBldgLabel(t);
                if (_specialBldgBtns[i] != null) _specialBldgBtns[i].GetComponent<Image>().color = SpecialBldgColor(t);
            }
        }

        private string BuildSpellBuyLabel(int i)
        {
            var def = SpellSystem.Defs[i];
            int charges = SpellSystem.GetCharges((SpellType)i);
            bool maxed  = charges >= def.maxCharges;
            string chargeStr = maxed ? "MAX" : $"{charges}/{def.maxCharges}회";
            return $"{def.name}\n{SpellSystem.BuyCost((SpellType)i)}G · 보유 {chargeStr}";
        }

        private Color SpellBuyColor(int i)
        {
            var def = SpellSystem.Defs[i];
            if (SpellSystem.GetCharges((SpellType)i) >= def.maxCharges) return new Color(0.12f, 0.24f, 0.12f);
            return _gold >= SpellSystem.BuyCost((SpellType)i) ? MobileHudTheme.PrimaryButton : MobileHudTheme.SecondaryButton;
        }

        private void TryBuySpell(int si)
        {
            var type = (SpellType)si;
            if (!SpellSystem.CanBuyMore(type) || _gold < SpellSystem.BuyCost(type)) return;
            SpellSystem.TryBuy(type, ref _gold);
            RefreshPrepGold();
            RefreshSpellBuyUI();
            RefreshSpecialBldgUI();
            RefreshBuyBtns();
        }

        private void RefreshSpellBuyUI()
        {
            for (int i = 0; i < 5; i++)
            {
                if (_spellBuyLbls[i] != null) _spellBuyLbls[i].text = BuildSpellBuyLabel(i);
                if (_spellBuyBtns[i] != null) _spellBuyBtns[i].GetComponent<Image>().color = SpellBuyColor(i);
            }
        }

        // ── 마법 전투 ──────────────────────────────────────────
        private string BuildSpellBattleLabel(int i)
        {
            int charges = SpellSystem.GetCharges((SpellType)i);
            return $"{SpellSystem.Defs[i].name}\n({charges}회)";
        }

        private void ActivateSpell(int si)
        {
            if (!SpellSystem.HasCharge((SpellType)si)) return;
            _pendingSpell = si;
            SetInfo($"[{SpellSystem.Defs[si].name}] — 시전할 위치를 클릭하세요  (우클릭: 취소)");
        }

        private void RefreshSpellBattleBtns()
        {
            for (int i = 0; i < 5; i++)
            {
                bool hasCharge = SpellSystem.HasCharge((SpellType)i);
                if (_spellBattleChargeLbls[i] != null)
                    _spellBattleChargeLbls[i].text = BuildSpellBattleLabel(i);
                if (_spellBattleBtns[i] != null)
                {
                    _spellBattleBtns[i].interactable = hasCharge;
                    _spellBattleBtns[i].GetComponent<Image>().color = hasCharge ? MobileHudTheme.Gold : MobileHudTheme.SecondaryButton;
                }
            }
        }

        private void CastSpell(int si, Vector3 worldPos)
        {
            if (!SpellSystem.UseCharge((SpellType)si)) return;
            switch ((SpellType)si)
            {
                case SpellType.Fireball:
                    BattleFeedback.Emit(BattleCue.Fireball, worldPos);
                    foreach (var go in GameObject.FindGameObjectsWithTag("EnemyUnit"))
                        if (Vector3.Distance(go.transform.position, worldPos) <= 3f)
                            go.GetComponent<Unit>()?.TakeDamage(120);
                    foreach (var go in GameObject.FindGameObjectsWithTag("EnemyBuilding"))
                        if (Vector3.Distance(go.transform.position, worldPos) <= 3f)
                            go.GetComponent<Building>()?.TakeDamage(120);
                    ShowResourcePopup(worldPos, "화염구!");
                    break;

                case SpellType.Lightning:
                    Transform ltTarget = null; float ltDist = float.MaxValue;
                    foreach (var go in GameObject.FindGameObjectsWithTag("EnemyUnit"))
                    {
                        float d = Vector3.Distance(go.transform.position, worldPos);
                        if (d < ltDist) { ltDist = d; ltTarget = go.transform; }
                    }
                    foreach (var go in GameObject.FindGameObjectsWithTag("EnemyBuilding"))
                    {
                        float d = Vector3.Distance(go.transform.position, worldPos);
                        if (d < ltDist) { ltDist = d; ltTarget = go.transform; }
                    }
                    if (ltTarget != null)
                    {
                        if ((ltTarget.GetComponent<Unit>()?.IsAlive ?? false) || (ltTarget.GetComponent<Building>()?.IsAlive ?? false))
                            BattleFeedback.Emit(BattleCue.Lightning, ltTarget.position);
                        ltTarget.GetComponent<Unit>()?.TakeDamage(200);
                        ltTarget.GetComponent<Building>()?.TakeDamage(200);
                        ShowResourcePopup(ltTarget.position, "번개!");
                    }
                    break;

                case SpellType.Heal:
                    TestSimpleUnitAI healTarget = null; float healDist = float.MaxValue;
                    foreach (var ai in _playerUnits)
                    {
                        if (ai == null) continue;
                        float d = Vector3.Distance(ai.transform.position, worldPos);
                        if (d < healDist) { healDist = d; healTarget = ai; }
                    }
                    if (healTarget != null)
                    {
                        healTarget.GetComponent<Unit>()?.Heal(300);
                        ShowResourcePopup(healTarget.transform.position, "치유!");
                    }
                    break;

                case SpellType.Freeze:
                    StartCoroutine(FreezeEnemies(5f));
                    ShowResourcePopup(worldPos, "빙결!");
                    break;

                case SpellType.Rage:
                    StartCoroutine(RagePlayerUnits(8f));
                    ShowResourcePopup(worldPos, "분노!");
                    break;
            }
            RefreshSpellBattleBtns();
            SetInfo($"[{SpellSystem.Defs[si].name}] 시전 완료");
        }

        private IEnumerator FreezeEnemies(float duration)
        {
            foreach (var go in GameObject.FindGameObjectsWithTag("EnemyUnit"))
            {
                var ai = go.GetComponent<TestSimpleUnitAI>();
                if (ai != null) {
                    if (go.GetComponent<Unit>()?.IsAlive ?? false) BattleFeedback.Emit(BattleCue.Freeze, go.transform.position);
                    ai.SpeedMultiplier = 0.5f;
                }
            }
            yield return new WaitForSeconds(duration);
            foreach (var go in GameObject.FindGameObjectsWithTag("EnemyUnit"))
            {
                var ai = go.GetComponent<TestSimpleUnitAI>();
                if (ai != null) ai.SpeedMultiplier = 1f;
            }
        }

        private IEnumerator RagePlayerUnits(float duration)
        {
            foreach (var ai in _playerUnits) if (ai != null) {
                if (ai.GetComponent<Unit>()?.IsAlive ?? false) BattleFeedback.Emit(BattleCue.Rage, ai.transform.position);
                ai.DamageMultiplier += 0.5f;
            }
            yield return new WaitForSeconds(duration);
            foreach (var ai in _playerUnits) if (ai != null) ai.DamageMultiplier = Mathf.Max(1f, ai.DamageMultiplier - 0.5f);
        }

        // ── 전투 HUD ──────────────────────────────────────────
        private void BuildBattleHud()
        {
            _battleHud = new GameObject("BattleHud");
            _battleHud.transform.SetParent(_canvas.transform, false);
            var rt = _battleHud.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            // One contextual tray sits above the command dock. Status and commands
            // belong to MobileBattleHud; no second top/bottom HUD is drawn here.
            _unitTypeBar = BuildBattleTray("UnitTypeBar");
            _spellTray = BuildBattleTray("SpellBar");
            Lbl(_spellTray, "Title", new Vector2(0,1), new Vector2(24,-12),
                new Vector2(800,26), "마법  ·  마법 선택 후 전장을 누르세요 · 우클릭 취소", 18, Color.white);
            for (int i = 0; i < 5; i++)
            {
                int si = i;
                var button = Btn(_spellTray, $"SpellB{i}", Vector2.zero,
                    new Vector2(24 + i * 240,14), new Vector2(228,76),
                    BuildSpellBattleLabel(i), MobileHudTheme.SecondaryButton, () => ActivateSpell(si));
                button.GetComponentInChildren<Text>().fontSize = 18;
                AddButtonArt(button, SpellArtKey(i), new Vector2(-76,0), new Vector2(50,50), true);
                _spellBattleBtns[i] = button;
                _spellBattleChargeLbls[i] = button.GetComponentInChildren<Text>();
            }

            _tacticsTray = BuildBattleTray("TacticsTray");
            Lbl(_tacticsTray, "Title", new Vector2(0,1), new Vector2(24,-12),
                new Vector2(900,26), "전술 명령  ·  명령 대기 병력을 방향별로 파견합니다", 18, Color.white);
            var tactics = new (string label, System.Action action)[]
            {
                ("전군 선택", ()=>{ DeselectAll(); foreach(var u in _playerUnits) if(u!=null&&u.AwaitingOrders) Select(u); }),
                ("전군 돌격", ()=>OrderAwaitingUnits(u=>u.CommandAttack(_enemyCastle?.transform))),
                ("좌측 공격", ()=>OrderAwaitingUnits(u=>u.CommandMove(new Vector3(6,0,7)))),
                ("중앙 돌파", ()=>OrderAwaitingUnits(u=>u.CommandMove(new Vector3(6,0,0)))),
                ("우측 공격", ()=>OrderAwaitingUnits(u=>u.CommandMove(new Vector3(6,0,-7)))),
                ("선택 → 목표", ()=>SetInfo("우클릭으로 목표를 지정하세요")),
                ("전군 자동", ()=>OrderAwaitingUnits(u=>u.CommandAttack(null))),
            };
            for (int i = 0; i < tactics.Length; i++)
            {
                var button = Btn(_tacticsTray, $"Tac{i}", Vector2.zero,
                    new Vector2(24+i*174,14), new Vector2(162,76),
                    tactics[i].label, MobileHudTheme.SecondaryButton, tactics[i].action);
                button.GetComponentInChildren<Text>().fontSize = 18;
            }
            _spellTray.SetActive(false);
            _tacticsTray.SetActive(false);
        }

        private GameObject BuildBattleTray(string name)
        {
            return MobileUiFactory.CreatePanel(_battleHud, name, Vector2.zero, new Vector2(1,0),
                new Vector2(12,132), new Vector2(-12,272), MobileHudTheme.PanelStrong);
        }

        private void BuildUpgradePanel()
        {
            _upgradePanel = MobileUiFactory.CreatePaintedPanel(_canvas, "UpgradePanel",
                new Vector2(1,0), Vector2.one, new Vector2(-364,132), new Vector2(-12,-104));
            Lbl(_upgradePanel, "Title", new Vector2(0,1), new Vector2(24,-34),
                new Vector2(220,32), "기지 개발", 24, Color.white);
            _valorHudText = Lbl(_upgradePanel, "Honor", new Vector2(0,1), new Vector2(24,-78),
                new Vector2(304,28), "보유 무공 0", 18, MobileHudTheme.Gold);
            var defs = GetUpgrades();
            for (int i = 0; i < defs.Length; i++)
            {
                int idx = i;
                _upgBtns[i] = Btn(_upgradePanel, $"Upg{i}", new Vector2(.5f,1),
                    new Vector2(0,-118-i*82), new Vector2(304,72),
                    defs[i].label, MobileHudTheme.SecondaryButton, ()=>TryUpgrade(idx));
                _upgBtns[i].GetComponentInChildren<Text>().fontSize = 18;
            }
            RefreshUpgradeBtns();
        }

        private void RefreshUpgradeBtns()
        {
            var d = GetUpgrades();
            for (int i = 0; i < _upgBtns.Length; i++)
            {
                if (_upgBtns[i] == null) continue;
                bool available = d[i].action != null && _valor >= d[i].cost;
                _upgBtns[i].interactable = available;
                _upgBtns[i].GetComponent<Image>().color =
                    available ? MobileHudTheme.Gold : MobileHudTheme.SecondaryButton;
            }
            if (_valorHudText != null) _valorHudText.text = $"보유 무공 {_valor}";
            RefreshStatPanel();
        }

        // ── 자원 현황 패널 (배틀 중 우측 하단) ───────────────────
        private void RefreshStatPanel()
        {
            _mobileBattleHud?.RefreshTotals(_valor, _destroyedBuildings);
        }

        // ── 자원 획득 팝업 (플로팅 텍스트) ───────────────────────
        private void ShowResourcePopup(Vector3 worldPos, string text)
        {
            var go = new GameObject("Popup"); go.transform.SetParent(_canvas.transform, false);
            var t = go.AddComponent<Text>();
            t.font = _font; t.fontSize = 22; t.color = Color.yellow;
            t.text = text; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(220, 40);
            float scale = _canvas.GetComponent<Canvas>().scaleFactor;
            rt.anchoredPosition = (Vector2)Camera.main.WorldToScreenPoint(worldPos) / scale;
            StartCoroutine(FloatAndFade(go, t));
        }

        private IEnumerator FloatAndFade(GameObject go, Text t)
        {
            float dur = 1.6f, elapsed = 0f;
            var rt = t.rectTransform;
            Vector2 startPos = rt.anchoredPosition;
            while (elapsed < dur)
            {
                if (go == null) yield break;
                elapsed += Time.unscaledDeltaTime;
                float p = elapsed / dur;
                rt.anchoredPosition = startPos + Vector2.up * (80f * p);
                t.color = new Color(1f, 0.9f - 0.5f * p, 0.2f, 1f - p);
                yield return null;
            }
            Destroy(go);
        }

        // ── 결과 패널 ─────────────────────────────────────────
        private void BuildResultPanel()
        {
            _resultPanel = new GameObject("ResultPanel");
            _resultPanel.transform.SetParent(_canvas.transform, false);
            var resultImage = _resultPanel.AddComponent<Image>();
            resultImage.sprite = MobileUiFactory.LoadChrome("panel_dark");
            resultImage.type = Image.Type.Sliced;
            var rt = _resultPanel.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f,0.5f);
            rt.sizeDelta = new Vector2(900,635); rt.anchoredPosition = Vector2.zero;

            _resultText = Lbl(_resultPanel, "Msg", new Vector2(0.5f,0.5f),
                new Vector2(0,240), new Vector2(800,100), "", 36, Color.white);
            if (_resultText != null) _resultText.alignment = TextAnchor.MiddleCenter;

            _resultStatsText = Lbl(_resultPanel, "Stats", new Vector2(0.5f,0.5f),
                new Vector2(0,0), new Vector2(780,390), "", 19, new Color(0.9f,0.9f,0.8f));
            if (_resultStatsText != null) _resultStatsText.alignment = TextAnchor.MiddleCenter;

            var retry = Btn(_resultPanel, "Retry", new Vector2(0.5f,0.5f), new Vector2(-180,-240),
                new Vector2(300,80), "다시 시작", MobileHudTheme.PrimaryButton, ()=>{
                    Time.timeScale = 1f;
                    UnityEngine.SceneManagement.SceneManager.LoadScene(
                        UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
                });
            retry.GetComponentInChildren<Text>().fontSize = 20;
            var quit = Btn(_resultPanel, "Quit", new Vector2(0.5f,0.5f), new Vector2(180,-240),
                new Vector2(300,80), "종료", MobileHudTheme.SecondaryButton, Application.Quit);
            quit.GetComponentInChildren<Text>().fontSize = 20;
        }

        // ═══════════════════════════════════════════════════════
        //  UI 헬퍼
        // ═══════════════════════════════════════════════════════
        private void SetInfo(string msg) { _mobileBattleHud?.SetInfo(msg); }

        private static void Paint(GameObject go, Color c)
        {
            var s = Shader.Find("Universal Render Pipeline/Lit")
                 ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                 ?? Shader.Find("Standard") ?? Shader.Find("Legacy Shaders/Diffuse");
            go.GetComponent<Renderer>().material = new Material(s) { color = c };
        }

        private GameObject NewFillPanel(GameObject parent, string name, Color bg)
        {
            var go = new GameObject(name); go.transform.SetParent(parent.transform, false);
            go.AddComponent<Image>().color = bg;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return go;
        }

        // stretch 방식 패널 (offsetMin/offsetMax)
        private GameObject NewAnchoredPanel(GameObject parent, string name,
            Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax, Color bg)
        {
            var go = new GameObject(name); go.transform.SetParent(parent.transform, false);
            go.AddComponent<Image>().color = bg;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
            return go;
        }

        private Text Lbl(GameObject parent, string name, Vector2 anchor,
            Vector2 pos, Vector2 size, string text, int fs, Color col)
        {
            var go = new GameObject(name); go.transform.SetParent(parent.transform, false);
            var t = go.AddComponent<Text>();
            t.font = _font; t.fontSize = fs; t.color = col; t.text = text; t.raycastTarget = false;
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return t;
        }

        private Button Btn(GameObject parent, string name, Vector2 anchor,
            Vector2 pos, Vector2 size, string label, Color bg, System.Action onClick)
        {
            var go = new GameObject(name); go.transform.SetParent(parent.transform, false);
            go.AddComponent<Image>().color = bg;
            var btn = go.AddComponent<Button>(); btn.onClick.AddListener(()=>onClick());
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = pos; rt.sizeDelta = size;

            // Keep the live affordability/selection color as an outer rim; reuse
            // the same painted metal as the mobile command bar for the button face.
            var chromeKey = name == "Quit" ? "button_red"
                : name == "StartBtn" || name == "SetupBtn" ? "button_gold" : "panel_dark";
            var chrome = MobileUiFactory.LoadChrome(chromeKey);
            if (chrome != null)
            {
                var face = new GameObject("PaintedFace");
                face.transform.SetParent(go.transform, false);
                var faceImage = face.AddComponent<Image>();
                faceImage.sprite = chrome;
                faceImage.type = Image.Type.Sliced;
                faceImage.raycastTarget = false;
                var faceRect = faceImage.rectTransform;
                faceRect.anchorMin = Vector2.zero; faceRect.anchorMax = Vector2.one;
                faceRect.offsetMin = new Vector2(3, 3); faceRect.offsetMax = new Vector2(-3, -3);
                btn.targetGraphic = faceImage;
                var states = btn.colors;
                states.normalColor = Color.white;
                states.highlightedColor = new Color(1f, .96f, .82f);
                states.pressedColor = new Color(.72f, .75f, .8f);
                states.disabledColor = new Color(.55f, .55f, .55f, .75f);
                btn.colors = states;
            }

            var tgo = new GameObject("L"); tgo.transform.SetParent(go.transform, false);
            var t = tgo.AddComponent<Text>();
            t.font = _font; t.text = label; t.fontSize = 14;
            t.color = Color.white; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            var trt = t.rectTransform;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(12, 5); trt.offsetMax = new Vector2(-12, -5);
            return btn;
        }

        private static string UnitArtKey(int i)
        {
            switch (i)
            {
                case 0: return "Units/knight";
                case 1: return "Units/archer";
                case 2: return "Units/mage";
                case 3: return "Units/knight";
                case 4: return "Units/cavalry";
                case 5: return "Units/siege";
                default: return null;
            }
        }

        private static string SpellArtKey(int i)
        {
            switch (i)
            {
                case 0: return "Icons/fireball";
                case 1: return "Icons/lightning";
                case 2: return "Icons/heal";
                case 3: return "Icons/freeze";
                case 4: return "Icons/rage";
                default: return null;
            }
        }

        private void AddLabelArt(Text label, string artKey, Vector2 anchoredPosition, Vector2 size)
        {
            if (label == null) return;
            var sprite = GeneratedArtLibrary.LoadSprite(artKey, 160f);
            if (sprite == null) return;

            var go = new GameObject("ResourceIcon");
            go.transform.SetParent(label.transform, false);
            var image = go.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;

            var rt = image.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = size;
        }

        private void AddButtonArt(Button button, string artKey, Vector2 anchoredPosition, Vector2 size, bool reserveLeftTextSpace)
        {
            if (button == null) return;
            var sprite = GeneratedArtLibrary.LoadSprite(artKey, 160f);
            if (sprite == null) return;

            var go = new GameObject("ArtIcon");
            go.transform.SetParent(button.transform, false);
            var image = go.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;

            var rt = image.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = size;

            if (!reserveLeftTextSpace) return;
            var label = button.GetComponentInChildren<Text>();
            if (label == null) return;
            label.alignment = TextAnchor.MiddleLeft;
            label.rectTransform.offsetMin = new Vector2(62f, 0f);
            label.rectTransform.offsetMax = new Vector2(-8f, 0f);
        }

        // ═══════════════════════════════════════════════════════
        //  수비 진형 구성
        // ═══════════════════════════════════════════════════════
        private void EnterDefenseSetup()
        {
            if (_defenseSetupActive) return;
            _defenseSetupActive  = true;
            _selectedPlaceBldg   = -1;
            _stagingCol = _stagingRow = 0;

            // 기본 기지: 성 + 자동 성벽
            _playerCastle = MakePlayerBuilding("PlayerCastle",
                new Vector3(-21f, 1.5f, 0f), 900,
                MobileVisualStyle.FriendlyBlue, new Vector3(4f, 3f, 4f));
            AddToonyDecoration("blue_banner", new Vector3(-18.5f, 0f, 2.9f), Vector3.one * 0.9f, 0f);
            AddToonyDecoration("blue_banner", new Vector3(-18.5f, 0f, -2.9f), Vector3.one * 0.9f, 0f);
            GenerateAutoWall(-10f, -8f, 8f);

            // 카메라를 플레이어 구역 중심으로 이동
            var cam = Camera.main;
            if (cam != null)
                cam.transform.SetPositionAndRotation(
                    new Vector3(-10f, 28f, -22f), Quaternion.Euler(50f, 0f, 0f));

            _prepPanel.SetActive(false);
            if (_dsHud != null) _dsHud.SetActive(true);

            RefreshDsGold();
            RefreshDsUnitBtns();
            RefreshDsSpecBtns();
            SetDsStatus("방어탑/성벽을 선택한 뒤 성벽 안쪽을 클릭해 배치  |  유닛 버튼으로 즉시 생산  |  우클릭: 배치 취소");
        }

        private void BuildDefenseSetupHud()
        {
            _dsHud = new GameObject("DefenseSetupHud");
            _dsHud.transform.SetParent(_canvas.transform, false);
            var rt = _dsHud.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;

            var a = new Vector2(0.5f, 1f);

            // ── 왼쪽 패널: 건물 배치 + 유닛 생산 ──────────────────────
            var left = NewAnchoredPanel(_dsHud, "DS_Left",
                new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(5f, 5f), new Vector2(222f, -5f),
                new Color(0.04f, 0.06f, 0.14f, 0.93f));

            Lbl(left, "Title", a, new Vector2(0f, -16f), new Vector2(212f, 28f),
                "수비 진형 구성", 16, Color.white);
            _dsGoldText = Lbl(left, "Gold", a, new Vector2(0f, -44f), new Vector2(212f, 22f),
                $"{_gold}", 14, Color.yellow);
            AddLabelArt(_dsGoldText, "Icons/gold", new Vector2(-36f, 0f), new Vector2(22f, 22f));

            // 건물 배치 팔레트
            Lbl(left, "BldgHdr", a, new Vector2(0f, -72f), new Vector2(212f, 18f),
                "── 건물 배치 ──", 11, new Color(0.7f, 0.85f, 1f));

            for (int i = 0; i < _placeDefs.Length; i++)
            {
                int idx = i;
                float py = -94f - i * 46f;
                var pb = Btn(left, $"Pal{i}", a, new Vector2(0f, py), new Vector2(208f, 42f),
                    $"{_placeDefs[i].label}  {_placeDefs[i].cost}G",
                    new Color(0.15f, 0.25f, 0.4f), () => SelectPlaceBldg(idx));
                _dsPalBtns[i] = pb;
                _dsPalLbls[i] = pb.GetComponentInChildren<Text>();
            }

            // 유닛 생산
            float uHdrY = -94f - _placeDefs.Length * 46f - 10f;
            Lbl(left, "UnitHdr", a, new Vector2(0f, uHdrY), new Vector2(212f, 18f),
                "── 유닛 생산 ──", 11, new Color(0.7f, 1f, 0.7f));

            float uStartY = uHdrY - 24f;
            for (int i = 0; i < Defs.Length; i++)
            {
                int idx = i;
                int col = i % 2, row = i / 2;
                float ux = col == 0 ? -52f : 52f;
                float uy = uStartY - row * 50f;
                var ub = Btn(left, $"DSUnit{i}", a, new Vector2(ux, uy), new Vector2(99f, 46f),
                    DsUnitLabel(i), new Color(0.12f, 0.22f, 0.38f), () => BuyUnitDefenseSetup(idx));
                _dsUnitBtns[i] = ub;
                _dsUnitLbls[i] = ub.GetComponentInChildren<Text>();
            }

            // 전투 시작 (하단 고정)
            Btn(left, "BattleStart", new Vector2(0.5f, 0f), new Vector2(0f, 8f),
                new Vector2(208f, 52f), "전투 시작 ▶",
                new Color(0.6f, 0.12f, 0.12f), EnterBattle);

            // ── 오른쪽 패널: 특수 건물 업그레이드 ─────────────────────
            var right = NewAnchoredPanel(_dsHud, "DS_Right",
                new Vector2(1f, 0f), new Vector2(1f, 1f),
                new Vector2(-222f, 5f), new Vector2(-5f, -5f),
                new Color(0.06f, 0.06f, 0.18f, 0.93f));

            Lbl(right, "SpecHdr", a, new Vector2(0f, -12f), new Vector2(208f, 24f),
                "── 특수 건물 업그레이드 ──", 13, new Color(0.95f, 0.85f, 0.5f));

            for (int i = 0; i < 6; i++)
            {
                int idx = i;
                float sy = -42f - i * 54f;
                var sb = Btn(right, $"DSSpec{i}", a, new Vector2(0f, sy), new Vector2(208f, 50f),
                    BuildSpecialBldgLabel((SpecialBuildingType)i),
                    SpecialBldgColor((SpecialBuildingType)i),
                    () => TryUpgradeSpecialBuildingDs(idx));
                _dsSpecBtns[i] = sb;
                _dsSpecLbls[i] = sb.GetComponentInChildren<Text>();
            }

            // ── 하단 상태 바 ───────────────────────────────────────────
            var bot = NewAnchoredPanel(_dsHud, "DS_Bot",
                new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(228f, 0f), new Vector2(-228f, 34f),
                new Color(0f, 0f, 0f, 0.6f));
            _dsStatusText = Lbl(bot, "Status", new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(800f, 30f), "", 13, new Color(0.9f, 0.9f, 0.7f));
            if (_dsStatusText != null) _dsStatusText.alignment = TextAnchor.MiddleCenter;

            _dsHud.SetActive(false);
        }

        private void SelectPlaceBldg(int idx)
        {
            _selectedPlaceBldg = (_selectedPlaceBldg == idx) ? -1 : idx;
            for (int i = 0; i < _dsPalBtns.Length; i++)
            {
                if (_dsPalBtns[i] == null) continue;
                bool sel = (i == _selectedPlaceBldg);
                _dsPalBtns[i].GetComponent<Image>().color = sel
                    ? new Color(0.4f, 0.55f, 1f)
                    : (_gold >= _placeDefs[i].cost ? new Color(0.15f, 0.25f, 0.4f) : new Color(0.22f, 0.22f, 0.26f));
            }
            SetDsStatus(_selectedPlaceBldg >= 0
                ? $"[{_placeDefs[_selectedPlaceBldg].label}] 선택됨 — 성벽 안쪽 클릭으로 배치  |  우클릭: 취소"
                : "선택 해제");
        }

        private void BuyUnitDefenseSetup(int idx)
        {
            bool locked = idx >= 4 && !BuildingEffectSystem.IsUnitUnlocked(idx) && !_unlocked.Contains(idx);
            int effCost = Mathf.RoundToInt(Defs[idx].cost * BuildingEffectSystem.GetCostMultiplier());
            if (locked || _gold < effCost) { SetDsStatus("골드 부족 또는 잠금 상태"); return; }
            _gold -= effCost;
            _roster[idx]++;

            // 성 뒤쪽 스테이징 구역에 즉시 배치
            float x = -19f - _stagingCol * 2.2f;
            float z = (_stagingRow - 2) * 2.4f;
            var ai = SpawnUnit(idx, true, new Vector3(x, 0f, z));
            ai.SetAwaitingOrders();
            _playerUnits.Add(ai);
            if (++_stagingRow >= 5) { _stagingRow = 0; _stagingCol++; }

            RefreshDsGold();
            RefreshDsUnitBtns();
            SetDsStatus($"{Defs[idx].name} 생산 완료 — 황색 링 유닛을 클릭 후 우클릭으로 이동/공격 명령 가능");
        }

        private void PlacePlayerTower(Vector3 hitPos)
        {
            hitPos.y = 1f;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "PTower_Custom";
            go.transform.position = hitPos;
            go.transform.localScale = new Vector3(1.5f, 2f, 1.5f);
            Paint(go, MobileVisualStyle.FriendlyBlue);
            AddTowerDecor(go, MobileVisualStyle.FriendlyBlue);
            ApplyBuildingVisual(go, "tower", "Buildings/tower", new Vector3(0f, 1.35f, -0.15f), new Vector2(3.0f, 3.0f), -1f, Vector3.one * 1.2f);
            var data = ScriptableObject.CreateInstance<BuildingData>();
            data.buildingName = "방어탑"; data.maxHp = 220;
            var b = go.AddComponent<Building>();
            b.Initialize(data, isPlayerBuilding: true);
            _allPlayerBuildings.Add(b);
            go.AddComponent<TestTowerAI>().Setup(isPlayer: true, range: 9f, dmg: 18, cooldown: 1.2f);
            SetDsStatus($"방어탑 배치 완료  |  남은 골드: {_gold}G");
        }

        private void PlacePlayerWall(Vector3 hitPos)
        {
            hitPos.y = 1f;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "PCustomWall";
            go.transform.position = hitPos;
            go.transform.localScale = new Vector3(0.8f, 2f, 2.3f);
            Paint(go, MobileVisualStyle.StoneWarm);
            AddWallCap(go);
            ApplyBuildingVisual(go, "wall", "Buildings/wall", new Vector3(0f, 1.2f, -0.15f), new Vector2(3.0f, 3.0f), -1f, Vector3.one * 1.15f);
            var data = ScriptableObject.CreateInstance<BuildingData>();
            data.buildingName = "성벽"; data.maxHp = 400;
            var b = go.AddComponent<Building>();
            b.Initialize(data, isPlayerBuilding: true);
            _allPlayerBuildings.Add(b);
            SetDsStatus($"성벽 배치 완료  |  남은 골드: {_gold}G");
        }

        private void TryUpgradeSpecialBuildingDs(int idx)
        {
            TryUpgradeSpecialBuilding(idx);
            RefreshDsGold();
            RefreshDsSpecBtns();
        }

        private void RefreshDsGold()
        {
            if (_dsGoldText != null) _dsGoldText.text = $"{_gold}";
        }

        private void RefreshDsUnitBtns()
        {
            for (int i = 0; i < Defs.Length; i++)
            {
                if (_dsUnitLbls[i] != null) _dsUnitLbls[i].text = DsUnitLabel(i);
                if (_dsUnitBtns[i] == null) continue;
                bool locked = i >= 4 && !BuildingEffectSystem.IsUnitUnlocked(i) && !_unlocked.Contains(i);
                int effCost = Mathf.RoundToInt(Defs[i].cost * BuildingEffectSystem.GetCostMultiplier());
                _dsUnitBtns[i].GetComponent<Image>().color = locked
                    ? new Color(0.2f, 0.12f, 0.12f)
                    : (_gold >= effCost ? new Color(0.12f, 0.22f, 0.38f) : new Color(0.22f, 0.22f, 0.26f));
            }
        }

        private void RefreshDsSpecBtns()
        {
            for (int i = 0; i < 6; i++)
            {
                var t = (SpecialBuildingType)i;
                if (_dsSpecLbls[i] != null) _dsSpecLbls[i].text  = BuildSpecialBldgLabel(t);
                if (_dsSpecBtns[i] != null) _dsSpecBtns[i].GetComponent<Image>().color = SpecialBldgColor(t);
            }
        }

        private void SetDsStatus(string msg)
        {
            if (_dsStatusText != null) _dsStatusText.text = msg;
        }

        private string DsUnitLabel(int i)
        {
            var d = Defs[i];
            bool locked = i >= 4 && !BuildingEffectSystem.IsUnitUnlocked(i) && !_unlocked.Contains(i);
            int effCost = Mathf.RoundToInt(d.cost * BuildingEffectSystem.GetCostMultiplier());
            string costStr = locked ? "잠금" : $"{effCost}G";
            return $"[{d.name}]\n{costStr} 보유:{_roster[i]}";
        }

        // ═══════════════════════════════════════════════════════
        //  마법 범위 표시기 & FOW 셀 추적
        // ═══════════════════════════════════════════════════════
        private void CreateSpellRangeCircle()
        {
            var go = new GameObject("SpellRangeCircle");
            _spellRangeCircle = go.AddComponent<LineRenderer>();
            _spellRangeCircle.useWorldSpace = true;
            _spellRangeCircle.loop         = true;
            _spellRangeCircle.positionCount = 48;
            _spellRangeCircle.startWidth   = 0.18f;
            _spellRangeCircle.endWidth     = 0.18f;
            var shader = Shader.Find("Universal Render Pipeline/Unlit")
                      ?? Shader.Find("Unlit/Color")
                      ?? Shader.Find("Standard");
            _spellRangeCircle.material = new Material(shader);
            go.SetActive(false);
        }

        private void UpdateSpellRangeCircle(Vector3 center, float radius, Color col)
        {
            if (_spellRangeCircle == null) return;
            _spellRangeCircle.gameObject.SetActive(true);
            center.y = 0.12f;
            int pts = _spellRangeCircle.positionCount;
            for (int i = 0; i < pts; i++)
            {
                float ang = i * 2f * Mathf.PI / pts;
                _spellRangeCircle.SetPosition(i,
                    center + new Vector3(Mathf.Cos(ang) * radius, 0f, Mathf.Sin(ang) * radius));
            }
            _spellRangeCircle.startColor = _spellRangeCircle.endColor = col;
            _spellRangeCircle.material.color = col;
        }

        private void HideSpellRangeCircle()
        {
            if (_spellRangeCircle != null) _spellRangeCircle.gameObject.SetActive(false);
        }

        /// <summary>마법별 범위 표시 반경. 0 = 전역 마법(원 미표시).</summary>
        private static float GetSpellIndicatorRadius(int si) => (SpellType)si switch
        {
            SpellType.Fireball  => 3f,
            SpellType.Lightning => 1.5f,
            SpellType.Heal      => 1.5f,
            SpellType.Freeze    => 0f,   // 전 적 — 전역
            SpellType.Rage      => 0f,   // 전 아군 — 전역
            _                   => 1f,
        };

        /// <summary>FOW: 해당 중심에서 반경 내 셀을 영구 공개 목록에 추가.</summary>
        private void MarkRevealed(Vector3 center, float radius)
        {
            int cr = Mathf.CeilToInt(radius / FowCellSize) + 1;
            int cx = Mathf.RoundToInt(center.x / FowCellSize);
            int cz = Mathf.RoundToInt(center.z / FowCellSize);
            float r2 = radius * radius;
            for (int dx = -cr; dx <= cr; dx++)
            for (int dz = -cr; dz <= cr; dz++)
            {
                float wx = (cx + dx) * FowCellSize - center.x;
                float wz = (cz + dz) * FowCellSize - center.z;
                if (wx * wx + wz * wz <= r2)
                    _revealedCells.Add(new Vector2Int(cx + dx, cz + dz));
            }
        }

        /// <summary>해당 위치가 과거에 한 번이라도 시야에 들어왔는지 확인.</summary>
        private bool IsAreaRevealed(Vector3 pos)
        {
            int cx = Mathf.RoundToInt(pos.x / FowCellSize);
            int cz = Mathf.RoundToInt(pos.z / FowCellSize);
            return _revealedCells.Contains(new Vector2Int(cx, cz));
        }
    }
}
