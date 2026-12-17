using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Level 1";
    private enum Page { Menu, Story, Controls, Loading }
    private Page page;
    private int openedFrame;
    private static readonly Color Mint = new Color32(94, 239, 203, 255);
    private static readonly Color Navy = new Color32(10, 18, 32, 255);

    private Texture2D floor, hero, drone, cover;

    private void Start()
    {
        floor = Resources.Load<Texture2D>("ApexPolish/floor1");
        hero = Resources.Load<Texture2D>("ApexPolish/hero");
        drone = Resources.Load<Texture2D>("ApexPolish/drone");
        cover = Resources.Load<Texture2D>("ApexPolish/cover1");
        // Hide the legacy menu without disabling its script or changing the scene.
        foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (canvas.gameObject.scene == gameObject.scene) canvas.enabled = false;
        }
        if (UnityEngine.EventSystems.EventSystem.current != null)
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
    }

    public void StartGame()
    {
        if (page != Page.Menu) return;
        page = Page.Story;
        openedFrame = Time.frameCount;
    }

    private void Update()
    {
        if (page == Page.Loading || Time.frameCount == openedFrame) return;
        Keyboard keys = Keyboard.current;
        if (keys == null) return;
        if (page == Page.Menu)
        {
            if (keys.enterKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame) StartGame();
            return;
        }
        if (keys.escapeKey.wasPressedThisFrame) BeginMission();
        else if (keys.enterKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame) Advance();
    }

    private void Advance()
    {
        if (page == Page.Story) page = Page.Controls;
        else if (page == Page.Controls) BeginMission();
    }

    private void BeginMission()
    {
        if (page == Page.Loading) return;
        page = Page.Loading;
        ScoreManager.Reset();
        RunUpgrades.Reset();
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    private static void Fill(Rect bounds, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(bounds, Texture2D.whiteTexture);
        GUI.color = previous;
    }

    private static void Label(Rect bounds, string text, int size, Color color, bool bold = false)
    {
        var style = new GUIStyle(GUI.skin.label);
        style.normal.textColor = color;
        style.fontSize = size;
        style.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        style.alignment = TextAnchor.MiddleLeft;
        style.wordWrap = true;
        GUI.Label(bounds, text, style);
    }

    private static bool Button(Rect bounds, string text, bool primary)
    {
        bool hover = bounds.Contains(Event.current.mousePosition);
        Color background = primary ? Mint : new Color32(44, 64, 86, 255);
        Fill(bounds, hover ? Color.Lerp(background, Color.white, 0.22f) : background);
        var style = new GUIStyle(GUIStyle.none);
        style.fontSize = 19;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = primary ? Navy : Color.white;
        style.hover.textColor = style.active.textColor = style.normal.textColor;
        return GUI.Button(bounds, text, style);
    }

    private static void Control(int row, string key, string action)
    {
        float y = 145 + row * 39;
        Label(new Rect(68, y, 230, 37), key, 19, Mint, true);
        Label(new Rect(310, y, 520, 37), action, 20, Color.white);
    }

    private static void DrawSprite(Texture2D sprite, Rect bounds)
    {
        if (sprite != null) GUI.DrawTexture(bounds, sprite, ScaleMode.ScaleToFit);
    }

    private void DrawMenu()
    {
        Rect arena = new Rect(432, 40, 428, 480);
        if (floor != null) GUI.DrawTexture(arena, floor, ScaleMode.ScaleAndCrop);
        Fill(arena, new Color32(5, 17, 34, 90));
        DrawSprite(cover, new Rect(480, 96, 96, 96));
        DrawSprite(cover, new Rect(688, 360, 105, 105));
        DrawSprite(hero, new Rect(479, 251, 136, 102));
        if (drone != null)
        {
            float width = Mathf.Min(118f, 88f * drone.width / drone.height);
            float height = width * drone.height / drone.width;
            GUI.DrawTextureWithTexCoords(new Rect(755 - width / 2, 154 - height / 2, width, height),
                drone, new Rect(1, 0, -1, 1));
        }
        Fill(new Rect(432, 40, 4, 480), Mint);
        Label(new Rect(52, 63, 340, 35), "RV GAMES", 18, Mint, true);
        Label(new Rect(46, 100, 376, 132), "APEX", 105, Color.white, true);
        Label(new Rect(52, 244, 344, 99), "Your wife is aboard the alien ship. Reach the Chief before Earth falls.", 21, Color.white);
        if (Button(new Rect(54, 360, 323, 56), "Start Mission  [Enter]", true)) StartGame();
        if (Button(new Rect(54, 429, 323, 48), "How to Play", false))
        {
            page = Page.Controls;
            openedFrame = Time.frameCount;
        }
    }

    private void OnGUI()
    {
        if (page == Page.Loading) return;
        Fill(new Rect(0, 0, Screen.width, Screen.height), Navy);
        float scale = Mathf.Min(Screen.width / 900f, Screen.height / 560f);
        Vector3 origin = new Vector3((Screen.width - 900 * scale) / 2,
                                     (Screen.height - 560 * scale) / 2, 0);
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(origin, Quaternion.identity, new Vector3(scale, scale, 1));
        if (page == Page.Menu)
        {
            DrawMenu();
            GUI.matrix = previous;
            return;
        }
        bool story = page == Page.Story;
        Fill(new Rect(32, 20, 836, 520), new Color32(20, 34, 53, 255));
        Fill(new Rect(32, 20, 836, 4), Mint);
        Label(new Rect(68, 43, 750, 28), "APEX   /   MISSION BRIEFING", 17, Mint, true);
        Label(new Rect(68, 75, 760, 58), story ? "The Last Mission" : "How to Play", 40, Color.white, true);
        if (story)
        {
            Label(new Rect(68, 146, 754, 86), "An alien warship has landed on Earth. Your wife is among the captives aboard it.", 25, Color.white);
            Label(new Rect(68, 237, 754, 100), "You slipped aboard alone through the Docking Bay. Two generals guard the route to the Command Deck, where the Chief holds your wife.", 23, Color.white);
            Label(new Rect(68, 354, 754, 90), "Fight through nine stages. Take the generals' technology and reach the Chief before the ship destroys Earth.", 22, Mint, true);
        }
        else
        {
            Control(0, "WASD / Arrow keys", "Move around cover");
            Control(1, "Mouse", "Aim");
            Control(2, "Hold left click", "Fire");
            Control(3, "Q", "Cycle through unlocked weapons");
            Control(4, "Hold Left Shift", "Raise the shield after General 2");
            Control(5, "H", "Show help in Chapter 1");
            Label(new Rect(68, 383, 760, 74), "Collect energy for weapons and shields. Defeat generals to unlock gear. When the room is clear, follow the green EXIT marker.", 19, Color.white);
        }
        bool skip = Button(new Rect(68, 470, 164, 48), story ? "Skip  [Esc]" : "Main Menu", false);
        bool next = Button(new Rect(536, 470, 296, 48), story ? "Continue  [Enter]" : "Begin Mission  [Enter]", true);
        GUI.matrix = previous;
        if (skip && !story) page = Page.Menu;
        else if (skip) BeginMission();
        else if (next) Advance();
    }
}
