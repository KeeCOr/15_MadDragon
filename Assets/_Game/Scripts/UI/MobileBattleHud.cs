using System;
using UnityEngine;
using UnityEngine.UI;

namespace MedievalRTS.UI
{
    public class MobileBattleHud
    {
        public enum CommandKind
        {
            Rally,
            Attack,
            Hold,
            Spells,
            Army,
            Tactics,
            Upgrades
        }

        private readonly GameObject _root;
        private readonly Font _font;
        private Text _timeStatus;
        private Text _objectiveStatus;
        private Text _rewardStatus;
        private Text _quickStatus;
        private Text _battleTotals;
        private Action<CommandKind> _commandHandler;

        public GameObject Root => _root;

        public MobileBattleHud(GameObject canvas, Font font)
        {
            _font = font;
            _root = new GameObject("MobileBattleHud");
            _root.transform.SetParent(canvas.transform, false);
            var rt = _root.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Build();
        }

        public void SetCommandHandler(Action<CommandKind> handler)
        {
            _commandHandler = handler;
        }

        public void SetVisible(bool visible)
        {
            _root.SetActive(visible);
        }

        public void SetInfo(string message) { _quickStatus.text = message; }

        public void RefreshTotals(int honor, int destroyedBuildings)
        {
            _battleTotals.text = $"보유 무공 {honor:n0}  ·  건물 파괴 {destroyedBuildings:n0}";
        }

        public void Refresh(int secondsRemaining, int targetHp, int earnedGold, int earnedHonor, bool defending = false)
        {
            var status = BattlePriorityModel.BuildHudStatus(secondsRemaining, targetHp, earnedGold, earnedHonor);
            _timeStatus.text = status.TimeText;
            _objectiveStatus.text = defending ? $"아군 성 체력  {Mathf.Max(0,targetHp):n0}" : status.ObjectiveText;
            _rewardStatus.text = status.RewardText;
            _timeStatus.color = status.TimeTone switch
            {
                BattleTimeTone.Critical => MobileHudTheme.Danger,
                BattleTimeTone.Warning => MobileHudTheme.Gold,
                _ => Color.white
            };
        }

        private void Build()
        {
            var top = MobileUiFactory.CreatePanel(_root, "TopStatus", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(12f, -88f), new Vector2(-12f, -12f), MobileHudTheme.PanelStrong);
            _timeStatus = MobileUiFactory.CreateLabel(top, "Time", _font, "TIME  --", MobileHudTheme.TopBarFont, Color.white, TextAnchor.MiddleLeft);
            _objectiveStatus = MobileUiFactory.CreateLabel(top, "Objective", _font, "OBJECTIVE  BASE HP  --", MobileHudTheme.TopBarFont, Color.white, TextAnchor.MiddleCenter);
            _rewardStatus = MobileUiFactory.CreateLabel(top, "Reward", _font, "REWARD  +0G  +0 HONOR", MobileHudTheme.TopBarFont, MobileHudTheme.Gold, TextAnchor.MiddleRight);
            SetTopZone(_timeStatus.rectTransform, 0f, 0.25f);
            SetTopZone(_objectiveStatus.rectTransform, 0.25f, 0.67f);
            SetTopZone(_rewardStatus.rectTransform, 0.67f, 1f);
            _battleTotals = MobileUiFactory.CreateLabel(top, "BattleTotals", _font, "보유 무공 0 · 건물 파괴 0", 16, new Color(.82f,.87f,.91f), TextAnchor.MiddleRight);
            _battleTotals.rectTransform.anchorMin = new Vector2(.5f,0);
            _battleTotals.rectTransform.anchorMax = new Vector2(1,.4f);
            _battleTotals.rectTransform.offsetMin = new Vector2(16,8); _battleTotals.rectTransform.offsetMax = new Vector2(-24,0);

            var bottom = MobileUiFactory.CreatePanel(_root, "QuickBar", Vector2.zero, new Vector2(1,0), new Vector2(12,12), new Vector2(-12,120), MobileHudTheme.PanelStrong);
            CreateCommandButton(bottom, "Rally", "대기 병력 선택", CommandKind.Rally, 0);
            CreateCommandButton(bottom, "Attack", "목표 공격", CommandKind.Attack, 1);
            CreateCommandButton(bottom, "Hold", "대기", CommandKind.Hold, 2);
            CreateCommandButton(bottom, "Army", "병력", CommandKind.Army, 3);
            CreateCommandButton(bottom, "Spells", "마법", CommandKind.Spells, 4);
            CreateCommandButton(bottom, "Tactics", "전술", CommandKind.Tactics, 5);
            CreateCommandButton(bottom, "Upgrades", "기지 개발", CommandKind.Upgrades, 6);
            _quickStatus = MobileUiFactory.CreateLabel(bottom, "Status", _font, "병력을 선택하고 목표를 지정하세요", 17, new Color(.9f,.89f,.77f), TextAnchor.MiddleLeft);
            MobileUiFactory.SetRect(_quickStatus.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(-48f, 24f));
        }

        private static void SetTopZone(RectTransform rect, float minX, float maxX)
        {
            rect.anchorMin = new Vector2(minX, .38f);
            rect.anchorMax = new Vector2(maxX, 1f);
            rect.offsetMin = new Vector2(24f, 0f);
            rect.offsetMax = new Vector2(-24f, -12f);
        }

        private void CreateCommandButton(GameObject parent, string name, string label, CommandKind command, int index)
        {
            var button = MobileUiFactory.CreateButton(parent, name, _font, label, command == CommandKind.Attack ? MobileHudTheme.PrimaryButton : MobileHudTheme.SecondaryButton, () => Activate(command));
            var rt = button.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(index / 7f,0); rt.anchorMax = new Vector2((index + 1) / 7f,0);
            rt.pivot = new Vector2(.5f,0);
            rt.offsetMin = new Vector2(index == 0 ? 20 : 5,10);
            rt.offsetMax = new Vector2(index == 6 ? -20 : -5,74);
            var text = button.GetComponentInChildren<Text>();
            text.resizeTextMinSize = 16;
            text.rectTransform.offsetMin = new Vector2(14,10); text.rectTransform.offsetMax = new Vector2(-14,-10);
        }

        private void Activate(CommandKind command)
        {
            _quickStatus.text = command switch
            {
                CommandKind.Rally => "명령 대기 병력을 선택합니다",
                CommandKind.Attack => "선택한 병력을 목표로 보냅니다",
                CommandKind.Hold => "선택한 병력을 대기시킵니다",
                CommandKind.Spells => "사용할 마법을 선택하세요",
                CommandKind.Army => "병력 종류를 선택하세요",
                CommandKind.Tactics => "대기 병력의 이동 방향을 선택하세요",
                CommandKind.Upgrades => "무공으로 기지를 개발하세요",
                _ => "명령 대기"
            };
            _commandHandler?.Invoke(command);
        }
    }
}
