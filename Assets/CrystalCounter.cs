using UnityEngine;

public class CrystalCounter : MonoBehaviour
{
    public int totalCrystals = 5;

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = Screen.height / 18;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = new Color(0.4f, 0.8f, 1f);

        string text = "Crystals: " + CrystalPickup.collected + " / " + totalCrystals;
        GUI.Label(new Rect(20f, 20f, Screen.width / 2f, Screen.height / 8f), text, style);
    }
}