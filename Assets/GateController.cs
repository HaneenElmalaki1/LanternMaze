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