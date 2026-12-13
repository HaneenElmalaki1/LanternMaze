using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CrystalPickup : MonoBehaviour
{
    public float pickupDistance = 2f;

    // Shared by all crystals: how many the player has collected
    public static int collected = 0;

    Transform player;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetCount()
    {
        collected = 0;
    }

    void Start()
    {
        GameObject playerObject = GameObject.Find("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        // Distance on the ground only (ignore height)
        Vector3 difference = player.position - transform.position;
        difference.y = 0f;

        if (difference.magnitude <= pickupDistance && PressedE())
        {
            collected++;
            Debug.Log("Crystals collected: " + collected);
            Destroy(gameObject);
        }
    }

    bool PressedE()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }
}