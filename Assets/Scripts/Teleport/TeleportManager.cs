
using UnityEngine;
using Yarn.Unity;

public class TeleportManager : MonoBehaviour
{
    [System.Serializable]
    public class Destination
    {
        public string id;
        public Transform point;
    }

    [Header("Player")]
    public Transform player;

    [Header("Destinations")]
    public Destination[] destinations;

    private static TeleportManager instance;

    void Awake()
    {
        instance = this;
        ResolvePlayer();
    }

    void ResolvePlayer()
    {
        if (player != null && player.gameObject.activeInHierarchy)
            return;

        player = FindActivePlayer();
    }

    static Transform FindActivePlayer()
    {
        GameObject[] tagged = GameObject.FindGameObjectsWithTag("Player");
        Transform chosen = null;
        int activeCount = 0;

        foreach (GameObject go in tagged)
        {
            if (go == null || !go.activeInHierarchy)
                continue;

            activeCount++;
            if (chosen == null)
                chosen = go.transform;
        }

        if (activeCount > 1)
        {
            Debug.LogWarning(
                "Multiple active Player objects. Teleport will use " +
                chosen.name +
                ". Disable the old character so only vBasicController_Ivo stays active."
            );
        }

        return chosen;
    }

    [YarnCommand("teleport_to")]
    public static void TeleportTo(string destinationID)
    {
        if (instance == null)
        {
            Debug.LogError("TeleportManager not found!");
            return;
        }

        instance.MovePlayer(destinationID);
    }

    private void MovePlayer(string destinationID)
    {
        ResolvePlayer();

        if (player == null)
        {
            Debug.LogError("Teleport player is missing!");
            return;
        }

        foreach (Destination destination in destinations)
        {
            if (destination.id != destinationID)
                continue;

            if (destination.point == null)
            {
                Debug.LogError("Teleport point is missing!");
                return;
            }

            Vector3 targetPosition = destination.point.position;
            Quaternion targetRotation = destination.point.rotation;

            // Debug BEFORE teleport
            Debug.Log(
                "[TELEPORT] Target ID: " + destinationID +
                " | Spawn: " + destination.point.name +
                " | Target Position: " + targetPosition +
                " | Player Before: " + player.position
            );

            // Prevent door triggers immediately after teleport
            TeleportDoor.BlockTriggersFor(1.5f);

            Rigidbody rb = player.GetComponent<Rigidbody>();
            CharacterController cc =
                player.GetComponent<CharacterController>();

         
if (rb != null)
{
    // Stop previous movement
    rb.linearVelocity = Vector3.zero;
    rb.angularVelocity = Vector3.zero;

    // Update the Rigidbody physics position
    rb.position = targetPosition;
    rb.rotation = targetRotation;

    // Also update the visible Transform
    player.SetPositionAndRotation(
        targetPosition,
        targetRotation
    );

    Physics.SyncTransforms();

    Debug.Log(
        "[TELEPORT CHECK] Target: " + targetPosition +
        " | Rigidbody: " + rb.position +
        " | Transform: " + player.position
    );
}

            else if (cc != null)
            {
                // Temporarily disable CharacterController
                cc.enabled = false;

                player.SetPositionAndRotation(
                    targetPosition,
                    targetRotation
                );

                cc.enabled = true;
            }
            else
            {
                // Regular Transform teleport
                player.SetPositionAndRotation(
                    targetPosition,
                    targetRotation
                );
            }

            Physics.SyncTransforms();

            // Debug AFTER teleport
            Debug.Log(
                "[TELEPORT] Player After: " + player.position
            );

            Debug.Log("Teleported to: " + destinationID);
            return;
        }

        Debug.LogError(
            "Unknown teleport destination: " + destinationID
        );
    }
}
