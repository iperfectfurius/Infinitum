
using Infinitum.Skills;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI;

//using IL.Terraria.ID;

namespace Infinitum.UI
{
    internal class InfinitumUI : UIState
    {
        public static InfinitumUI Instance;
        public DragableUIPanel InfinitumPanel;
        public bool Visible;
        public CharacterData Stats = null;
        private const float MaxWidth = 460f;
        private const float StatsPanelHeight = 230f;
        private const float SkillsPanelHeight = 260f;
        private const float PanelGap = 8f;
        private const float MaxHeight = StatsPanelHeight + PanelGap + SkillsPanelHeight;
        private UIButton resetButton;
        private UIButton activateStatsButton;
        private UIButton numbers;
        private UIText experienceTextXLabel;
        private UIText experienceTextYLabel;
        private UINumericTextField experienceTextX;
        private UINumericTextField experienceTextY;
        private UIButton[] setsButtons = new UIButton[Enum.GetNames(typeof(UIElementsEnum.ButtonsSets)).Length];
        UIText[] statsTexts = new UIText[6];
        UIList skillsElementsPanel = new();
        private bool firstTimeLoad = true;

        public InfinitumUI()
        {
            InitializeUIElements();
        }
        public override void OnInitialize()
        {
            Visible = false;
            Instance = this;
            InfinitumPanel = new DragableUIPanel();
            InfinitumPanel.Height.Set(MaxHeight, 0f);
            InfinitumPanel.Width.Set(MaxWidth, 0f);
            InfinitumPanel.PaddingBottom = 0f;

            skillsElementsPanel.ListPadding = 0;
            skillsElementsPanel.Width.Set(MaxWidth, 0f);

            InfinitumPanel.Left.Set((Main.screenWidth - InfinitumPanel.Width.Pixels) - (Main.screenWidth / 2) + MaxWidth / 2, 0f);
            InfinitumPanel.Top.Set(Main.screenHeight - InfinitumPanel.Height.Pixels - (Main.screenHeight / 2) + MaxHeight / 2, 0f);

            AddUIElementsToPanel();
            Append(InfinitumPanel);
        }
        private void InitializeUIElements()
        {
            //need improve...
            float marginTop = 8;
            float marginLeft = 8;
            for (int i = 0; i < statsTexts.Length; i++)
            {
                UIText text = new UIText("Test", .8f);

                text.Top.Set(marginTop, 0f);
                text.Left.Set(marginLeft, 0f);
                statsTexts[i] = text;

                marginTop += 20f;
            }

            marginLeft = 38;

            UIButton buttonChangeSet = new UIButton("Change Set (0)", ApplySet);
            buttonChangeSet.Top.Set(marginTop, 0f);
            buttonChangeSet.Left.Set(marginLeft, 0f);
            buttonChangeSet.Height.Set(20f, 0);
            buttonChangeSet.Width.Set(135, 0);
            buttonChangeSet.ChangeColor(Color.Green);
            buttonChangeSet.OwnStat = (int)UIElementsEnum.SetsActions.ChangeSet;
            buttonChangeSet.changeOnMouse = false;

            UIButton buttonAddSet = new UIButton("+", ApplySet);

            buttonAddSet.Top.Set(marginTop, 0f);
            buttonAddSet.Left.Set(buttonChangeSet.Width.Pixels + marginLeft + 4f, 0);
            buttonAddSet.Height.Set(18f, 0);
            buttonAddSet.Width.Set(18f, 0);
            buttonAddSet.ChangeColor(Color.Green);
            buttonAddSet.OwnStat = (int)UIElementsEnum.SetsActions.AddSet;
            buttonAddSet.changeOnMouse = false;

            UIButton buttonDelSet = new UIButton("-", ApplySet);

            buttonDelSet.Top.Set(marginTop, 0f);
            buttonDelSet.Left.Set(buttonChangeSet.Width.Pixels + marginLeft + 26f, 0);
            buttonDelSet.Height.Set(18f, 0);
            buttonDelSet.Width.Set(18f, 0);
            buttonDelSet.ChangeColor(Color.Red);
            buttonDelSet.OwnStat = (int)UIElementsEnum.SetsActions.DeleteSet;
            buttonDelSet.changeOnMouse = false;

            setsButtons[(int)UIElementsEnum.ButtonsSets.ButtonChangeSet] = buttonChangeSet;
            setsButtons[(int)UIElementsEnum.ButtonsSets.ButtonAddSet] = buttonAddSet;
            setsButtons[(int)UIElementsEnum.ButtonsSets.ButtonDeleteSet] = buttonDelSet;

            marginTop += 22f;
            //refactor with 1 method?
            resetButton = new UIButton("Reset Skills", RestartProgress);
            resetButton.Top.Set(marginTop, 0f);
            resetButton.Left.Set(marginLeft, 0f);
            resetButton.Height.Set(20f, 0);
            resetButton.Width.Set(180, 0);
            resetButton.ChangeColor(new Color(205, 61, 61));
            resetButton.changeOnMouse = false;

            numbers = new UIButton("Disable XP Numbers", ActivateNumbers);
            numbers.Top.Set(marginTop + 22, 0f);
            numbers.Left.Set(marginLeft, 0f);
            numbers.Height.Set(20f, 0);
            numbers.Width.Set(180, 0);
            numbers.ChangeColor(Color.Purple);
            numbers.changeOnMouse = false;

            activateStatsButton = new UIButton("Disable Stats", ActivateStats);
            activateStatsButton.Top.Set(marginTop + 44, 0f);
            activateStatsButton.Left.Set(marginLeft, 0f);
            activateStatsButton.Height.Set(20f, 0);
            activateStatsButton.Width.Set(180, 0);
            activateStatsButton.ChangeColor(Color.Pink);
            activateStatsButton.changeOnMouse = false;

            experienceTextXLabel = new UIText("XP Text X", .8f);
            experienceTextXLabel.Left.Set(238f, 0f);
            experienceTextXLabel.Top.Set(148f, 0f);

            experienceTextX = new UINumericTextField("0", SetExperienceTextX);
            experienceTextX.Left.Set(340f, 0f);
            experienceTextX.Top.Set(144f, 0f);
            experienceTextX.Width.Set(70f, 0f);
            experienceTextX.Height.Set(26f, 0f);

            experienceTextYLabel = new UIText("XP Text Y", .8f);
            experienceTextYLabel.Left.Set(238f, 0f);
            experienceTextYLabel.Top.Set(180f, 0f);

            experienceTextY = new UINumericTextField("155", SetExperienceTextY);
            experienceTextY.Left.Set(340f, 0f);
            experienceTextY.Top.Set(176f, 0f);
            experienceTextY.Width.Set(70f, 0f);
            experienceTextY.Height.Set(26f, 0f);

            marginTop = 3;
            marginLeft = 0;

            skillsElementsPanel.Width.Set(MaxWidth - 25, 0);
            skillsElementsPanel.Height.Set(SkillsPanelHeight, 0);

            UIText costText = new UIText("Cost");
            costText.Top.Set(marginTop - 20, 0f);
            costText.Left.Set(marginLeft + 334, 0f);
            costText.Height.Set(20f, 0);

            skillsElementsPanel.Add(costText);

            marginTop = 0;
            marginLeft = 0;

            for (int i = 0; i < SkillEnums.GetNumberOfSkills; i++)
            {
                UIList skill = new();

                UITextInfinitum text = new("test" + ": 0", .9f);
                UIButton sumStat = new UIButton("+", ModifyStat);
                UIButton subStat = new UIButton("-", ModifyStat);
                UIButton allStat = new UIButton("All", ModifyStat);
                UIButton automatic = new("×", ModifyStat);

                UIText cost = new UIText("test");

                skill.Height.Set(20f, 0);
                skill.Width.Set(MaxWidth - 15, 0);

                text.Left.Set(0, 0f);
                text.Height.Set(20f, 0);

                marginLeft = 225;

                sumStat.Left.Set(marginLeft, 0f);
                sumStat.Height.Set(18f, 0);
                sumStat.Width.Set(18f, 0);
                sumStat.MaxHeight.Set(18f, 0);
                sumStat.MaxWidth.Set(18f, 0);
                sumStat.OverflowHidden = false;

                subStat.Left.Set(marginLeft + 25, 0f);
                subStat.Height.Set(18f, 0);
                subStat.Width.Set(18f, 0);
                subStat.MaxHeight.Set(18f, 0);
                subStat.MaxWidth.Set(18f, 0);
                subStat.OverflowHidden = false;

                allStat.Left.Set(marginLeft + 48, 0f);
                allStat.Height.Set(18f, 0);
                allStat.Width.Set(30f, 0);
                allStat.MaxHeight.Set(18f, 0);
                allStat.MaxWidth.Set(30f, 0);
                allStat.OverflowHidden = false;
                allStat.hoverText = "Spend All Levels.";

                cost.Left.Set(marginLeft + 110, 0f);
                cost.Height.Set(20f, 0);
                cost.Width.Set(35, 0);
                cost.MaxHeight.Set(20f, 0);
                cost.MaxWidth.Set(35f, 0);
                cost.OverflowHidden = false;

                automatic.Left.Set(marginLeft + 82, 0f);
                automatic.Height.Set(18f, 0);
                automatic.Width.Set(18f, 0);
                automatic.OverflowHidden = false;
                automatic.ChangeColor(new Color(229, 38, 0) * 0.7f);
                automatic.changeOnMouse = false;
                automatic.hoverText = "Enable/Disable Automatic leveling";

                skill.Append(text);
                skill.Append(sumStat);
                skill.Append(subStat);
                skill.Append(allStat);
                skill.Append(cost);
                skill.Append(automatic);

                skillsElementsPanel.Add(skill);

                marginTop += 20f;
            }
        }

        private void AddUIElementsToPanel()
        {
            UIImageButton close = new(ModContent.Request<Texture2D>("Infinitum/UI/Textures/close"));
            close.Top.Set(0f, 0f);
            close.Left.Set(MaxWidth - 25, 0f);
            close.Height.Set(22, 0);
            close.Width.Set(22, 0);
            close.OnLeftClick += (e, i) => Visible = false;

            foreach (UIButton button in setsButtons)
                InfinitumPanel.Append(button);

            foreach (UIText text in statsTexts)
                InfinitumPanel.Append(text);

            InfinitumPanel.Append(resetButton);
            InfinitumPanel.Append(activateStatsButton);
            InfinitumPanel.Append(numbers);
            InfinitumPanel.Append(experienceTextXLabel);
            InfinitumPanel.Append(experienceTextX);
            InfinitumPanel.Append(experienceTextYLabel);
            InfinitumPanel.Append(experienceTextY);

            UIPanel skillsPanel = new();
            skillsPanel.Top.Set(StatsPanelHeight + PanelGap, 0f);
            skillsPanel.Left.Set(0f, 0f);
            skillsPanel.Height.Set(SkillsPanelHeight, 0f);
            skillsPanel.Width.Set(MaxWidth, 0f);
            skillsPanel.PaddingRight = 0f;
            skillsPanel.OverflowHidden = true;

            UIScrollbar skillScrollbar = new();
            skillScrollbar.Top.Set(5, 0f);
            skillScrollbar.Height.Set(skillsPanel.Height.Pixels - 60, 0f);
            skillScrollbar.Width.Set(22f, 0f);
            skillScrollbar.Left.Set(skillsPanel.Width.Pixels - 35f, 0f);
            skillScrollbar.MarginTop = 15f;

            skillsElementsPanel.Append(skillScrollbar);
            skillsElementsPanel.SetScrollbar(skillScrollbar);

            skillsPanel.Append(skillsElementsPanel);

            InfinitumPanel.Append(skillsPanel);
            InfinitumPanel.Append(close);
        }

        private void SetExperienceTextX(int value)
        {
            if (Stats == null)
                return;

            Point position = Stats.PlayerSettings.TextsPositions.ExperienceText;
            Stats.PlayerSettings.TextsPositions.ExperienceText = new Point(value, position.Y);
        }

        private void SetExperienceTextY(int value)
        {
            if (Stats == null)
                return;

            Point position = Stats.PlayerSettings.TextsPositions.ExperienceText;
            Stats.PlayerSettings.TextsPositions.ExperienceText = new Point(position.X, value);
        }

        public void SetExperienceTextPosition(Point position)
        {
            experienceTextX.SetValue(position.X);
            experienceTextY.SetValue(position.Y);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
        public override void Update(GameTime gameTime)
        {
            //this goes on show??
            if (!Visible)
            {
                base.Update(gameTime);
                return;
            }

            if (Stats.RecentChanged)
            {
                try
                {
                    UpdateAllStats();
                }
                catch
                {
                    Infinitum.instance.ChatMessage("[Infinitum] Error on UI", Color.Red);

                }
                Stats.RecentChanged = false;
            }

            base.Update(gameTime);
        }
        private void ModifyStat(UIMouseEvent evt, UIElement listeningElement)
        {
            UIButton me = (UIButton)listeningElement.Parent;
            switch (me.Text)
            {
                case "+":
                    if (Stats.ApplyStats(me.OwnStat, SkillEnums.Actions.LevelUp))
                    {
                        SoundEngine.PlaySound(SoundID.AchievementComplete);
                        //((UIButton)listeningElement.Parent).hoverText = $"Level: {Stats.Skills[me.OwnStat].Level}";
                    }
                    break;
                case "-":
                    if (Stats.ApplyStats(me.OwnStat, SkillEnums.Actions.LevelDown)) SoundEngine.PlaySound(SoundID.AchievementComplete);
                    break;
                case "All":
                    if (Stats.ApplyStats(me.OwnStat, SkillEnums.Actions.LevelUpAll)) SoundEngine.PlaySound(SoundID.AchievementComplete);
                    break;
                case "×":
                    Stats.Skills[me.OwnStat].AutomaticMode = true;
                    Stats.RecentChanged = true;
                    SoundEngine.PlaySound(SoundID.AchievementComplete);
                    break;
                case "✓":
                    Stats.Skills[me.OwnStat].AutomaticMode = false;
                    Stats.RecentChanged = true;
                    SoundEngine.PlaySound(SoundID.AchievementComplete);
                    break;
                default:
                    break;
            }
        }
        private void RestartProgress(UIMouseEvent evt, UIElement listeningElement)
        {
            Stats.ResetCurrentSkills();
            SoundEngine.PlaySound(SoundID.Camera);
        }

        private void ActivateStats(UIMouseEvent evt, UIElement listeningElement)
        {
            Stats.Activate = !Stats.Activate;
            Stats.RecentChanged = true;
            SoundEngine.PlaySound(SoundID.ChesterOpen);
        }
        private void ActivateNumbers(UIMouseEvent evt, UIElement listeningElement)
        {
            Stats.DisplayNumbers = !Stats.DisplayNumbers;
            Stats.RecentChanged = true;
            SoundEngine.PlaySound(SoundID.AchievementComplete);
        }

        private void ApplySet(UIMouseEvent evt, UIElement listeningElement)
        {
            Stats.SetActions((UIElementsEnum.SetsActions)Enum.Parse(typeof(UIElementsEnum.SetsActions), ((UIButton)listeningElement.Parent).OwnStat.ToString()));
            SoundEngine.PlaySound(SoundID.ChesterOpen);
        }

        private void UpdateAllStats()
        {
            List<UIElement> skills = skillsElementsPanel._items;
            if (firstTimeLoad) SetOwnStatsToButtons(skills);

            (float xpMultiplier, float multiplierFromDiff) = Stats.GetTotalXpMultiplier;

            statsTexts[(int)UIElementsEnum.StatsOrder.Level].SetText("Level: " + Stats.Level);
            statsTexts[(int)UIElementsEnum.StatsOrder.Exp].SetText($"Exp: {Stats.Exp.ToString("n0")}/{Stats.ExpToLevel} ({((float)Stats.Exp / Stats.ExpToLevel) * 100:n1}%)");
            statsTexts[(int)UIElementsEnum.StatsOrder.ExpMultiplier].SetText($"[c/FFA500:XP Multiplier]: [c/87CEFA:{(xpMultiplier * 100):n1}%] + [c/DDA0DD:Difficulty ({multiplierFromDiff * 100:n1}%)]");
            statsTexts[(int)UIElementsEnum.StatsOrder.TotalLevel].SetText($"Total Level: {Stats.TotalLevel}");
            statsTexts[(int)UIElementsEnum.StatsOrder.TotalKills].SetText("Total Kills: " + Stats.TotalNpcsKilled);
            statsTexts[(int)UIElementsEnum.StatsOrder.AverageXP].SetText($"Average XP: {Stats.getAvgXP():n2}");
            activateStatsButton.Text = Stats.Activate ? "Disable Stats" : "Enable Stats";
            numbers.Text = Stats.DisplayNumbers ? "Disable Numbers" : "Enable Numbers";

            setsButtons[(int)UIElementsEnum.ButtonsSets.ButtonChangeSet].Text = $"Change Set ({Stats.SetSelected})";
            setsButtons[(int)UIElementsEnum.ButtonsSets.ButtonChangeSet].hoverText = $"Set {Stats.SetSelected} of {Stats.SetCount - 1}";

            for (int i = 1; i < SkillEnums.GetNumberOfSkills + 1; i++)
            {
                int skillNumber = i - 1;
                UIList skill = (UIList)skills.ElementAt(i);

                UITextInfinitum skillText = (UITextInfinitum)skill.Children.ElementAt(1);
                UIText costText = (UIText)skill.Children.ElementAt(5);
                UIButton automaticButton = (UIButton)skill.Children.ElementAt(6);

                skillText.SetText($"{Stats.Skills[skillNumber].DisplayName}: {Stats.Skills[skillNumber].GetStatText()}");
                skillText.hoverText = $"Level: {ColorText.SetTextColor(Stats.Skills[skillNumber].Level, ColorText.Blue)}" +
                    $" Total Level Spend: {Stats.Skills[skillNumber].TotalSpend}";

                //skillText.hoverText = $"{ColorText.}";

                costText.SetText($"{Stats.Skills[skillNumber].Cost}");

                automaticButton.ChangeBackgroundFromValue(Stats.Skills[skillNumber].AutomaticMode);
            }
        }

        private void SetOwnStatsToButtons(List<UIElement> skills)//buttons are added within a list so isnt ordered by default
        {
            for (int i = 1; i < SkillEnums.GetNumberOfSkills + 1; i++)
            {//All button for each skill
                int skillNumber = i - 1;
                UIList skill = (UIList)skills.ElementAt(i);
                ((UIButton)skill.Children.ElementAt(2)).OwnStat = skillNumber;//+
                ((UIButton)skill.Children.ElementAt(3)).OwnStat = skillNumber;//-
                ((UIButton)skill.Children.ElementAt(4)).OwnStat = skillNumber;//all
                ((UIButton)skill.Children.ElementAt(6)).OwnStat = skillNumber;//automatic

            }
            firstTimeLoad = false;
        }
    }

}
