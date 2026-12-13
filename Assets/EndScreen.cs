using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class EndScreen : MonoBehaviour
{
    // The gate is at X = 60, so passing this value means the player got out
    public float exitX = 61.5f;

    Transform player;
    float timeLimit = 300f;
    float elapsed = 0f;
    string message = "";

    void Start()
    {
        Time.timeScale = 1f;

        GameObject playerObject = GameObject.Find("Player");
        if (playerObject != null) player = playerObject.transform;

        GameTimer timer = GetComponent<GameTimer>();
        if (timer != null) timeLimit = timer.timeLimit;
    }

    void Update()
    {
        if (message != "")
        {
            if (PressedR()) Restart();
            return;
        }

        elapsed += Time.deltaTime;

        if (player != null && player.position.x > exitX)
        {
            EndGame("YOU ESCAPED!");
        }
        else if (elapsed >= timeLimit)
        {
            EndGame("TIME'S UP!");
        }
    }

    void EndGame(string text)
    {
        message = text;
        Time.timeScale = 0f;
    }

    void Restart()
    {
        CrystalPickup.collected = 0;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnGUI()
    {
        if (message == "") return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = Screen.height / 8;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = (message == "YOU ESCAPED!") ? Color.yellow : Color.red;

        GUI.Box(new Rect(0, 0, Screen.width, Screen.height), "");
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), message, style);

        style.fontSize = Screen.height / 20;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(0, Screen.height / 6, Screen.width, Screen.height), "Press R to play again", style);
    }

    bool PressedR()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.R);
#endif
    }
}