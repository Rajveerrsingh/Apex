using UnityEngine;
using UnityEngine.InputSystem;

// One reserved display, above the orthographic playfield. Not part of the Hero
// object, so it and the viewport remain stable when the hero dies.
public sealed class ApexRunHud : MonoBehaviour
{
    private const float HeaderHeight = 70f;
    private static readonly string[] ChapterNames = { "Docking Bay", "Foundry", "Command Deck" };
    private static readonly string[] RoomNames = {
        "Arrival Bay", "Freight Checkpoint", "General 1",
        "Assembly Line", "Furnace Hall", "General 2",
        "Relay Station", "Control Room", "The Chief"
    };
    private static readonly string[] Goals = {
        "Clear the patrol drones.", "Clear the freight guards.", "Defeat General 1."
    };
    private static readonly Color Plate = new Color32(12, 18, 29, 255);
    private static readonly Color Rule = new Color32(49, 62, 80, 255);
    private static readonly Color Ink = new Color32(239, 245, 255, 255);
    private static readonly Color Low = new Color32(166, 184, 205, 255);
    private static readonly Color Red = new Color32(255, 113, 126, 255);
    private static readonly Color Amber = new Color32(250, 191, 100, 255);
    private static readonly Color Mint = new Color32(87, 244, 173, 255);
    private static readonly Color[] Accents = {
        new Color32(104, 224, 248, 255), new Color32(255, 178, 105, 255),
        new Color32(209, 164, 255, 255)
    };

    private RoomController room;
    private GameObject roomExit;
    private BossController boss;
    private HeroHealth hero;
    private HeroEnergy energy;
    private HeroShoot weapon;
    private HeroShield shield;
    private Camera view;
    private Texture2D portrait;
    private GUIStyle title, small, number, centered, percentage;
    private int stage, chapter;
    private int lastWidth = -1, lastHeight = -1;
    private float scale = 1f, headerPixels, helpUntil;

    public void Install(RoomController owner, int level, HeroHealth source, GameObject exit, BossController target)
    {
        room = owner;
        roomExit = exit;
        boss = target;
        stage = level;
        chapter = (stage - 1) / 3;
        hero = source;
        view = Camera.main;
        portrait = Resources.Load<Texture2D>("ApexPolish/portrait");
        if (hero != null)
        {
            energy = hero.GetComponent<HeroEnergy>();
            weapon = hero.GetComponent<HeroShoot>();
            shield = hero.GetComponent<HeroShield>();
            // Hide these two original Canvas widgets, not the game-over panel.
            var root = hero.transform.parent != null ? hero.transform.parent : hero.transform;
            foreach (var old in root.GetComponentsInChildren<ScoreUI>(true)) old.gameObject.SetActive(false);
            foreach (var old in root.GetComponentsInChildren<EnergyBarUI>(true)) old.gameObject.SetActive(false);
        }
        helpUntil = stage == 1 ? Time.unscaledTime + 9f : 0f;
        ResizeViewport();
    }

    private void Update()
    {
        ResizeViewport();
        if (chapter == 0 && Time.timeScale > 0f && Keyboard.current != null
            && Keyboard.current.hKey.wasPressedThisFrame)
            helpUntil = Time.unscaledTime < helpUntil ? 0f : Time.unscaledTime + 12f;
    }

    private void ResizeViewport()
    {
        if (room == null || (Screen.width == lastWidth && Screen.height == lastHeight)) return;
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        scale = Mathf.Min(1.2f, Mathf.Min(lastWidth / 760f, lastHeight / 390f));
        scale = Mathf.Max(0.01f, scale);
        headerPixels = HeaderHeight * scale;
        if (view == null || lastHeight - headerPixels <= 1f) return;
        view.rect = new Rect(0f, 0f, 1f, 1f - headerPixels / lastHeight);
        view.aspect = lastWidth / (lastHeight - headerPixels);
    }

    private void OnGUI()
    {
        if (room == null || Event.current.type != EventType.Repaint) return;
        if (title == null)
        {
            title = Style(15, FontStyle.Bold, TextAnchor.MiddleLeft);
            small = Style(12, FontStyle.Normal, TextAnchor.MiddleLeft);
            number = Style(14, FontStyle.Bold, TextAnchor.MiddleLeft);
            percentage = Style(14, FontStyle.Bold, TextAnchor.MiddleRight);
            centered = Style(12, FontStyle.Bold, TextAnchor.MiddleCenter);
        }

        float w = Screen.width / scale;
        float h = Screen.height / scale;
        var previousMatrix = GUI.matrix;
        var previousColor = GUI.color;
        try
        {
            GUI.matrix = previousMatrix * Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            GUI.color = Color.white;
            DrawHeader(w);
            if (Time.timeScale > 0f) DrawExit(w, h);
        }
        finally
        {
            GUI.matrix = previousMatrix;
            GUI.color = previousColor;
        }
    }

    private void DrawHeader(float w)
    {
        Color tone = Accents[chapter];
        Fill(new Rect(0, 0, w, HeaderHeight), Plate);
        Fill(new Rect(0, 0, w, 2), tone);
        Fill(new Rect(0, HeaderHeight - 1, w, 1), Rule);

        Fill(new Rect(14, 9, 43, 43), Rule);
        Fill(new Rect(15, 10, 41, 41), new Color32(23, 36, 54, 255));
        if (portrait != null)
            GUI.DrawTexture(new Rect(17, 12, 37, 37), portrait, ScaleMode.ScaleToFit);
        Text(new Rect(66, 8, 136, 21), "APEX  /  STAGE " + stage, title, Ink);
        Text(new Rect(66, 31, 136, 20), ChapterNames[chapter], small, tone);

        Divider(204);
        int maxHp = hero != null ? Mathf.Max(1, hero.MaxHealth) : 1;
        int hp = hero != null ? Mathf.Clamp(hero.CurrentHealth, 0, maxHp) : 0;
        Text(new Rect(215, 8, 95, 20), $"HP  {hp}/{maxHp}", number, Red);
        int segments = Mathf.Min(maxHp, 10);
        if (maxHp > segments) Bar(new Rect(215, 34, 92, 9), hp / (float)maxHp, Red);
        else
            for (int i = 0; i < segments; i++)
                Fill(new Rect(215 + i * (94f / segments), 34, 94f / segments - 3, 9), i < hp ? Red : Rule);

        Divider(318);
        float fill = energy != null && energy.Max > 0f ? energy.Current / energy.Max : 0f;
        int percent = Mathf.RoundToInt(Mathf.Clamp01(fill) * 100f);
        Text(new Rect(330, 7, 75, 23), "ENERGY", number, Amber);
        Text(new Rect(407, 7, 56, 23), percent + "%", percentage, Amber);
        Bar(new Rect(330, 34, 133, 9), fill, Amber);

        Divider(474);
        Text(new Rect(486, 8, 124, 20), weapon != null ? weapon.CurrentWeaponName : "—", number, Ink);
        string shieldHint = shield != null && shield.IsRaised ? "SHIELD ACTIVE" : "Q swap  /  Shift shield";
        string equipment = RunUpgrades.Has(ApexUpgrade.Shield) ? shieldHint
            : RunUpgrades.Has(ApexUpgrade.PulseGun) ? "Q to swap" : "Starting weapon";
        Text(new Rect(486, 30, 122, 20), equipment, small, Low);

        Divider(610);
        Text(new Rect(622, 8, 136, 20), "SCORE  " + ScoreManager.Score.ToString("N0"), number, Ink);
        Text(new Rect(622, 30, 135, 20), RoomNames[stage - 1], small, tone);

        // Wide layouts leave the activity message in the same strip; narrower
        // layouts put it in the slim second line, still outside the playfield.
        string context = Context(out Color contextColor);
        if (boss != null && !boss.IsDefeated && boss.MaxHealth > 0 &&
            hero != null && hero.CurrentHealth > 0)
        {
            float labelWidth = Mathf.Min(w - 210f, small.CalcSize(new GUIContent(context)).x + 12f);
            Text(new Rect(14, 52, labelWidth, 17), context, small, contextColor);
            Rect track = new Rect(14 + labelWidth, 56, w - labelWidth - 28, 9);
            Bar(track, boss.CurrentHealth / (float)boss.MaxHealth, Red);
            if (stage == 9)
            {
                for (int i = 1; i <= 2; i++)
                {
                    float boundary = track.x + track.width * i / 3f;
                    Fill(new Rect(boundary - 1, track.y, 2, track.height), Plate);
                }
            }
            return;
        }
        if (w >= 1190f)
        {
            Divider(761);
            Text(new Rect(773, 10, w - 787, 36), context, small, contextColor);
        }
        else
        {
            Fill(new Rect(14, 53, w - 28, 1), Rule);
            Text(new Rect(14, 54, w - 28, 15), context, small, contextColor);
        }
    }

    private string Context(out Color color)
    {
        color = Low;
        if (hero != null && hero.CurrentHealth <= 0) return "";
        string notice = RunUpgrades.CurrentNotice;
        if (!string.IsNullOrEmpty(notice)) { color = Mint; return notice; }
        if (boss != null && !boss.IsDefeated)
        {
            color = stage == 9 ? Accents[2] : Amber;
            int hp = boss.CurrentHealth;
            int max = boss.MaxHealth;
            string phase = stage != 9 ? "" : (hp / (float)max > 2f / 3f ? "Armored  /  "
                : hp / (float)max > 1f / 3f ? "Enraged  /  " : "Overload  /  ");
            string help = chapter == 0 && Time.unscaledTime < helpUntil ? "   |   WASD move  /  Mouse aim and fire" : "";
            return $"{RoomNames[stage - 1]}  /  {phase}{hp}/{max} HP{help}"
                + (chapter == 0 ? "   [H: Help]" : "");
        }
        if (room.IsCleared)
        {
            color = Mint;
            return stage == 9 ? "Chief defeated" : "Exit open. Head to the green marker.";
        }
        if (chapter == 0)
        {
            return Time.unscaledTime < helpUntil
                ? Goals[stage - 1] + "  WASD or arrows: move  /  Mouse: aim  /  Left-click: fire  /  Pickups refill energy  [H]"
                : Goals[stage - 1] + "   [H: Help]";
        }
        return "";
    }

    private void DrawExit(float w, float h)
    {
        if (view == null || !room.IsCleared || roomExit == null || !roomExit.activeInHierarchy) return;
        Vector3 pt = view.WorldToScreenPoint(roomExit.transform.position);
        if (pt.z <= 0f) return;
        float screenY = h - pt.y / scale;
        var marker = new Rect(Mathf.Clamp(pt.x / scale - 25, 5, w - 55),
            Mathf.Clamp(screenY - 39, HeaderHeight + 3, h - 20), 50, 18);
        Fill(marker, Plate);
        Fill(new Rect(marker.x, marker.y + 17, marker.width, 1), Mint);
        Text(marker, "EXIT", centered, Mint);
    }

    private void Divider(float x) => Fill(new Rect(x, 12, 1, 35), Rule);

    private void Bar(Rect r, float value, Color color)
    {
        Fill(r, Rule);
        r.width *= Mathf.Clamp01(value);
        if (r.width > 0f) Fill(r, color);
    }

    private static GUIStyle Style(int size, FontStyle weight, TextAnchor align)
    {
        return new GUIStyle(GUI.skin.label)
        {
            fontSize = size, fontStyle = weight, alignment = align,
            wordWrap = false, clipping = TextClipping.Clip, padding = new RectOffset(0, 0, 0, 0)
        };
    }

    private static void Text(Rect r, string s, GUIStyle style, Color color)
    {
        style.normal.textColor = color;
        GUI.Label(r, s, style);
    }

    private static void Fill(Rect r, Color c)
    {
        var old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }
}
