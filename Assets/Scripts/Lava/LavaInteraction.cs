using UnityEngine;

public class LavaInteraction : MonoBehaviour
{
    private BoxCollider collider;

    [Header("Pickup Settings")]
    [SerializeField] GameObject Player;

    private void Start()
    {
        collider = gameObject.GetComponent<BoxCollider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name);
        if (other.gameObject != Player)
        {

        }
    }
}
