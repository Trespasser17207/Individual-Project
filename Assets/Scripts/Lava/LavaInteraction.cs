using System.Runtime.CompilerServices;
using UnityEngine;

public class LavaInteraction : MonoBehaviour
{
    private BoxCollider collider;

    [Header("Pickup Settings")]
    [SerializeField] GameObject Player;

    private HealthSystem playerHealthSys; // health system instance

    private float damage;
    private float timer;
    private bool playerInLava;

    private void Start()
    {
        collider = gameObject.GetComponent<BoxCollider>();
        playerHealthSys = Player.GetComponent<HealthSystem>();
    }

    private void Update()
    {
        timer += Time.deltaTime; // add to timer with time
        if (timer > 1f) // if one second has passed
        {
            if (playerInLava && Player != null) // player in lava?
            {
                int randomDamage = Random.Range(50, 100); // determine damage
                playerHealthSys.burn(randomDamage); // deal damage to player
                Debug.Log(playerInLava);
            }
            
            timer = 0f; // reset timer
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject != Player && other != null) // if object in lava is not the player
        {
            LavaBurnabaility otherBurnability = (LavaBurnabaility)other.GetComponent(typeof(LavaBurnabaility)); // check for burnablilty
            if (otherBurnability != null) // has burnability
            {
                otherBurnability.burn(); // burn
            }
            
        }
        else // object in lava is the player
        {
            playerInLava = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == Player) // player exits lava
        {
            playerInLava = false;
        }
    }
}
