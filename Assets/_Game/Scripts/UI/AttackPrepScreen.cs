using UnityEngine;
using UnityEngine.UI;

namespace MedievalRTS.UI
{
    public class AttackPrepScreen
    {
        private readonly GameObject _root;
        private readonly Font _font;
        private readonly System.Action _startAttack;
        private readonly System.Action _editArmy;
        private readonly System.Action _openBase;
        private readonly System.Action _backToHub;
        private Text _squad, _spells, _intel;
        private Button _scoutButton;
        private Text _scoutLabel;

        public GameObject Root => _root;

        public AttackPrepScreen(GameObject canvas, Font font, System.Action startAttack, System.Action editArmy, System.Action openBase, System.Action backToHub, System.Action toggleScout)
        {
            _font = font;
            _startAttack = startAttack;
            _editArmy = editArmy;
            _openBase = openBase;
            _backToHub = backToHub;
            _root = MobileUiFactory.CreatePanel(canvas, "AttackPrepScreen", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(.02f,.035f,.05f,.35f));
            Build();
            _scoutButton = MobileUiFactory.CreateButton(_root, "ScoutRaid", _font, "정찰병 배정", MobileHudTheme.SecondaryButton, toggleScout, outlined: true);
            MobileUiFactory.SetRect(_scoutButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(300f, 176f), new Vector2(240,64));
            _scoutLabel = _scoutButton.GetComponentInChildren<Text>();
        }

        public void SetVisible(bool visible)
        {
            _root.SetActive(visible);
        }

        public void Refresh(string squadSummary, string spellSummary, string intelSummary)
        {
            _squad.text = "병력\n\n" + squadSummary;
            _spells.text = "마법\n\n" + spellSummary;
            _intel.text = "정찰 정보\n\n" + intelSummary;
        }

        public void RefreshScout(bool assigned, bool canAssign)
        {
            _scoutButton.interactable = assigned || canAssign;
            _scoutLabel.text = assigned ? "정찰병 복귀" : "정찰병 배정";
        }

        private void Build()
        {
            var panel = MobileUiFactory.CreatePaintedPanel(_root, "Briefing", new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(-480,-220), new Vector2(480,250));
            var title = MobileUiFactory.CreateLabel(panel, "Title", _font, "출전 준비", 28, Color.white, TextAnchor.UpperLeft);
            title.rectTransform.anchorMin = new Vector2(0,1); title.rectTransform.offsetMin = new Vector2(32,-72); title.rectTransform.offsetMax = new Vector2(-32,-24);
            _squad = CreateColumn(panel, "Squad", 0f, .33f);
            _spells = CreateColumn(panel, "Spells", .33f, .66f);
            _intel = CreateColumn(panel, "Intel", .66f, 1f);

            var start = MobileUiFactory.CreateButton(_root, "StartAttack", _font, "전투 시작", MobileHudTheme.Good, _startAttack);
            MobileUiFactory.SetRect(start.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 48f), new Vector2(240,80));

            var army = MobileUiFactory.CreateButton(_root, "Army", _font, "병력 편성", MobileHudTheme.SecondaryButton, _editArmy, outlined: true);
            MobileUiFactory.SetRect(army.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-270f, 48f), new Vector2(240,80));

            var baseButton = MobileUiFactory.CreateButton(_root, "Base", _font, "기지 관리", MobileHudTheme.SecondaryButton, _openBase, outlined: true);
            MobileUiFactory.SetRect(baseButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(270f, 48f), new Vector2(240,80));

            var hub = MobileUiFactory.CreateButton(_root, "Hub", _font, "지휘소", MobileHudTheme.SecondaryButton, _backToHub, outlined: true);
            MobileUiFactory.SetRect(hub.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -16f), new Vector2(144,64));
        }
        private Text CreateColumn(GameObject parent, string name, float left, float right)
        {
            var text = MobileUiFactory.CreateLabel(parent, name, _font, "", 20, Color.white, TextAnchor.UpperLeft);
            text.rectTransform.anchorMin = new Vector2(left,0);
            text.rectTransform.anchorMax = new Vector2(right,1);
            text.rectTransform.offsetMin = new Vector2(32,110);
            text.rectTransform.offsetMax = new Vector2(-24,-96);
            text.resizeTextMinSize = 17;
            return text;
        }
    }
}
