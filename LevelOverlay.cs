using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NewSuperLuckysTale_APClient.ui;

public enum Category
{
    Levels, 
    Puzzles, 
    Bosses
}

public class LevelData(string levelName, string sceneName, int unlockItem = -1)
{
    public string LevelName = levelName;
    public string SceneName = sceneName;
    public int UnlockItem = unlockItem;
}

public class HubData
{
    public readonly string Name;
    public readonly string SceneName;
    public readonly Dictionary<Category, List<LevelData>> Entries = new();
    
    public HubData(string name,
        string hubScene,
        LevelData[]? levels = null,
        LevelData[]? puzzles = null,
        LevelData[]? bosses = null)
    {
        Name = name;
        SceneName = hubScene;
        Add(Category.Levels, levels);
        Add(Category.Puzzles, puzzles);
        Add(Category.Bosses, bosses);
    }

    private void Add(Category category, LevelData[]? items)
    {
        if (items == null || items.Length <= 0) 
            return;
        Entries[category] = items.ToList();
    }
}

public class Levels
{
    static LevelData Level(string name, string scene, int unlockItem) => new(name, scene, unlockItem);

    static LevelData[] Puzzles(int unlockItem, params string[] scenes) =>
        scenes.Select((s, i) => Level($"Puzzle {i + 1}", s, unlockItem)).ToArray();
    
    public static readonly List<HubData> Data =
    [
        new("Sky Castle", "Chapter01_Hub_Skyworld",
            levels:
            [
                Level("Heavy Heads", "SC_GatheringGolems_01", (int)LevelUnlockItem.HeavyHeads),
                Level("Aqueducts", "2D_FallGrind_01", (int)LevelUnlockItem.Aqueducts),
                Level("Go Fetch", "SC_EmberRun_01", (int)LevelUnlockItem.GoFetch),
                Level("Dungeon Run", "MG_BurrowRun_01", (int)LevelUnlockItem.DungeonRun),
            ],
            puzzles: Puzzles((int)FoxHoleUnlockItem.SkyCastle, "MG_SlidingBlock_A", "MG_SlidingBlock_B", "MG_SlidingBlock_C",
                "MG_SlidingBlock_D", "MG_SlidingBlock_E", "MG_SlidingBlock_F"),
            bosses: [Level("Master Mittens", "SC_Arena_02", -1)]),


        new("Veggie Village", "Chapter02_Hub_VeggieVillage",
            levels:
            [
                Level("Egg Roll", "VV_EggRoll_D", (int)LevelUnlockItem.EggRoll),
                Level("Piggy Peril", "2D_FogFactory", (int)LevelUnlockItem.PiggyPeril),
                Level("Ripe Rollers", "VV_RipeRollers", (int)LevelUnlockItem.RipeRoller),
                Level("Pungent Paths", "VV_GarlicKing", (int)LevelUnlockItem.PungentPaths),
                Level("Harvest Festival", "VV_FoggyBottomTrio", (int)LevelUnlockItem.HarvestFestival)
            ],
            puzzles: Puzzles((int)FoxHoleUnlockItem.VeggieVillage, "MG_Marble_A_Intro", "MG_Marble_B_Intro"),
            bosses: [Level("Tess The Tinker", "VV_Boss_01", -1)]),


        new("Wrestful Retreat", "Chapter03_Hub_HolidayCanyon",
            levels:
            [
                Level("8 Fold Path", "e12_FoldingFrenzy_01", (int)LevelUnlockItem.EightFoldPath),
                Level("Ladder Match of the Mind", "c14b_LookTileWalker", (int)LevelUnlockItem.LadderMatch),
                Level("Melon Madness", "2D_JuicyTubes_02", (int)LevelUnlockItem.MelonMadness),
                Level("Peaceful Place", "HC_Spelunking", (int)LevelUnlockItem.PeacefulPlace),
                Level("Crawl, Walk, Run", "MG_BurrowRun_02", (int)LevelUnlockItem.CrawlWalkRun)
            ],
            puzzles: Puzzles((int)FoxHoleUnlockItem.WrestfulRetreat, "MG_SlidingBlock_G", "MG_SlidingBlock_H", "MG_SlidingBlock_I",
                "MG_SlidingBlock_J", "MG_SlidingBlock_K", "MG_SlidingBlock_L"),
            bosses: [Level("General Buttons & Lt. Fluffinstuff", "HC_Boss_01", -1)]),


        new("Gilly Island", "Chapter05_Hub_GillyIsland",
            levels:
            [
                Level("Securing the Talent", "GI_SecureTheTalent_01", (int)LevelUnlockItem.SecuringTheTalent),
                Level("Trapped in Paradise", "GI_SunburnMaze_01", (int)LevelUnlockItem.TrappedInParadise),
                Level("Three Canon Salute", "GI_PiratesAbound_01", (int)LevelUnlockItem.ThreeCanonSalute)
            ],
            puzzles: Puzzles((int)FoxHoleUnlockItem.GillyIsland, "MG_SlidingBlock_M", "MG_SlidingBlock_N", "MG_SlidingBlock_O",
                "MG_SlidingBlock_P", "MG_SlidingBlock_Q", "MG_SlidingBlock_R"),
            bosses: [Level("Lady Meowmalade", "GI_Boss_01", -1)]),


        new("Hauntingham", "Chapter04_Hub_MostlyGhostly",
            levels:
            [
                Level("Carnival Court", "SP_Carnival_D", (int)LevelUnlockItem.CarnivalCourt),
                Level("Terror Train", "MG_SpookyTrain", (int)LevelUnlockItem.TerrorTrain),
                Level("Grave Awakening", "MG_LoopyLanterns_03", (int)LevelUnlockItem.GraveAwakening),
                Level("Dungeon Crawl", "MG_BurrowRun_03", (int)LevelUnlockItem.DungeonCrawl)
            ],
            puzzles: Puzzles((int)FoxHoleUnlockItem.Hauntingham, "MG_Marble_C_Intro", "MG_Marble_D_Intro"),
            bosses: [Level("Jinx", "SP_Boss_01", -1)]),


        new("Foxington", "Chapter06_Hub_Foxington",
            levels:
            [
                Level("Step By Step", "LadderChallenge", (int)NSLTItem.ChipFoxHoles),
                Level("I Ain't Afraid", "GhostRunnerChallenge_A", (int)NSLTItem.ChipFoxHoles),
                Level("A Road to Nowhere", "ConveyorBeltChallenge_A", (int)NSLTItem.ChipFoxHoles),
                Level("Under Pressure", "burrowChallenge", (int)NSLTItem.ChipFoxHoles),
                Level("Might as Well Jump", "MushroomChallenge_A", (int)NSLTItem.ChipFoxHoles),
                Level("Top That", "SinkingChallenge_A", (int)NSLTItem.ChipFoxHoles),
                Level("Can You Dig It?", "MG_BurrowRun_04", (int)NSLTItem.ChipFoxHoles)
            ],
            puzzles:
            [
                Level("You Roll Me Right Round", "MG_Marble_E", (int)NSLTItem.LydFoxHoles),
                Level("I Love Fox and roll", "MG_Marble_F", (int)NSLTItem.LydFoxHoles),
                Level("Head Over Heels", "MG_Marble_G", (int)NSLTItem.LydFoxHoles),
                Level("Roll With It", "MG_Marble_H", (int)NSLTItem.LydFoxHoles),
                Level("Roller of a Lonely Heart", "MG_Marble_I", (int)NSLTItem.LydFoxHoles),
                Level("Revenge of the Nerd", "MG_Marble_J", (int)NSLTItem.LydFoxHoles)
            ],
            bosses:
            [
                Level("Gotta Get Back In Time", "FTON_Combat_Remix_Tess", -1),
                Level("The Fluffle Shuffle", "FTON_Combat_Remix_Butons", -1),
                Level("Wrigglemania", "FTON_Arena", -1)
            ])
    ];
}

public class LevelOverlay : MonoBehaviour
{
    private const KeyCode HideOverlayKey = KeyCode.F6;
    private const KeyCode MenuUpKey = KeyCode.I;
    private const KeyCode MenuDownKey = KeyCode.O;
    private const KeyCode MenuSelectKey = KeyCode.P;

    private const float Opacity = 0.70f;
    private const float X = 10f;
    private const float Width = 300f;
    private const float LineHeight = 22f;
    private const float Padding = 8f;

    private sealed class MenuItem
    {
        public readonly string Label;
        public readonly Action OnSelect;
        public readonly bool IsEnabled = true;

        public MenuItem(string label, Action onSelect, int? unlockItem = null)
        {
            Label = label;
            OnSelect = onSelect;

            if (unlockItem != null)
                IsEnabled = CheckUnlockStatus(label, unlockItem.Value);
        }

        private bool CheckUnlockStatus(string label, int unlockItem)
        {
            switch (unlockItem)
            {
                case > 0x100 and < 0x151: // Levels
                    return SaveDataHandler.Data.LevelUnlocks.Contains((LevelUnlockItem)unlockItem);
                case > 0x150 and < 0x160: // Fox Holes
                    return SaveDataHandler.Data.FoxHoleUnlocks.Contains((Hub)(unlockItem - 0x151));
                case (int)NSLTItem.ChipFoxHoles:
                    return SaveDataHandler.Data.FoxingtonUnlocks.Contains(NSLTItem.ChipFoxHoles);
                case (int)NSLTItem.LydFoxHoles:
                    return SaveDataHandler.Data.FoxingtonUnlocks.Contains(NSLTItem.LydFoxHoles);
            }

            if (unlockItem != -1)
                return true;
            
            if (ArchipelagoHandler.Instance.slotData == null) 
                return false;

            switch (label)
            {
                case "Master Mittens":
                    return SaveDataHandler.Data.Clovers >=
                        NewSuperLuckysTale_APClient.Levels.GetRequiredShamrocks("chapter_a");
                case "Tess The Tinker":
                    return SaveDataHandler.Data.Clovers >=
                           NewSuperLuckysTale_APClient.Levels.GetRequiredShamrocks("chapter_b");
                case "General Buttons & Lt. Fluffinstuff":
                    return SaveDataHandler.Data.Clovers >=
                           NewSuperLuckysTale_APClient.Levels.GetRequiredShamrocks("chapter_c");
                case "Lady Meowmalade":
                    return SaveDataHandler.Data.Clovers >=
                           NewSuperLuckysTale_APClient.Levels.GetRequiredShamrocks("chapter_d");
                case "Jinx":
                    return SaveDataHandler.Data.Clovers >=
                           NewSuperLuckysTale_APClient.Levels.GetRequiredShamrocks("chapter_e");
                case "Gotta Get Back In Time":
                    return SaveDataHandler.Data.Medals >= ArchipelagoHandler.Instance.slotData.FoxingtonMedals * 1;
                case "The Fluffle Shuffle":
                    return SaveDataHandler.Data.Medals >= ArchipelagoHandler.Instance.slotData.FoxingtonMedals * 2;
                case "Wrigglemania":
                    return SaveDataHandler.Data.Medals >= ArchipelagoHandler.Instance.slotData.FoxingtonMedals * 3;
            }

            return true;
        }
    }
    
    private HubData? _selectedHub;
    private Category? _selectedCategory;

    private readonly List<MenuItem> _items = [];
    private readonly Stack<int> _cursorHistory = new();
    private int _cursor;

    private bool _visible;
    private GUIStyle? _titleStyle;
    private GUIStyle? _labelStyle;
    private GUIStyle? _boxStyle;

    private bool _built;

    private void Update()
    {
        if (!_built)
            _visible = false;
        else if (Input.GetKeyDown(HideOverlayKey))
            _visible = !_visible;
        
        if (ArchipelagoHandler.Instance.IsConnected && !_built)
        {
            Rebuild();
            _built = true;
            _visible = true;
        }

        if (!ArchipelagoHandler.Instance.IsConnected && _built)
        {
            _built = false;
            return;
        }

        if (!_visible || _items.Count == 0) return;

        if (Input.GetKeyDown(MenuUpKey)) Move(-1);
        if (Input.GetKeyDown(MenuDownKey)) Move(1);
        if (Input.GetKeyDown(MenuSelectKey) && _items[_cursor].IsEnabled) _items[_cursor].OnSelect();
    }


    private void Move(int delta)
    {
        if (_items.Count == 0) return;
        var next = _cursor;

        do { next = (next + delta + _items.Count) % _items.Count; }
        while (!_items[next].IsEnabled && next != _cursor);
        
        if (_items[next].IsEnabled)
            _cursor = next;
    }

    private void OpenHub(HubData hub)
    {
        _cursorHistory.Push(_cursor);
        _selectedHub = hub;
        _selectedCategory = null;
        _cursor = 1;
        Rebuild();
    }

    private void OpenCategory(Category category)
    {
        _cursorHistory.Push(_cursor);
        _selectedCategory = category;
        _cursor = 0;
        Rebuild();
    }

    private void GoBack()
    {
        if (_selectedCategory != null) _selectedCategory = null;
        else _selectedHub = null;

        _cursor = _cursorHistory.Count > 0 ? _cursorHistory.Pop() : 0;
        Rebuild();
    }

    private static void Warp(string scene)
    {
        GameHook.Instance.LoadScene(scene, GameHook.LoadType.HubTransition);
    }

    public void Rebuild()
    {
        if (!ArchipelagoHandler.Instance.IsConnected)
            return;
        _items.Clear();

        var hub = _selectedHub;
        var category = _selectedCategory;

        if (hub == null)
        {
            foreach (var h in Levels.Data)
            {
                if (h.Name == "Foxington" && !ArchipelagoHandler.Instance.slotData!.IncludeFoxington) continue;
                var captured = h;
                _items.Add(new MenuItem(captured.Name, () => OpenHub(captured)));
            }
        }
        else if (category == null)
        {
            _items.Add(new MenuItem("< Back", GoBack));
            _items.Add(new MenuItem("Hub", () => Warp(hub.SceneName)));
            
            foreach (Category c in Enum.GetValues(typeof(Category)))
            {
                if (!hub.Entries.ContainsKey(c)) continue;
                var captured = c;
                _items.Add(new MenuItem(captured.ToString(), () => OpenCategory(captured)));
            }
        }
        else
        {
            _items.Add(new MenuItem("< Back", GoBack));
            foreach (var entry in hub.Entries[category.Value])
            {
                var captured = entry;
                _items.Add(new MenuItem(captured.LevelName, () => Warp(captured.SceneName), captured.UnlockItem));
            }
        }

        _cursor = Mathf.Clamp(_cursor, 0, Math.Max(0, _items.Count - 1));
    }

    private string BuildTitle()
    {
        if (_selectedHub == null) return "Level Warp";
        if (_selectedCategory == null) return _selectedHub.Name;
        return $"{_selectedHub.Name} > {_selectedCategory}";
    }

    private void OnGUI()
    {
        if (!_visible) return;

        EnsureStyles();
        
        const float left = X + Padding;
        const float labelWidth = Width - Padding * 2;

        var height = LineHeight + Padding * 2;
        var top = (Screen.height - height) / 3.5f;
        var bottom = top + height; 
        var y = top + Padding;

        if (ArchipelagoHandler.Instance.slotData != null && ArchipelagoHandler.Instance.slotData.MoveRando)
        {
            GUI.Box(new Rect(X, top, Width, height), GUIContent.none, _boxStyle);
            var doubleJump = GetTextWithState("Double Jump", SaveDataHandler.Data.CanDoubleJump);
            var spin = GetTextWithState("Tail Swipe", SaveDataHandler.Data.CanSpin);
            var burrow = GetTextWithState("Burrow", SaveDataHandler.Data.CanBurrow);
            var dive = GetTextWithState("Air Dive", SaveDataHandler.Data.CanDive);
            GUI.Label(new Rect(left, y, Width, LineHeight), $"{doubleJump}   {spin}   {burrow}   {dive}", _labelStyle);
        }

        height = Padding * 2 + LineHeight * (_items.Count + 2);
        top = bottom + Padding;
        bottom = top + height;
        y = top + Padding;
        
        GUI.Box(new Rect(X, top, Width, height), GUIContent.none, _boxStyle);
        GUI.Label(new Rect(left, y, labelWidth, LineHeight), BuildTitle(), _titleStyle);
        y += LineHeight;
        for (var i = 0; i < _items.Count; i++)
        {
            var disabledColoring = _items[i].IsEnabled ? "" : "<color=#999999>";
            var text = i == _cursor
                ? $"<color=yellow>> {_items[i].Label}</color>"
                : $"   {disabledColoring + _items[i].Label + (_items[i].IsEnabled ? "" : "</color>")}";

            GUI.Label(new Rect(left, y, labelWidth, LineHeight), text, _labelStyle);
            y += LineHeight;
        }
        GUI.Label(
            new Rect(left, y, labelWidth, LineHeight),
            $"<color=#ffffff>Move: {MenuUpKey}/{MenuDownKey}   Select: {MenuSelectKey}   Hide: {HideOverlayKey}</color>",
            _labelStyle);
        
        var level = NewSuperLuckysTale_APClient.Levels.GetLevelData(_items[_cursor].Label);
        if (level != null)
        {
             height = Padding * 2 + LineHeight * 6;
            top = bottom + Padding;
            bottom = top + height;
            y = top + Padding;
            
            GUI.Box(new Rect(X, top, Width, height), GUIContent.none, _boxStyle);
            GUI.Label(new Rect(left, y, labelWidth, LineHeight), "Locations Checked", _labelStyle);
            y += LineHeight;
            var baseOffset = 0x100 + (int)level.Hub * 0x20 + level.LevelLocationIndex * 0x4;  
            GUI.Label(new Rect(left, y, labelWidth, LineHeight), $"  {GetTextWithState("Level Page", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x0))}", _labelStyle);
            y += LineHeight;
            GUI.Label(new Rect(left, y, labelWidth, LineHeight), $"  {GetTextWithState("Hidden Page", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x1))}", _labelStyle);
            y += LineHeight;
            GUI.Label(new Rect(left, y, labelWidth, LineHeight), $"  {GetTextWithState("Coin Page", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x2))}", _labelStyle);
            y += LineHeight;
            var ltrPage = GetTextWithState("Page", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x3));
            baseOffset = 0x300 + (int)level.Hub * 0x20 + level.LevelLocationIndex * 0x5;  
            var ltrL = GetTextWithState("L", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x0));
            var ltrU = GetTextWithState("U", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x1));
            var ltrC = GetTextWithState("C", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x2));
            var ltrK = GetTextWithState("K", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x3));
            var ltrY = GetTextWithState("Y", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x4));
            GUI.Label(new Rect(left, y, labelWidth, LineHeight), $"  {ltrL} {ltrU} {ltrC} {ltrK} {ltrY} {ltrPage}", _labelStyle);
            y += LineHeight;
            if (level.LevelName != "Carnival Court") 
                return;
            baseOffset = 0x230;
            var gmStrength = GetTextWithState("HS", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x0));
            var gmFortune = GetTextWithState("FT", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x1));
            var gmBumper = GetTextWithState("BC", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x2));
            var gmChicken = GetTextWithState("CR", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x3));
            var gmTarget = GetTextWithState("TP", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x4));
            var gmArena = GetTextWithState("AF", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x5));
            var gmWhack = GetTextWithState("WM", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x6));
            GUI.Label(new Rect(left, y, labelWidth, LineHeight), $"  Tickets: {gmStrength} {gmFortune} {gmBumper} {gmChicken} {gmTarget} {gmArena} {gmWhack}", _labelStyle);
            return;
        }
            
        var foxingtonLevel = NewSuperLuckysTale_APClient.Levels.GetFoxingtonData(_items[_cursor].Label);
        if (foxingtonLevel != null)
        {
            height = Padding * 2 + LineHeight * 3;
            top = bottom + Padding;
            bottom = top + height;
            y = top + Padding;
            
            GUI.Box(new Rect(X, top, Width, height), GUIContent.none, _boxStyle);
            GUI.Label(new Rect(left, y, labelWidth, LineHeight), "Locations Checked", _labelStyle);
            y += LineHeight;
            var baseOffset = 0x200 + foxingtonLevel.LevelLocationIndex * 0x2;  
            GUI.Label(new Rect(left, y, labelWidth, LineHeight), $"  {GetTextWithState("Medal", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x0))}", _labelStyle);
            y += LineHeight;
            GUI.Label(new Rect(left, y, labelWidth, LineHeight), $"  {GetTextWithState("Hot Dog", ArchipelagoHandler.Instance.IsLocationChecked(baseOffset + 0x1))}", _labelStyle);
            return;
        }
    }

    private string GetTextWithState(string text, bool state) => !state ? $"<color=#999999>{text}</color>" : text;

    private void EnsureStyles()
    {
        if (_labelStyle != null) return;

        _labelStyle = new GUIStyle(GUI.skin.label)
        {
            richText = true,
            fontSize = 14,
            normal = { textColor = Color.white }
        };
        
        var background = new Texture2D(1, 1);
        background.SetPixel(0, 0, new Color(0f, 0f, 0f, Opacity));
        background.Apply();

        _boxStyle = new GUIStyle
        {
            normal = { background = background }
        };

        _titleStyle = new GUIStyle(_labelStyle)
        {
            fontStyle = FontStyle.Bold
        };
    }
}