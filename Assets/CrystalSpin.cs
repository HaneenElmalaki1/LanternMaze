using UnityEngine;

public class CrystalSpin : MonoBehaviour
{
    public float spinSpeed = 60f;
    public float floatHeight = 0.2f;
    public float floatSpeed = 2f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        float offset = Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = startPos + new Vector3(0f, offset, 0f);
    }
}