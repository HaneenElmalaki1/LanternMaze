using UnityEngine;

public class GateController : MonoBehaviour
{
    public float openSpeed = 1.5f;
    public float openDistance = 4f;
    public int crystalsNeeded = 5;

    Vector3 closedPos;
    Vector3 openPos;
    bool opening = false;

    void Start()
    {
        closedPos = transform.position;
        openPos = closedPos + Vector3.up * openDistance;
        Decorate();
    }

    // Gives the gate its own look: glowing gold, dark bars and a green exit light
    void Decorate()
    {
        Material gold = GetComponent<Renderer>().material;
        gold.SetTexture("_BaseMap", null);
        gold.SetColor("_BaseColor", new Color(1f, 0.7f, 0.15f));
        gold.EnableKeyword("_EMISSION");
        gold.SetColor("_EmissionColor", new Color(0.6f, 0.4f, 0.05f));

        Material dark = new Material(gold);
        dark.SetColor("_BaseColor", new Color(0.12f, 0.07f, 0.03f));
        dark.SetColor("_EmissionColor", Color.black);

        // Vertical bars on the side facing the maze
        for (int i = -2; i <= 2; i++)
        {
            AddBar(new Vector3(-0.52f, 0f, i * 0.2f), new Vector3(0.04f, 0.95f, 0.05f), dark);
        }

        // Two horizontal bars
        AddBar(new Vector3(-0.53f, 0.25f, 0f), new Vector3(0.05f, 0.05f, 0.95f), dark);
        AddBar(new Vector3(-0.53f, -0.25f, 0f), new Vector3(0.05f, 0.05f, 0.95f), dark);

        // The light stays in place after the gate opens
        GameObject lightObject = new GameObject("ExitLight");
        lightObject.transform.position = closedPos + new Vector3(-2.5f, 1f, 0f);
        Light exitLight = lightObject.AddComponent<Light>();
        exitLight.type = LightType.Point;
        exitLight.color = new Color(0.2f, 1f, 0.4f);
        exitLight.range = 9f;
        exitLight.intensity = 6f;
    }

    void AddBar(Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.name = "GateBar";
        Destroy(bar.GetComponent<Collider>());
        bar.transform.SetParent(transform, false);
        bar.transform.localPosition = localPosition;
        bar.transform.localScale = localScale;
        bar.GetComponent<Renderer>().material = material;
    }

    public void Open()
    {
        opening = true;
    }

    void Update()
    {
        // The gate opens when the player has collected enough crystals
        if (CrystalPickup.collected >= crystalsNeeded)
        {
            Open();
        }

        if (opening)
        {
            transform.position = Vector3.MoveTowards(transform.position, openPos, openSpeed * Time.deltaTime);
        }
    }
}