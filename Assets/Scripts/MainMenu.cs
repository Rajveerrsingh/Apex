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

    public void StartGame()
    {
        if (page != Page.Menu) return;
        foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (canvas.gameObject.scene == gameObject.scene) canvas.enabled = false;
        }
        if (UnityEngine.EventSystems.EventSystem.current != null)
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        page = Page.Story;
        openedFrame = Time.frameCount;
    }

    private void Update()
    {
        if (page == Page.Menu || page == Page.Loading || Time.frameCount == openedFrame) return;
        Keyboard keys = Keyboard.current;
        if (keys == null) return;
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

    private void OnGUI()
    {
        if (page == Page.Menu || page == Page.Loading) return;
        Fill(new Rect(0, 0, Screen.width, Screen.height), Navy);
        float scale = Mathf.Min(Screen.width / 900f, Screen.height / 560f);
        Vector3 origin = new Vector3((Screen.width - 900 * scale) / 2,
                                     (Screen.height - 560 * scale) / 2, 0);
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(origin, Quaternion.identity, new Vector3(scale, scale, 1));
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
        bool skip = story && Button(new Rect(68, 470, 164, 48), "Skip  [Esc]", false);
        bool next = Button(new Rect(536, 470, 296, 48), story ? "Continue  [Enter]" : "Begin Mission  [Enter]", true);
        GUI.matrix = previous;
        if (skip) BeginMission();
        else if (next) Advance();
    }
}
