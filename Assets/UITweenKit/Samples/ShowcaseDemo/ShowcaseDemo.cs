using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UITweenKit;

namespace UITweenKitSamples
{
    [RequireComponent(typeof(UIDocument))]
    public class ShowcaseDemo : MonoBehaviour
    {
        static readonly Color BgDeep = new Color(0.16f, 0.12f, 0.38f);
        static readonly Color BgGlowBlue = new Color(0.36f, 0.78f, 0.96f, 0.07f);
        static readonly Color BgGlowPink = new Color(0.95f, 0.45f, 0.75f, 0.06f);
        static readonly Color BgGlowWhite = new Color(1f, 1f, 1f, 0.05f);
        static readonly Color CardWhite = new Color(0.98f, 0.96f, 1f);
        static readonly Color CardShadow = new Color(0.75f, 0.70f, 0.88f);
        static readonly Color HeaderPink = new Color(0.94f, 0.45f, 0.66f);
        static readonly Color HeaderPinkDark = new Color(0.70f, 0.28f, 0.48f);
        static readonly Color NavBarColor = new Color(0.11f, 0.08f, 0.28f);
        static readonly Color PanelBorder = new Color(0.40f, 0.34f, 0.68f);
        static readonly Color Green = new Color(0.45f, 0.80f, 0.25f);
        static readonly Color GreenDark = new Color(0.28f, 0.55f, 0.14f);
        static readonly Color Gold = new Color(1f, 0.78f, 0.20f);
        static readonly Color GoldLight = new Color(1f, 0.92f, 0.60f);
        static readonly Color GoldDark = new Color(0.72f, 0.50f, 0.05f);
        static readonly Color Crystal = new Color(0.38f, 0.78f, 0.98f);
        static readonly Color CrystalDark = new Color(0.18f, 0.48f, 0.68f);
        static readonly Color Purple = new Color(0.62f, 0.38f, 0.92f);
        static readonly Color PurpleDark = new Color(0.40f, 0.22f, 0.62f);
        static readonly Color Red = new Color(0.95f, 0.34f, 0.40f);
        static readonly Color RedDark = new Color(0.65f, 0.18f, 0.24f);
        static readonly Color InkDark = new Color(0.35f, 0.26f, 0.50f);
        static readonly Color TextMain = new Color(1f, 1f, 1f);
        static readonly Color TextDim = new Color(0.72f, 0.68f, 0.90f);
        static readonly Color LockedGrey = new Color(0.45f, 0.44f, 0.58f);

        VisualElement _root;
        VisualElement _topBar;
        VisualElement _screenHost;
        VisualElement _navBar;
        VisualElement _homeScreen;
        VisualElement _levelsScreen;
        VisualElement _albumScreen;
        VisualElement _shopScreen;
        VisualElement _currentScreen;
        VisualElement _boosterOverlay;
        VisualElement _boosterCard;
        VisualElement _rewardOverlay;
        VisualElement _rewardCard;
        VisualElement _xpFill;
        Label _coinsLabel;
        Label _crystalsLabel;
        Label _toast;
        UITweenPlayer _boosterPlayer;
        readonly List<Button> _tabs = new List<Button>();
        readonly List<VisualElement> _confetti = new List<VisualElement>();
        int _coins = 2450;
        int _crystals = 38;
        bool _switching;

        void OnEnable()
        {
            _root = GetComponent<UIDocument>().rootVisualElement;
            _root.RegisterCallback<GeometryChangedEvent>(OnReady);
        }

        void OnReady(GeometryChangedEvent evt)
        {
            _root.UnregisterCallback<GeometryChangedEvent>(OnReady);
            BuildBackground();
            BuildTopBar();
            BuildScreens();
            BuildNavBar();
            BuildToast();
            BuildBoosterPopup();
            BuildRewardOverlay();
            SetupBoosterClip();
            PlayEntrance();
        }

        void BuildBackground()
        {
            _root.style.flexGrow = 1f;
            _root.style.backgroundColor = BgDeep;
            AddGlow(300f, BgGlowBlue, Length.Percent(6f), Length.Percent(10f), 3.4f);
            AddGlow(220f, BgGlowPink, Length.Percent(70f), Length.Percent(6f), 2.7f);
            AddGlow(360f, BgGlowWhite, Length.Percent(50f), Length.Percent(55f), 4.2f);
            AddGlow(150f, BgGlowPink, Length.Percent(14f), Length.Percent(64f), 2.1f);
            AddGlow(110f, BgGlowBlue, Length.Percent(84f), Length.Percent(68f), 1.9f);
        }

        void AddGlow(float size, Color color, Length left, Length top, float pulseDuration)
        {
            VisualElement glow = new VisualElement();
            glow.style.position = Position.Absolute;
            glow.style.width = size;
            glow.style.height = size;
            glow.style.left = left;
            glow.style.top = top;
            glow.style.backgroundColor = color;
            SetRadius(glow, size / 2f);
            glow.pickingMode = PickingMode.Ignore;
            _root.Add(glow);
            glow.TweenPulse(1.12f, pulseDuration);
        }

        void BuildTopBar()
        {
            _topBar = new VisualElement();
            _topBar.style.flexDirection = FlexDirection.Row;
            _topBar.style.justifyContent = Justify.SpaceBetween;
            _topBar.style.alignItems = Align.Center;
            _topBar.style.height = 68f;
            _topBar.style.paddingLeft = 16f;
            _topBar.style.paddingRight = 16f;
            _topBar.style.flexShrink = 0f;
            _root.Add(_topBar);

            VisualElement profile = new VisualElement();
            profile.style.flexDirection = FlexDirection.Row;
            profile.style.alignItems = Align.Center;
            _topBar.Add(profile);

            VisualElement avatar = new VisualElement();
            avatar.style.width = 46f;
            avatar.style.height = 46f;
            avatar.style.backgroundColor = Purple;
            SetRadius(avatar, 23f);
            SetBorder(avatar, 3f, GoldLight);
            avatar.style.alignItems = Align.Center;
            avatar.style.justifyContent = Justify.Center;
            profile.Add(avatar);
            avatar.Add(MakeLabel("K", 20f, TextMain, true));

            VisualElement level = new VisualElement();
            level.style.position = Position.Absolute;
            level.style.right = -5f;
            level.style.bottom = -5f;
            level.style.width = 22f;
            level.style.height = 22f;
            level.style.backgroundColor = Green;
            SetRadius(level, 11f);
            SetBorder(level, 2f, TextMain);
            level.style.alignItems = Align.Center;
            level.style.justifyContent = Justify.Center;
            avatar.Add(level);
            level.Add(MakeLabel("12", 10f, TextMain, true));

            VisualElement nameBlock = new VisualElement();
            nameBlock.style.marginLeft = 14f;
            profile.Add(nameBlock);
            nameBlock.Add(MakeLabel("Kira", 15f, TextMain, true));

            VisualElement xpBack = new VisualElement();
            xpBack.style.width = 116f;
            xpBack.style.height = 10f;
            xpBack.style.marginTop = 5f;
            xpBack.style.backgroundColor = new Color(0f, 0f, 0f, 0.4f);
            SetRadius(xpBack, 5f);
            xpBack.style.overflow = Overflow.Hidden;
            nameBlock.Add(xpBack);

            _xpFill = new VisualElement();
            _xpFill.style.width = 0f;
            _xpFill.style.height = 10f;
            _xpFill.style.backgroundColor = Gold;
            SetRadius(_xpFill, 5f);
            xpBack.Add(_xpFill);

            VisualElement wallet = new VisualElement();
            wallet.style.flexDirection = FlexDirection.Row;
            wallet.style.alignItems = Align.Center;
            _topBar.Add(wallet);

            _coinsLabel = AddCurrencyPill(wallet, Gold, GoldDark, "$", _coins.ToString());
            _crystalsLabel = AddCurrencyPill(wallet, Crystal, CrystalDark, "\u25c6", _crystals.ToString());
        }

        Label AddCurrencyPill(VisualElement parent, Color iconColor, Color iconInk, string symbol, string amount)
        {
            VisualElement pill = new VisualElement();
            pill.style.flexDirection = FlexDirection.Row;
            pill.style.alignItems = Align.Center;
            pill.style.height = 32f;
            pill.style.backgroundColor = new Color(0f, 0f, 0f, 0.38f);
            SetRadius(pill, 16f);
            pill.style.marginLeft = 10f;
            pill.style.paddingLeft = 4f;
            pill.style.paddingRight = 4f;
            parent.Add(pill);

            VisualElement icon = new VisualElement();
            icon.style.width = 26f;
            icon.style.height = 26f;
            icon.style.backgroundColor = iconColor;
            SetRadius(icon, 13f);
            SetBorder(icon, 2f, new Color(1f, 1f, 1f, 0.7f));
            icon.style.alignItems = Align.Center;
            icon.style.justifyContent = Justify.Center;
            pill.Add(icon);
            icon.Add(MakeLabel(symbol, 13f, iconInk, true));

            Label amountLabel = MakeLabel(amount, 14f, TextMain, true);
            amountLabel.style.marginLeft = 7f;
            amountLabel.style.marginRight = 7f;
            amountLabel.style.minWidth = 36f;
            pill.Add(amountLabel);

            Button plus = new Button(() =>
            {
                ShowScreen(_shopScreen, _tabs[3]);
                amountLabel.TweenPunchScale(0.3f, 0.35f);
            });
            plus.text = "+";
            plus.style.width = 24f;
            plus.style.height = 24f;
            plus.style.fontSize = 15f;
            plus.style.backgroundColor = Green;
            plus.style.color = TextMain;
            SetRadius(plus, 12f);
            SetBorder(plus, 0f, Green);
            plus.style.unityFontStyleAndWeight = FontStyle.Bold;
            pill.Add(plus);
            HookPress(plus);
            return amountLabel;
        }

        void BuildScreens()
        {
            _screenHost = new VisualElement();
            _screenHost.style.flexGrow = 1f;
            _root.Add(_screenHost);

            _homeScreen = BuildHomeScreen();
            _levelsScreen = BuildLevelsScreen();
            _albumScreen = BuildAlbumScreen();
            _shopScreen = BuildShopScreen();
            _currentScreen = _homeScreen;
        }

        VisualElement NewScreen()
        {
            VisualElement screen = new VisualElement();
            screen.style.position = Position.Absolute;
            screen.style.left = 0f;
            screen.style.top = 0f;
            screen.style.right = 0f;
            screen.style.bottom = 0f;
            screen.style.alignItems = Align.Center;
            screen.style.justifyContent = Justify.Center;
            screen.style.display = DisplayStyle.None;
            _screenHost.Add(screen);
            return screen;
        }

        VisualElement BuildHomeScreen()
        {
            VisualElement screen = NewScreen();
            screen.style.display = DisplayStyle.Flex;

            VisualElement logoBlock = new VisualElement();
            logoBlock.style.alignItems = Align.Center;
            screen.Add(logoBlock);

            VisualElement logoRow = new VisualElement();
            logoRow.style.flexDirection = FlexDirection.Row;
            logoBlock.Add(logoRow);
            Label sky = MakeLabel("SKY", 54f, TextMain, true);
            sky.style.letterSpacing = 5f;
            logoRow.Add(sky);
            Label dash = MakeLabel("DASH", 54f, Gold, true);
            dash.style.letterSpacing = 5f;
            dash.style.marginLeft = 12f;
            logoRow.Add(dash);

            VisualElement season = new VisualElement();
            season.style.backgroundColor = Purple;
            SetRadius(season, 11f);
            SetBorder(season, 2f, new Color(1f, 1f, 1f, 0.35f));
            season.style.paddingLeft = 14f;
            season.style.paddingRight = 14f;
            season.style.paddingTop = 4f;
            season.style.paddingBottom = 4f;
            season.style.marginTop = 8f;
            logoBlock.Add(season);
            Label seasonLabel = MakeLabel("SEASON 3", 12f, TextMain, true);
            seasonLabel.style.letterSpacing = 3f;
            season.Add(seasonLabel);

            Button play = MakeBigButton("PLAY", Green, GreenDark, 240f, 66f, 26f, OpenBoosterPopup);
            play.style.marginTop = 44f;
            screen.Add(play);
            play.TweenPulse(1.04f, 1.5f);

            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.marginTop = 26f;
            screen.Add(row);
            row.Add(MakeSmallButton("LEVELS", Crystal, CrystalDark, () => ShowScreen(_levelsScreen, _tabs[1])));
            row.Add(MakeSmallButton("ALBUM", Purple, PurpleDark, () => ShowScreen(_albumScreen, _tabs[2])));
            row.Add(MakeSmallButton("SHOP", Gold, GoldDark, () => ShowScreen(_shopScreen, _tabs[3])));

            Button gift = new Button(() => ShowReward());
            gift.text = "GIFT";
            gift.style.position = Position.Absolute;
            gift.style.left = 22f;
            gift.style.bottom = 24f;
            gift.style.width = 68f;
            gift.style.height = 68f;
            gift.style.backgroundColor = Red;
            gift.style.color = TextMain;
            gift.style.fontSize = 14f;
            gift.style.unityFontStyleAndWeight = FontStyle.Bold;
            SetRadius(gift, 34f);
            SetBorder(gift, 0f, Red);
            gift.style.borderBottomWidth = 5f;
            gift.style.borderBottomColor = RedDark;
            screen.Add(gift);
            HookPress(gift);
            gift.TweenPulse(1.09f, 1.1f);

            VisualElement badge = new VisualElement();
            badge.style.position = Position.Absolute;
            badge.style.right = -4f;
            badge.style.top = -4f;
            badge.style.width = 22f;
            badge.style.height = 22f;
            badge.style.backgroundColor = Gold;
            SetRadius(badge, 11f);
            SetBorder(badge, 2f, TextMain);
            badge.style.alignItems = Align.Center;
            badge.style.justifyContent = Justify.Center;
            gift.Add(badge);
            badge.Add(MakeLabel("1", 11f, new Color(0.35f, 0.22f, 0f), true));

            return screen;
        }

        VisualElement BuildLevelsScreen()
        {
            VisualElement screen = NewScreen();

            Label title = MakeLabel("LEVEL ROAD", 24f, TextMain, true);
            title.style.letterSpacing = 3f;
            title.style.marginBottom = 18f;
            screen.Add(title);

            VisualElement track = new VisualElement();
            track.style.alignItems = Align.Center;
            screen.Add(track);

            AddLevelNode(track, 15, false, false, "\u25c6 100");
            AddLevelNode(track, 14, false, false, "");
            AddLevelNode(track, 13, false, true, "$ 250");
            AddLevelNode(track, 12, true, false, "");
            AddLevelNode(track, 11, true, false, "");

            return screen;
        }

        void AddLevelNode(VisualElement track, int number, bool done, bool current, string reward)
        {
            if (track.childCount > 0)
            {
                VisualElement link = new VisualElement();
                link.style.width = 6f;
                link.style.height = 22f;
                link.style.backgroundColor = new Color(1f, 1f, 1f, 0.18f);
                SetRadius(link, 3f);
                track.Add(link);
            }

            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            track.Add(row);

            Color fill = done ? Green : current ? Gold : new Color(0.30f, 0.27f, 0.50f);
            Color ink = done || current ? TextMain : LockedGrey;

            Button node = new Button(() =>
            {
                if (current)
                {
                    OpenBoosterPopup();
                }
            });
            node.text = done ? "\u2713" : number.ToString();
            node.style.width = 58f;
            node.style.height = 58f;
            node.style.fontSize = done ? 24f : 20f;
            node.style.unityFontStyleAndWeight = FontStyle.Bold;
            node.style.color = ink;
            node.style.backgroundColor = fill;
            SetRadius(node, 29f);
            SetBorder(node, 3f, current ? GoldLight : new Color(1f, 1f, 1f, 0.25f));
            row.Add(node);
            HookPress(node);
            if (current)
            {
                node.TweenPulse(1.1f, 1f);
            }

            if (!string.IsNullOrEmpty(reward))
            {
                VisualElement pill = new VisualElement();
                pill.style.backgroundColor = new Color(0f, 0f, 0f, 0.38f);
                SetRadius(pill, 12f);
                pill.style.paddingLeft = 10f;
                pill.style.paddingRight = 10f;
                pill.style.paddingTop = 4f;
                pill.style.paddingBottom = 4f;
                pill.style.marginLeft = 12f;
                row.Add(pill);
                pill.Add(MakeLabel(reward, 12f, GoldLight, true));
            }
        }

        VisualElement BuildAlbumScreen()
        {
            VisualElement screen = NewScreen();

            Label title = MakeLabel("WORLD ALBUM", 24f, TextMain, true);
            title.style.letterSpacing = 3f;
            screen.Add(title);

            VisualElement progressRow = new VisualElement();
            progressRow.style.flexDirection = FlexDirection.Row;
            progressRow.style.alignItems = Align.Center;
            progressRow.style.marginTop = 10f;
            progressRow.style.marginBottom = 16f;
            screen.Add(progressRow);
            VisualElement barBack = new VisualElement();
            barBack.style.width = 200f;
            barBack.style.height = 12f;
            barBack.style.backgroundColor = new Color(0f, 0f, 0f, 0.4f);
            SetRadius(barBack, 6f);
            barBack.style.overflow = Overflow.Hidden;
            progressRow.Add(barBack);
            VisualElement barFill = new VisualElement();
            barFill.style.width = 68f;
            barFill.style.height = 12f;
            barFill.style.backgroundColor = Green;
            SetRadius(barFill, 6f);
            barBack.Add(barFill);
            Label percent = MakeLabel("34%", 13f, TextMain, true);
            percent.style.marginLeft = 10f;
            progressRow.Add(percent);

            string[] names = { "France", "Italy", "Brazil", "China", "USA", "UK", "Japan", "Australia", "Mexico" };
            Color[] colors = { Crystal, Green, Gold, Red, Purple, Crystal, HeaderPink, Gold, Green };
            int[] progress = { 10, 7, 5, 0, 10, 8, 5, 10, 2 };
            bool[] fresh = { false, false, true, false, false, false, true, false, false };

            VisualElement grid = null;
            for (int i = 0; i < names.Length; i++)
            {
                if (i % 3 == 0)
                {
                    grid = new VisualElement();
                    grid.style.flexDirection = FlexDirection.Row;
                    screen.Add(grid);
                }
                grid.Add(MakeAlbumCard(names[i], colors[i], progress[i], fresh[i]));
            }

            return screen;
        }

        VisualElement MakeAlbumCard(string name, Color color, int progress, bool fresh)
        {
            Button card = new Button(() => ShowToast(name + ": " + progress + "/10 collected"));
            card.text = "";
            card.style.width = 104f;
            card.style.height = 118f;
            card.style.marginLeft = 5f;
            card.style.marginRight = 5f;
            card.style.marginBottom = 10f;
            card.style.backgroundColor = new Color(1f, 1f, 1f, 0.10f);
            SetRadius(card, 14f);
            SetBorder(card, 1f, PanelBorder);
            card.style.alignItems = Align.Center;
            card.style.paddingTop = 10f;
            HookPress(card);

            VisualElement icon = new VisualElement();
            icon.style.width = 52f;
            icon.style.height = 52f;
            icon.style.backgroundColor = color;
            SetRadius(icon, 26f);
            SetBorder(icon, 3f, new Color(1f, 1f, 1f, 0.8f));
            icon.style.alignItems = Align.Center;
            icon.style.justifyContent = Justify.Center;
            card.Add(icon);
            icon.Add(MakeLabel(name.Substring(0, 1), 22f, TextMain, true));

            Label nameLabel = MakeLabel(name, 12f, TextMain, true);
            nameLabel.style.marginTop = 6f;
            card.Add(nameLabel);

            if (progress >= 10)
            {
                Label doneMark = MakeLabel("\u2713", 15f, Green, true);
                doneMark.style.marginTop = 3f;
                card.Add(doneMark);
            }
            else
            {
                VisualElement miniBack = new VisualElement();
                miniBack.style.width = 64f;
                miniBack.style.height = 8f;
                miniBack.style.marginTop = 7f;
                miniBack.style.backgroundColor = new Color(0f, 0f, 0f, 0.4f);
                SetRadius(miniBack, 4f);
                miniBack.style.overflow = Overflow.Hidden;
                card.Add(miniBack);
                VisualElement miniFill = new VisualElement();
                miniFill.style.width = 64f * progress / 10f;
                miniFill.style.height = 8f;
                miniFill.style.backgroundColor = Gold;
                SetRadius(miniFill, 4f);
                miniBack.Add(miniFill);
            }

            if (fresh)
            {
                VisualElement badge = new VisualElement();
                badge.style.position = Position.Absolute;
                badge.style.right = 4f;
                badge.style.top = 4f;
                badge.style.backgroundColor = Gold;
                SetRadius(badge, 8f);
                badge.style.paddingLeft = 7f;
                badge.style.paddingRight = 7f;
                badge.style.paddingTop = 2f;
                badge.style.paddingBottom = 2f;
                card.Add(badge);
                badge.Add(MakeLabel("NEW", 9f, new Color(0.35f, 0.22f, 0f), true));
                badge.TweenPulse(1.12f, 0.9f);
            }

            return card;
        }

        VisualElement BuildShopScreen()
        {
            VisualElement screen = NewScreen();

            Label title = MakeLabel("SHOP", 24f, TextMain, true);
            title.style.letterSpacing = 4f;
            title.style.marginBottom = 20f;
            screen.Add(title);

            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            screen.Add(row);

            row.Add(MakeShopCard("COINS", "$", Gold, GoldDark, "\u00d7 500", "\u25c6 20", () => GrantCoins(500)));
            row.Add(MakeShopCard("ROCKETS", "\u25b2", Red, RedDark, "\u00d7 3", "\u25c6 12", () => ShowToast("Rockets added!")));
            row.Add(MakeShopCard("BUNDLE", "\u2605", Purple, PurpleDark, "MEGA", "\u25c6 45", () => GrantCoins(1500)));

            return screen;
        }

        VisualElement MakeShopCard(string name, string symbol, Color color, Color shadow, string amount, string price, System.Action onBuy)
        {
            VisualElement card = new VisualElement();
            card.style.width = 128f;
            card.style.height = 190f;
            card.style.marginLeft = 8f;
            card.style.marginRight = 8f;
            card.style.backgroundColor = new Color(1f, 1f, 1f, 0.10f);
            SetRadius(card, 16f);
            SetBorder(card, 1f, PanelBorder);
            card.style.alignItems = Align.Center;
            card.style.paddingTop = 14f;

            card.Add(MakeLabel(name, 13f, TextMain, true));

            VisualElement icon = new VisualElement();
            icon.style.width = 62f;
            icon.style.height = 62f;
            icon.style.marginTop = 10f;
            icon.style.backgroundColor = color;
            SetRadius(icon, 31f);
            SetBorder(icon, 3f, new Color(1f, 1f, 1f, 0.8f));
            icon.style.alignItems = Align.Center;
            icon.style.justifyContent = Justify.Center;
            card.Add(icon);
            icon.Add(MakeLabel(symbol, 26f, TextMain, true));
            icon.TweenPulse(1.06f, 1.4f);

            Label amountLabel = MakeLabel(amount, 14f, GoldLight, true);
            amountLabel.style.marginTop = 8f;
            card.Add(amountLabel);

            Button buy = MakeBigButton(price, Green, GreenDark, 96f, 36f, 14f, () =>
            {
                onBuy();
            });
            buy.style.marginTop = 12f;
            card.Add(buy);

            return card;
        }

        void GrantCoins(int amount)
        {
            _coins += amount;
            _coinsLabel.text = _coins.ToString();
            _coinsLabel.TweenPunchScale(0.4f, 0.4f);
            _coinsLabel.TweenFlash(Gold, 0.3f);
            ShowToast("+" + amount + " coins!");
        }

        void BuildNavBar()
        {
            _navBar = new VisualElement();
            _navBar.style.flexDirection = FlexDirection.Row;
            _navBar.style.height = 66f;
            _navBar.style.flexShrink = 0f;
            _navBar.style.backgroundColor = NavBarColor;
            _navBar.style.borderTopWidth = 1f;
            _navBar.style.borderTopColor = PanelBorder;
            _root.Add(_navBar);

            AddTab("HOME", _homeScreen);
            AddTab("LEVELS", _levelsScreen);
            AddTab("ALBUM", _albumScreen);
            AddTab("SHOP", _shopScreen);
            SetTabVisual(_tabs[0], true);
        }

        void AddTab(string text, VisualElement screen)
        {
            Button tab = new Button();
            tab.text = text;
            tab.style.flexGrow = 1f;
            tab.style.backgroundColor = new Color(0f, 0f, 0f, 0f);
            SetBorder(tab, 0f, NavBarColor);
            tab.style.fontSize = 13f;
            tab.style.letterSpacing = 1f;
            tab.style.unityFontStyleAndWeight = FontStyle.Bold;
            tab.style.borderTopWidth = 3f;
            _navBar.Add(tab);
            _tabs.Add(tab);
            tab.clicked += () => ShowScreen(screen, tab);
            SetTabVisual(tab, false);
        }

        void SetTabVisual(Button tab, bool active)
        {
            tab.style.color = active ? Gold : TextDim;
            tab.style.borderTopColor = active ? Gold : new Color(0f, 0f, 0f, 0f);
        }

        void ShowScreen(VisualElement screen, Button tab)
        {
            if (_switching || screen == _currentScreen)
            {
                return;
            }
            _switching = true;
            for (int i = 0; i < _tabs.Count; i++)
            {
                SetTabVisual(_tabs[i], _tabs[i] == tab);
            }
            tab.TweenPunchScale(0.18f, 0.3f);

            VisualElement old = _currentScreen;
            _currentScreen = screen;
            old.TweenFadeOut(0.14f).OnComplete(() =>
            {
                old.style.display = DisplayStyle.None;
                screen.style.display = DisplayStyle.Flex;
                screen.style.opacity = 1f;
                AnimateScreenIn(screen);
                _switching = false;
            });
        }

        void AnimateScreenIn(VisualElement screen)
        {
            screen.TweenMoveX(0f, 0.28f).From(50f).SetEase(Ease.OutCubic);
            int delay = 0;
            for (int i = 0; i < screen.childCount; i++)
            {
                VisualElement child = screen[i];
                child.TweenFadeIn(0.22f).SetDelay(delay * 0.05f);
                child.TweenMoveY(0f, 0.28f).From(26f).SetEase(Ease.OutCubic).SetDelay(delay * 0.05f);
                delay++;
            }
        }

        void BuildToast()
        {
            _toast = MakeLabel("", 14f, InkDark, true);
            _toast.style.position = Position.Absolute;
            _toast.style.top = 80f;
            _toast.style.alignSelf = Align.Center;
            _toast.style.backgroundColor = CardWhite;
            SetRadius(_toast, 10f);
            _toast.style.borderBottomWidth = 3f;
            _toast.style.borderBottomColor = CardShadow;
            _toast.style.paddingLeft = 20f;
            _toast.style.paddingRight = 20f;
            _toast.style.paddingTop = 10f;
            _toast.style.paddingBottom = 10f;
            _toast.style.opacity = 0f;
            _toast.pickingMode = PickingMode.Ignore;
            _root.Add(_toast);
        }

        void BuildBoosterPopup()
        {
            _boosterOverlay = MakeOverlay();

            _boosterCard = new VisualElement();
            _boosterCard.name = "BoosterCard";
            _boosterCard.style.width = 300f;
            _boosterCard.style.backgroundColor = CardWhite;
            SetRadius(_boosterCard, 20f);
            _boosterCard.style.borderBottomWidth = 5f;
            _boosterCard.style.borderBottomColor = CardShadow;
            _boosterCard.style.alignItems = Align.Center;
            _boosterCard.style.paddingBottom = 22f;
            _boosterOverlay.Add(_boosterCard);

            VisualElement header = new VisualElement();
            header.style.backgroundColor = HeaderPink;
            SetRadius(header, 14f);
            header.style.borderBottomWidth = 4f;
            header.style.borderBottomColor = HeaderPinkDark;
            header.style.paddingLeft = 34f;
            header.style.paddingRight = 34f;
            header.style.paddingTop = 9f;
            header.style.paddingBottom = 9f;
            header.style.marginTop = -18f;
            _boosterCard.Add(header);
            Label headerLabel = MakeLabel("Level 13", 20f, TextMain, true);
            header.Add(headerLabel);

            Label select = MakeLabel("Select Boosters:", 15f, InkDark, true);
            select.style.marginTop = 18f;
            _boosterCard.Add(select);

            VisualElement boosters = new VisualElement();
            boosters.style.flexDirection = FlexDirection.Row;
            boosters.style.marginTop = 14f;
            _boosterCard.Add(boosters);
            AddBooster(boosters, "\u2665", HeaderPink);
            AddBooster(boosters, "\u2618", Green);
            AddBooster(boosters, "\u2605", Purple);

            Button playLevel = MakeBigButton("Play", Green, GreenDark, 170f, 50f, 20f, StartLevel);
            playLevel.style.marginTop = 20f;
            _boosterCard.Add(playLevel);

            Button close = new Button(() => HideOverlay(_boosterOverlay));
            close.text = "\u2715";
            close.style.position = Position.Absolute;
            close.style.right = -8f;
            close.style.top = -8f;
            close.style.width = 32f;
            close.style.height = 32f;
            close.style.fontSize = 14f;
            close.style.backgroundColor = Red;
            close.style.color = TextMain;
            close.style.unityFontStyleAndWeight = FontStyle.Bold;
            SetRadius(close, 16f);
            SetBorder(close, 2f, TextMain);
            _boosterCard.Add(close);
            HookPress(close);
        }

        void AddBooster(VisualElement parent, string symbol, Color color)
        {
            Button booster = new Button();
            booster.text = symbol;
            booster.style.width = 58f;
            booster.style.height = 58f;
            booster.style.marginLeft = 8f;
            booster.style.marginRight = 8f;
            booster.style.fontSize = 24f;
            booster.style.color = TextMain;
            booster.style.backgroundColor = color;
            SetRadius(booster, 29f);
            SetBorder(booster, 3f, new Color(1f, 1f, 1f, 0.85f));
            parent.Add(booster);
            HookPress(booster);
            bool selected = false;
            booster.clicked += () =>
            {
                selected = !selected;
                booster.TweenPunchScale(0.3f, 0.35f);
                booster.style.borderLeftColor = selected ? Gold : new Color(1f, 1f, 1f, 0.85f);
                booster.style.borderRightColor = selected ? Gold : new Color(1f, 1f, 1f, 0.85f);
                booster.style.borderTopColor = selected ? Gold : new Color(1f, 1f, 1f, 0.85f);
                booster.style.borderBottomColor = selected ? Gold : new Color(1f, 1f, 1f, 0.85f);
            };
        }

        void BuildRewardOverlay()
        {
            _rewardOverlay = MakeOverlay();

            for (int i = 0; i < 16; i++)
            {
                VisualElement piece = new VisualElement();
                piece.style.position = Position.Absolute;
                piece.style.width = 10f;
                piece.style.height = 16f;
                Color[] palette = { Gold, HeaderPink, Crystal, Green, TextMain };
                piece.style.backgroundColor = palette[i % palette.Length];
                SetRadius(piece, 3f);
                piece.style.left = Length.Percent(8f + i * 5.5f);
                piece.style.top = -30f;
                piece.pickingMode = PickingMode.Ignore;
                _rewardOverlay.Add(piece);
                _confetti.Add(piece);
            }

            _rewardCard = new VisualElement();
            _rewardCard.style.alignItems = Align.Center;
            _rewardOverlay.Add(_rewardCard);

            Label title = MakeLabel("YOU WON!", 30f, Gold, true);
            title.style.letterSpacing = 4f;
            _rewardCard.Add(title);

            VisualElement rewards = new VisualElement();
            rewards.style.flexDirection = FlexDirection.Row;
            rewards.style.marginTop = 18f;
            _rewardCard.Add(rewards);
            AddRewardIcon(rewards, "$", Gold, "200");
            AddRewardIcon(rewards, "\u25b2", Red, "\u00d73");
            AddRewardIcon(rewards, "\u25c6", Crystal, "\u00d75");

            VisualElement chest = new VisualElement();
            chest.style.marginTop = 24f;
            chest.style.alignItems = Align.Center;
            _rewardCard.Add(chest);
            VisualElement lid = new VisualElement();
            lid.style.width = 120f;
            lid.style.height = 34f;
            lid.style.backgroundColor = Gold;
            SetRadius(lid, 12f);
            SetBorder(lid, 3f, GoldDark);
            chest.Add(lid);
            VisualElement body = new VisualElement();
            body.style.width = 108f;
            body.style.height = 56f;
            body.style.marginTop = -6f;
            body.style.backgroundColor = new Color(0.85f, 0.60f, 0.12f);
            SetRadius(body, 10f);
            SetBorder(body, 3f, GoldDark);
            body.style.alignItems = Align.Center;
            body.style.justifyContent = Justify.Center;
            chest.Add(body);
            VisualElement lockPlate = new VisualElement();
            lockPlate.style.width = 22f;
            lockPlate.style.height = 26f;
            lockPlate.style.backgroundColor = GoldLight;
            SetRadius(lockPlate, 6f);
            body.Add(lockPlate);
            chest.TweenPulse(1.05f, 1.2f);

            Button collect = MakeBigButton("Collect!", Green, GreenDark, 190f, 54f, 20f, CollectReward);
            collect.style.marginTop = 26f;
            _rewardCard.Add(collect);
        }

        void AddRewardIcon(VisualElement parent, string symbol, Color color, string amount)
        {
            VisualElement block = new VisualElement();
            block.style.alignItems = Align.Center;
            block.style.marginLeft = 12f;
            block.style.marginRight = 12f;
            parent.Add(block);

            VisualElement icon = new VisualElement();
            icon.style.width = 60f;
            icon.style.height = 60f;
            icon.style.backgroundColor = color;
            SetRadius(icon, 30f);
            SetBorder(icon, 3f, new Color(1f, 1f, 1f, 0.85f));
            icon.style.alignItems = Align.Center;
            icon.style.justifyContent = Justify.Center;
            block.Add(icon);
            icon.Add(MakeLabel(symbol, 24f, TextMain, true));

            VisualElement pill = new VisualElement();
            pill.style.backgroundColor = new Color(0f, 0f, 0f, 0.45f);
            SetRadius(pill, 10f);
            pill.style.paddingLeft = 10f;
            pill.style.paddingRight = 10f;
            pill.style.paddingTop = 3f;
            pill.style.paddingBottom = 3f;
            pill.style.marginTop = 8f;
            block.Add(pill);
            pill.Add(MakeLabel(amount, 13f, GoldLight, true));
        }

        VisualElement MakeOverlay()
        {
            VisualElement overlay = new VisualElement();
            overlay.style.position = Position.Absolute;
            overlay.style.left = 0f;
            overlay.style.top = 0f;
            overlay.style.right = 0f;
            overlay.style.bottom = 0f;
            overlay.style.backgroundColor = new Color(0.05f, 0.03f, 0.15f, 0.72f);
            overlay.style.alignItems = Align.Center;
            overlay.style.justifyContent = Justify.Center;
            overlay.style.display = DisplayStyle.None;
            overlay.style.opacity = 0f;
            _root.Add(overlay);
            return overlay;
        }

        void HideOverlay(VisualElement overlay)
        {
            overlay.TweenFadeOut(0.18f).OnComplete(() => overlay.style.display = DisplayStyle.None);
        }

        void SetupBoosterClip()
        {
            UITweenClip clip = ScriptableObject.CreateInstance<UITweenClip>();
            clip.duration = 0.45f;

            VectorTrack scale = new VectorTrack();
            scale.bindMode = BindMode.ByName;
            scale.targetName = "BoosterCard";
            scale.property = VectorTrackProperty.Scale;
            scale.keys.Add(new VectorKey { time = 0f, value = new Vector2(0.5f, 0.5f), easeToNext = Ease.OutBack });
            scale.keys.Add(new VectorKey { time = 0.45f, value = new Vector2(1f, 1f), easeToNext = Ease.Linear });
            clip.vectorTracks.Add(scale);

            FloatTrack fade = new FloatTrack();
            fade.bindMode = BindMode.ByName;
            fade.targetName = "BoosterCard";
            fade.property = FloatTrackProperty.Opacity;
            fade.keys.Add(new FloatKey { time = 0f, value = 0f, easeToNext = Ease.OutQuad });
            fade.keys.Add(new FloatKey { time = 0.25f, value = 1f, easeToNext = Ease.Linear });
            clip.floatTracks.Add(fade);

            _boosterPlayer = gameObject.AddComponent<UITweenPlayer>();
            _boosterPlayer.document = GetComponent<UIDocument>();
            _boosterPlayer.clip = clip;
            _boosterPlayer.playOnEnable = false;
        }

        void OpenBoosterPopup()
        {
            _boosterOverlay.style.display = DisplayStyle.Flex;
            _boosterOverlay.TweenFadeIn(0.2f);
            _boosterPlayer.Play();
        }

        void StartLevel()
        {
            HideOverlay(_boosterOverlay);
            ShowReward();
        }

        void ShowReward()
        {
            _rewardOverlay.style.display = DisplayStyle.Flex;
            _rewardOverlay.TweenFadeIn(0.2f);
            _rewardCard.TweenPop(0.45f);
            for (int i = 0; i < _confetti.Count; i++)
            {
                VisualElement piece = _confetti[i];
                UITween.Kill(piece);
                float delay = (i % 8) * 0.08f;
                float fall = 460f + (i * 37f) % 220f;
                piece.style.opacity = 1f;
                piece.TweenMoveY(fall, 1.6f + (i % 5) * 0.2f).From(-40f).SetEase(Ease.InQuad).SetDelay(delay);
                piece.TweenRotate(180f + i * 40f, 1.8f).SetDelay(delay);
                piece.TweenFadeOut(0.4f).SetDelay(delay + 1.3f);
            }
        }

        void CollectReward()
        {
            GrantCoins(200);
            _crystals += 5;
            _crystalsLabel.text = _crystals.ToString();
            _crystalsLabel.TweenPunchScale(0.4f, 0.4f);
            HideOverlay(_rewardOverlay);
        }

        void PlayEntrance()
        {
            UITween.Sequence()
                .Append(_topBar.TweenFadeIn(0.25f))
                .Join(_topBar.TweenMoveY(0f, 0.32f).From(-46f).SetEase(Ease.OutCubic))
                .Join(_xpFill.TweenWidth(74f, 0.7f).SetEase(Ease.OutCubic))
                .AppendCallback(() => AnimateScreenIn(_homeScreen));
            _navBar.TweenMoveY(0f, 0.34f).From(70f).SetEase(Ease.OutCubic).SetDelay(0.15f);
        }

        void ShowToast(string message)
        {
            _toast.text = message;
            UITween.Kill(_toast);
            _toast.style.opacity = 1f;
            _toast.TweenSlideIn(SlideEdge.Top, 0.25f);
            _toast.TweenPunchScale(0.08f, 0.3f);
            _toast.TweenFadeOut(0.25f).SetDelay(1.6f);
        }

        Button MakeBigButton(string text, Color color, Color shadow, float width, float height, float fontSize, System.Action onClick)
        {
            Button button = new Button(() => onClick());
            button.text = text;
            button.style.width = width;
            button.style.height = height;
            button.style.backgroundColor = color;
            button.style.color = TextMain;
            button.style.fontSize = fontSize;
            button.style.unityFontStyleAndWeight = FontStyle.Bold;
            button.style.letterSpacing = 2f;
            SetRadius(button, height / 2f);
            SetBorder(button, 0f, color);
            button.style.borderBottomWidth = 5f;
            button.style.borderBottomColor = shadow;
            HookPress(button);
            return button;
        }

        Button MakeSmallButton(string text, Color color, Color shadow, System.Action onClick)
        {
            Button button = new Button(() => onClick());
            button.text = text;
            button.style.width = 100f;
            button.style.height = 40f;
            button.style.marginLeft = 6f;
            button.style.marginRight = 6f;
            button.style.backgroundColor = color;
            button.style.color = TextMain;
            button.style.fontSize = 13f;
            button.style.unityFontStyleAndWeight = FontStyle.Bold;
            button.style.letterSpacing = 1f;
            SetRadius(button, 20f);
            SetBorder(button, 0f, color);
            button.style.borderBottomWidth = 4f;
            button.style.borderBottomColor = shadow;
            HookPress(button);
            return button;
        }

        void HookPress(VisualElement element)
        {
            element.RegisterCallback<PointerEnterEvent>(_ => element.TweenScale(1.08f, 0.1f));
            element.RegisterCallback<PointerLeaveEvent>(_ => element.TweenScale(1f, 0.12f));
            element.RegisterCallback<PointerDownEvent>(_ => element.TweenScale(0.88f, 0.06f));
            element.RegisterCallback<PointerUpEvent>(_ => element.TweenScale(1.08f, 0.24f).SetEase(Ease.OutBack));
        }

        static Label MakeLabel(string text, float fontSize, Color color, bool bold)
        {
            Label label = new Label(text);
            label.style.fontSize = fontSize;
            label.style.color = color;
            if (bold)
            {
                label.style.unityFontStyleAndWeight = FontStyle.Bold;
            }
            return label;
        }

        static void SetRadius(VisualElement element, float radius)
        {
            element.style.borderTopLeftRadius = radius;
            element.style.borderTopRightRadius = radius;
            element.style.borderBottomLeftRadius = radius;
            element.style.borderBottomRightRadius = radius;
        }

        static void SetBorder(VisualElement element, float width, Color color)
        {
            element.style.borderLeftWidth = width;
            element.style.borderRightWidth = width;
            element.style.borderTopWidth = width;
            element.style.borderBottomWidth = width;
            element.style.borderLeftColor = color;
            element.style.borderRightColor = color;
            element.style.borderTopColor = color;
            element.style.borderBottomColor = color;
        }
    }
}
