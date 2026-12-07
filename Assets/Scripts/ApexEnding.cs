using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ApexEnding : MonoBehaviour
{
    private int choice;

    private void Update()
    {
        Keyboard keys = Keyboard.current;
        if (keys == null) return;
        if (choice == 0)
        {
            if (keys.digit1Key.wasPressedThisFrame || keys.numpad1Key.wasPressedThisFrame) choice = 1;
            else if (keys.digit2Key.wasPressedThisFrame || keys.numpad2Key.wasPressedThisFrame) choice = 2;
        }
        else if (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    private void OnGUI()
    {
        float width = Mathf.Min(660f, Screen.width - 30f);
        float height = Mathf.Min(290f, Screen.height - 30f);
        var frame = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.Box(frame, GUIContent.none);
        GUILayout.BeginArea(new Rect(frame.x + 24f, frame.y + 18f, frame.width - 48f, frame.height - 36f));
        var heading = new GUIStyle(GUI.skin.label) { fontSize = 25, fontStyle = FontStyle.Bold, wordWrap = true };
        var body = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
        GUILayout.Label(choice == 0 ? "THE CHIEF HAS FALLEN" : "APEX COMPLETE", heading);
        GUILayout.Space(8f);
        if (choice == 0)
        {
            GUILayout.Label("The ship is collapsing. You have time for one choice.", body);
            GUILayout.Space(12f);
            GUILayout.Label("1  Save your wife", body);
            GUILayout.Label("2  Save the world", body);
        }
        else
        {
            GUILayout.Label(choice == 1
                ? "You reached your wife in time. She tells you she's pregnant as you escape. Earth survives, but much of it is left in ruins."
                : "You stopped the ship from destroying Earth, but couldn't save your wife. Her last message tells you she was pregnant.", body);
            GUILayout.Space(12f);
            GUILayout.Label("Final score: " + ScoreManager.Score, body);
            GUILayout.Label("Press Enter to return to the main menu.", body);
        }
        GUILayout.EndArea();
    }
}
