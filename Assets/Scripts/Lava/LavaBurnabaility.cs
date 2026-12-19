using System;
using Unity.VisualScripting;
using UnityEngine;

public class LavaBurnabaility : MonoBehaviour
{
    [Header("Burnabaility")]
    [SerializeField] Boolean CanBurn;
    [SerializeField] Transform spawnPoint;


    public void burn()
    {
        if (CanBurn)
        {
            transform.position = spawnPoint.position;
        }
    } 
}
