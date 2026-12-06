using MedievalRTS.Economy;
using UnityEngine;
using UnityEngine.UI;

namespace MedievalRTS.UI
{
    public class BaseManagementScreen
    {
        private readonly GameObject _root;
        private readonly Font _font;
        private readonly System.Action _collectAll;
        private readonly System.Action _backToHub;
        private Text _status;

        public GameObject Root => _root;

        public BaseManagementScreen(GameObject canvas, Font font, System.Action collectAll, System.Action backToHub)
        {
            _font = font;
            _collectAll = collectAll;
            _backToHub = backToHub;
            _root = MobileUiFactory.CreatePanel(canvas, "BaseManagementScreen", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(.02f,.035f,.05f,.35f));
            Build();
        }

        public void SetVisible(bool visible)
        {
            _root.SetActive(visible);
        }

        public void Refresh(ResourceWallet owned, ResourceWallet stored, RaidForecast forecast, int headquartersLevel, int storageCapacity)
        {
            int storedGold = stored.Get(ResourceType.Gold);
            int storedLoss = forecast?.StoredLoss.Get(ResourceType.Gold) ?? 0;
            int ownedLoss = forecast?.OwnedLoss.Get(ResourceType.Gold) ?? 0;

            _status.text =
                $"기지 본부  Lv.{headquartersLevel}\n\n" +
                $"소지 골드  {owned.Get(ResourceType.Gold):n0}G\n\n" +
                $"보관 골드  {storedGold:n0} / {storageCapacity:n0}G\n\n" +
                $"예상 약탈 손실  {storedLoss + ownedLoss:n0}G";
        }

        private void Build()
        {
            var panel = MobileUiFactory.CreatePaintedPanel(_root, "Treasury", new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(-350,-230), new Vector2(350,250));
            _status = MobileUiFactory.CreateLabel(panel, "Status", _font, "", 24, Color.white, TextAnchor.UpperLeft);
            MobileUiFactory.SetRect(_status.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(580f, 360f));

            var collect = MobileUiFactory.CreateButton(_root, "CollectAll", _font, "보관 골드 수령", MobileHudTheme.Good, _collectAll);
            MobileUiFactory.SetRect(collect.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-140f, 92f), new Vector2(260,80));

            var back = MobileUiFactory.CreateButton(_root, "Back", _font, "지휘소로", MobileHudTheme.SecondaryButton, _backToHub, outlined: true);
            MobileUiFactory.SetRect(back.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(140f, 92f), new Vector2(260,80));
        }
    }
}
