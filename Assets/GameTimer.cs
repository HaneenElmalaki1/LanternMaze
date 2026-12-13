using UnityEngine;

public class GameTimer : MonoBehaviour
{
    public float timeLimit = 300f;

    float timeLeft;
    bool running = true;
    GUIStyle style;

    void Start()
    {
        timeLeft = timeLimit;
    }

    void Update()
    {
        if (!running) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            running = false;
        }
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = 36;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.UpperCenter;
        }

        style.normal.textColor = (timeLeft <= 30f) ? Color.red : Color.white;

        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);
        GUI.Label(new Rect(0, 20, Screen.width, 60), string.Format("{0:00}:{1:00}", minutes, seconds), style);
    }
}