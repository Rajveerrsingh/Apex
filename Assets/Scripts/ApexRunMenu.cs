using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-200)]
public sealed class ApexRunMenu : MonoBehaviour
{
    private enum ScreenState { Playing, Paused, Defeat, Loading }
    private ScreenState state;
    private float priorScale;
    private bool priorAudioPause;
    private GUIStyle heading, caption, button;
    private static readonly Color Mint = new Color32(94, 239, 203, 255);
    private static readonly Color Navy = new Color32(10, 18, 32, 255);

    private void Update()
    {
        if (state == ScreenState.Defeat || state == ScreenState.Loading) return;
        Keyboard keys = Keyboard.current;
        if (keys == null || !(keys.pKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame)) return;

        if (state == ScreenState.Paused)
        {
            Resume();
            return;
        }
        if (Time.timeScale <= 0f) return;
        priorScale = Time.timeScale;
        priorAudioPause = AudioListener.pause;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        state = ScreenState.Paused;
    }

    private void Resume()
    {
        Time.timeScale = priorScale;
        AudioListener.pause = priorAudioPause;
        state = ScreenState.Playing;
    }

    public void ShowDefeat()
    {
        if (state == ScreenState.Loading) return;
        if (state == ScreenState.Paused) Resume();
        state = ScreenState.Defeat;
        Time.timeScale = 0f;
    }

    private void OnDisable()
    {
        if (state == ScreenState.Paused) Resume();
        if (state == ScreenState.Defeat) Time.timeScale = 1f;
    }

    private void Navigate(string scene, bool retry = false)
    {
        if (state == ScreenState.Loading) return;
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError("Missing build scene: " + scene);
            return;
        }
        if (state == ScreenState.Paused) Resume();
        state = ScreenState.Loading;
        Time.timeScale = 1f;
        ScoreManager.Reset();
        if (!retry) RunUpgrades.Reset();
        SceneManager.LoadScene(scene);
    }

    private static GUIStyle Centered(int size, Color color)
    {
        var style = new GUIStyle(GUIStyle.none);
        style.fontSize = size;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = color;
        return style;
    }

    private static void Paint(Rect area, Color color)
    {
        Color saved = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = saved;
    }

    private bool Choice(float y, string label, bool primary = false)
    {
        Rect area = new Rect(48, y, 344, 52);
        Color background = primary ? Mint : new Color32(41, 62, 84, 255);
        if (area.Contains(Event.current.mousePosition))
            background = Color.Lerp(background, Color.white, 0.2f);
        Paint(area, background);
        button.normal.textColor = primary ? Navy : Color.white;
        button.hover.textColor = button.active.textColor = button.normal.textColor;
        return GUI.Button(area, label, button);
    }

    private void OnGUI()
    {
        if (state != ScreenState.Paused && state != ScreenState.Defeat) return;
        if (heading == null)
        {
            heading = Centered(38, Color.white);
            caption = Centered(16, Mint);
            button = Centered(20, Color.white);
        }
        bool lost = state == ScreenState.Defeat;
        float height = lost ? 318f : 384f;
        float scale = Mathf.Min(1.4f, Screen.width / 480f, Screen.height / (height + 40f));
        var origin = new Vector3((Screen.width - 440 * scale) / 2,
            (Screen.height - height * scale) / 2, 0);
        Matrix4x4 saved = GUI.matrix;
        int depth = GUI.depth;
        try
        {
            GUI.depth = -100;
            Paint(new Rect(0, 0, Screen.width, Screen.height), new Color32(3, 8, 18, 188));
            GUI.matrix = Matrix4x4.TRS(origin, Quaternion.identity, new Vector3(scale, scale, 1));
            Paint(new Rect(0, 0, 440, height), Navy);
            Paint(new Rect(0, 0, 440, 4), Mint);
            GUI.Label(new Rect(0, 32, 440, 58), lost ? "GAME OVER" : "PAUSED", heading);
            GUI.Label(new Rect(0, 91, 440, 32), lost ? $"Score   {ScoreManager.Score:N0}" : "P or Esc to resume", caption);

            if (lost)
            {
                if (Choice(148, "Retry", true)) Navigate(SceneManager.GetActiveScene().name, true);
                else if (Choice(214, "Main Menu")) Navigate("MainMenu");
            }
            else
            {
                if (Choice(148, "Resume", true)) Resume();
                else
                {
                    string scene = SceneManager.GetActiveScene().name;
                    string label = scene.StartsWith("Level ") ? "Restart Stage " + scene.Substring(6) : "Restart Stage";
                    if (Choice(214, label)) Navigate(scene, retry: true);
                    else if (Choice(280, "Main Menu")) Navigate("MainMenu");
                }
            }
        }
        finally
        {
            GUI.matrix = saved;
            GUI.depth = depth;
        }
    }
}
