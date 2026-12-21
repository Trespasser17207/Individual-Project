using System.Runtime.CompilerServices;
using UnityEngine;

public class LavaInteraction : MonoBehaviour
{
    private BoxCollider collider;

    [Header("Pickup Settings")]
    [SerializeField] GameObject Player;

    private HealthSystem playerHealthSys;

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
        timer += Time.deltaTime;
        if (timer > 1f)
        {
            if (playerInLava && Player != null)
            {
                int randomDamage = Random.Range(50, 100);
                playerHealthSys.burn(randomDamage);
                Debug.Log(playerInLava);
            }
            
            timer = 0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject != Player && other != null)
        {
            LavaBurnabaility otherBurnability = (LavaBurnabaility)other.GetComponent(typeof(LavaBurnabaility));
            if (otherBurnability != null)
            {
                otherBurnability.burn();
            }
            
        }
        else
        {
            playerInLava = true;

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == Player)
        {
            playerInLava = false;
        }
    }
}
