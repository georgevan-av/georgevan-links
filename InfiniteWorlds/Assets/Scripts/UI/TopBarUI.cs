// Infinite Worlds - Barra superior: nível, moedas, cristais e energia (padrão em vários menus).
using UnityEngine;
using UnityEngine.UI;
using InfiniteWorlds.Core;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Progression;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.UI
{
    public class TopBarUI : MonoBehaviour
    {
        Text _name, _coins, _crystals, _energy;

        public static TopBarUI Create(Transform canvas)
        {
            var bar = UIFactory.Panel(canvas, new Vector2(0, 1), new Vector2(1, 1),
                new Color(0, 0, 0, 0.35f));
            bar.sizeDelta = new Vector2(0, 76);
            bar.pivot = new Vector2(0.5f, 1);
            bar.anchoredPosition = Vector2.zero;

            var ui = bar.gameObject.AddComponent<TopBarUI>();
            ui.Build(bar);
            return ui;
        }

        void Build(RectTransform bar)
        {
            // Nome + nível (esquerda)
            _name = UIFactory.Label(bar, "", 26, Color.white,
                new Vector2(0, 0), new Vector2(0.3f, 1), TextAnchor.MiddleLeft,
                new Vector2(20, 0), Vector2.zero, FontStyle.Bold);

            // Chips de recursos (direita)
            _coins = Chip(bar, Palette.Gold, 0.52f, 0.66f);
            _crystals = Chip(bar, Palette.Crystal, 0.67f, 0.81f);
            _energy = Chip(bar, Palette.Energy, 0.82f, 0.96f);

            Refresh();
            GameEvents.CurrencyChanged += Refresh;
            GameEvents.XPChanged += Refresh;
        }

        Text Chip(RectTransform bar, Color color, float xMin, float xMax)
        {
            var chip = UIFactory.Panel(bar, new Vector2(xMin, 0.15f), new Vector2(xMax, 0.85f),
                new Color(0, 0, 0, 0.45f));
            var dot = UIFactory.Panel(chip, new Vector2(0, 0.25f), new Vector2(0, 0.75f), color);
            dot.sizeDelta = new Vector2(24, 0);
            dot.anchoredPosition = new Vector2(22, 0);
            return UIFactory.Label(chip, "0", 24, Color.white,
                new Vector2(0.2f, 0), new Vector2(1, 1), TextAnchor.MiddleLeft);
        }

        void OnDestroy()
        {
            GameEvents.CurrencyChanged -= Refresh;
            GameEvents.XPChanged -= Refresh;
        }

        public void Refresh()
        {
            var d = SaveSystem.Data;
            string name = string.IsNullOrEmpty(d.playerName) ? "Jogador" : d.playerName;
            _name.text = $"{name}  •  Nível {ProgressionSystem.AccountLevel}";
            _coins.text = CurrencyManager.Coins.ToString();
            _crystals.text = CurrencyManager.Crystals.ToString();
            _energy.text = $"{CurrencyManager.Energy}/{CurrencyManager.MaxEnergy}";
        }
    }
}
