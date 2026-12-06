using MedievalRTS.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace MedievalRTS.UI
{
    public class CampaignHubScreen
    {
        private readonly GameObject _root;
        private readonly Font _font;
        private readonly System.Action _startBattle;
        private readonly System.Action _openAttackPrep;
        private readonly System.Action _openBase;
        private Text _summary;
        private Text _resources;
        private Text _army;

        public GameObject Root => _root;

        public CampaignHubScreen(GameObject canvas, Font font, System.Action startBattle, System.Action openAttackPrep, System.Action openBase)
        {
            _font = font;
            _startBattle = startBattle;
            _openAttackPrep = openAttackPrep;
            _openBase = openBase;
            _root = MobileUiFactory.CreatePanel(canvas, "CampaignHubScreen", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(.02f,.035f,.05f,.18f));
            Build();
        }

        public void SetVisible(bool visible)
        {
            _root.SetActive(visible);
        }

        public void Refresh(ResourceWallet owned, ResourceWallet stored, RaidForecast forecast, string armySummary = "", bool defenseMode = false)
        {
            int storedGold = stored.Get(ResourceType.Gold);
            int ownedGold = owned.Get(ResourceType.Gold);
            int storedLoss = forecast?.StoredLoss.Get(ResourceType.Gold) ?? 0;
            int ownedLoss = forecast?.OwnedLoss.Get(ResourceType.Gold) ?? 0;

            _resources.text = $"골드  {ownedGold:n0}       무공  {owned.Get(ResourceType.Honor):n0}       별  {owned.Get(ResourceType.Stars):n0}";
            _summary.text = $"보관 골드  {storedGold:n0}G\n\n예상 약탈 손실\n보관분 {storedLoss:n0}G · 소지금 {ownedLoss:n0}G";
            _army.text = (defenseMode ? "수비 작전\n아군 성을 지키세요." : "공성 작전\n180초 안에 적 성을 점령하세요.") +
                "\n\n" + (string.IsNullOrEmpty(armySummary) || armySummary == "편성 병력 없음" ? "기본 출전 병력: 기사 3명" : armySummary);
        }

        private void Build()
        {
            var top = MobileUiFactory.CreatePanel(_root, "Resources", new Vector2(0,1), Vector2.one, new Vector2(24,-88), new Vector2(-24,-20), MobileHudTheme.PanelStrong);
            _resources = MobileUiFactory.CreateLabel(top, "Values", _font, "", 22, MobileHudTheme.Gold, TextAnchor.MiddleRight);
            _resources.rectTransform.offsetMin = new Vector2(220,16);
            _resources.rectTransform.offsetMax = new Vector2(-24,-16);
            var title = MobileUiFactory.CreateLabel(top, "Title", _font, "원정 지휘소", 24, Color.white, TextAnchor.MiddleLeft);
            title.rectTransform.anchorMax = new Vector2(.25f,1);
            title.rectTransform.offsetMin = new Vector2(24,12);

            var briefing = MobileUiFactory.CreatePaintedPanel(_root, "Briefing", new Vector2(0,0), new Vector2(0,1), new Vector2(24,144), new Vector2(420,-112));
            _army = MobileUiFactory.CreateLabel(briefing, "Army", _font, "", 22, Color.white, TextAnchor.UpperLeft);
            _army.rectTransform.anchorMin = new Vector2(0,.52f);
            _army.rectTransform.offsetMin = new Vector2(30,16); _army.rectTransform.offsetMax = new Vector2(-30,-28);
            _summary = MobileUiFactory.CreateLabel(briefing, "Summary", _font, "", 18, new Color(.85f,.88f,.9f), TextAnchor.UpperLeft);
            _summary.rectTransform.anchorMax = new Vector2(1,.49f);
            _summary.rectTransform.offsetMin = new Vector2(30,24); _summary.rectTransform.offsetMax = new Vector2(-30,0);

            var play = MobileUiFactory.CreateButton(_root, "Play", _font, "전투 시작", MobileHudTheme.Good, _startBattle);
            MobileUiFactory.SetRect(play.GetComponent<RectTransform>(), new Vector2(1,0), new Vector2(1,0), new Vector2(1,0), new Vector2(-24,28), new Vector2(292,88));
            play.GetComponentInChildren<Text>().fontSize = 26;

            var prep = MobileUiFactory.CreateButton(_root, "Prep", _font, "병력 준비", MobileHudTheme.PrimaryButton, _openAttackPrep);
            MobileUiFactory.SetRect(prep.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(24,28), new Vector2(192,80));

            var baseButton = MobileUiFactory.CreateButton(_root, "Base", _font, "기지 관리", MobileHudTheme.SecondaryButton, _openBase, outlined: true);
            MobileUiFactory.SetRect(baseButton.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(228,28), new Vector2(192,80));
        }
    }
}
