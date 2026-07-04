// Infinite Worlds - Loja de cosméticos (skins e pets).
// SEM PAY-TO-WIN: tudo aqui é visual ou conveniência; nada dá poder.
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Pets;
using InfiniteWorlds.Skins;

namespace InfiniteWorlds.UI
{
    public static class ShopUI
    {
        public static void Show(Transform canvas)
        {
            var content = OverlayUI.Create(canvas, "LOJA — SÓ COSMÉTICOS, NUNCA PODER");
            var list = UIFactory.ScrollList(content, Vector2.zero, Vector2.one, 100);

            UIFactory.Label(UIFactory.ListItem(list, 50, new Color(0, 0, 0, 0)),
                "— SKINS —", 28, Palette.UIAccent, Vector2.zero, Vector2.one);

            // Raiz do overlay (para fechar/reabrir após compra)
            var overlayRoot = content.parent.parent.gameObject;

            foreach (var skin in SkinSystem.All)
            {
                if (!skin.shopAvailable) continue;
                BuildRow(canvas, overlayRoot, list, skin.displayName, skin.rarity,
                    skin.priceCoins, skin.priceCrystals,
                    SkinSystem.IsUnlocked(skin.id),
                    () => SkinSystem.TryBuy(skin));
            }

            UIFactory.Label(UIFactory.ListItem(list, 50, new Color(0, 0, 0, 0)),
                "— PETS —", 28, Palette.UIAccent, Vector2.zero, Vector2.one);

            foreach (var pet in PetSystem.All)
            {
                if (!pet.shopAvailable) continue;
                BuildRow(canvas, overlayRoot, list, $"{pet.displayName} — {pet.abilityDescription}", pet.rarity,
                    pet.priceCoins, pet.priceCrystals,
                    PetSystem.IsUnlocked(pet.id),
                    () => PetSystem.TryBuy(pet));
            }
        }

        static void BuildRow(Transform canvas, GameObject overlayRoot, RectTransform list, string title, Rarity rarity,
            int coins, int crystals, bool owned, System.Func<bool> buy)
        {
            var item = UIFactory.ListItem(list, 100, Palette.UICard);

            // Faixa de raridade
            var stripe = UIFactory.Panel(item, new Vector2(0, 0), new Vector2(0, 1), Palette.RarityColor(rarity));
            stripe.sizeDelta = new Vector2(12, 0);
            stripe.anchoredPosition = new Vector2(6, 0);

            UIFactory.Label(item, title, 26, Color.white,
                new Vector2(0.03f, 0.5f), new Vector2(0.65f, 1f), TextAnchor.MiddleLeft);
            UIFactory.Label(item, Palette.RarityName(rarity), 22, Palette.RarityColor(rarity),
                new Vector2(0.03f, 0f), new Vector2(0.4f, 0.5f), TextAnchor.MiddleLeft);

            string price = crystals > 0 ? $"{crystals} cristais" : $"{coins} moedas";
            UIFactory.Label(item, price, 24, crystals > 0 ? Palette.Crystal : Palette.Gold,
                new Vector2(0.62f, 0f), new Vector2(0.82f, 1f), TextAnchor.MiddleRight);

            if (owned)
            {
                UIFactory.Label(item, "ADQUIRIDO ✓", 22, Palette.Play,
                    new Vector2(0.84f, 0f), new Vector2(1f, 1f));
            }
            else
            {
                UIFactory.ButtonRect(item, "COMPRAR",
                    new Vector2(0.84f, 0.2f), new Vector2(0.99f, 0.8f), Palette.Play, () =>
                    {
                        if (buy())
                        {
                            Toast.Show("Compra realizada! Equipe na Personalização.");
                            Object.Destroy(overlayRoot);
                            Show(canvas);
                        }
                        else
                        {
                            Toast.Show("Saldo insuficiente. Jogue fases e missões para ganhar mais!");
                            Sfx.Error();
                        }
                    }, 20);
            }
        }
    }
}
