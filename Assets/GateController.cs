using UnityEngine;

public class GateController : MonoBehaviour
{
    public float openSpeed = 1.5f;
    public float openDistance = 4f;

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
        // Test key only. Later the crystals will open the gate instead.
        if (Input.GetKeyDown(KeyCode.O))
        {
            Open();
        }

        if (opening)
        {
            transform.position = Vector3.MoveTowards(transform.position, openPos, openSpeed * Time.deltaTime);
        }
    }
}