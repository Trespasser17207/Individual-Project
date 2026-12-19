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
        Debug.Log(timer);
        if (timer > 1f)
        {
            if (playerInLava)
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
        Debug.Log(other.gameObject.name);
        if (other.gameObject != Player)
        {
            LavaBurnabaility otherBurnability = (LavaBurnabaility)other.GetComponent(typeof(LavaBurnabaility));
            otherBurnability.burn();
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
