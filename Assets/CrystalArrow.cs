using UnityEngine;

public class CrystalArrow : MonoBehaviour
{
    public int showAtCount = 4;

    Transform player;

    void Start()
    {
        GameObject playerObject = GameObject.Find("Player");
        if (playerObject != null) player = playerObject.transform;
    }

    void OnGUI()
    {
        // Show the arrow only when one crystal is left
        if (CrystalPickup.collected != showAtCount) return;
        if (player == null) return;

        // Find the crystal that is left
        CrystalPickup target = FindObjectOfType<CrystalPickup>();
        if (target == null) return;

        // Direction from the player to the crystal, on the ground only
        Vector3 direction = target.transform.position - player.position;
        direction.y = 0f;

        // Compare it with where the player is looking
        float angle = Vector3.SignedAngle(player.forward, direction, Vector3.up);

        // 0 = ahead, 90 = right, -90 = left, 180 = behind
        string arrow = "^";
        if (angle > 22f && angle <= 67f) arrow = "↗";
        else if (angle > 67f && angle <= 112f) arrow = ">";
        else if (angle > 112f && angle <= 157f) arrow = "↘";
        else if (angle > 157f || angle < -157f) arrow = "v";
        else if (angle < -112f) arrow = "↙";
        else if (angle < -67f) arrow = "<";
        else if (angle < -22f) arrow = "↖";

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = Screen.height / 8;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = new Color(0.4f, 0.8f, 1f);

        GUI.Label(new Rect(0, Screen.height / 8f, Screen.width, Screen.height / 4f), arrow, style);
    }
}