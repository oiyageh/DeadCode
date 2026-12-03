using UnityEngine;
public class DoorTeleport : MonoBehaviour
{
    [Header("Room Spawn Points")]
    public Transform roomASpawn;
    public Transform roomBSpawn;
    [Header("Interaction")]
    public GameObject interactionIcon;
    public KeyCode interactionKey = KeyCode.E;
    private Transform player;
    private bool playerNearby = false;
    // Which room the player is currently in
    private bool inRoomA = true;
    void Start()
    {
        if (interactionIcon != null)
            interactionIcon.SetActive(false);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            playerNearby = true;
            if (interactionIcon != null)
                interactionIcon.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            player = null;
            if (interactionIcon != null)
                interactionIcon.SetActive(false);
        }
    }
    void Update()
    {
        if (playerNearby && Input.GetKeyDown(interactionKey))
        {
            TeleportPlayer();
        }
    }
    void TeleportPlayer()
    {
        if (player == null)
            return;
        CharacterController controller =
            player.GetComponent<CharacterController>();
        if (controller != null)
            controller.enabled = false;
        if (inRoomA)
        {
            player.position = roomBSpawn.position;
            player.rotation = roomBSpawn.rotation;
            inRoomA = false;
        }
        else
        {
            player.position = roomASpawn.position;
            player.rotation = roomASpawn.rotation;
            inRoomA = true;
        }
        if (controller != null)
            controller.enabled = true;
        playerNearby = false;
        player = null;
        if (interactionIcon != null)
            interactionIcon.SetActive(false);
    }
}