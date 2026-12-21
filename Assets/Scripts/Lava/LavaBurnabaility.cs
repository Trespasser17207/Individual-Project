using System;
using Unity.VisualScripting;
using UnityEngine;

public class LavaBurnabaility : MonoBehaviour
{
    // this script is placed on objects that need to determine if they can burn or not
    [Header("Burnabaility")]
    [SerializeField] Boolean CanBurn;
    [SerializeField] Transform spawnPoint; // spawn point for the object if it enters lava
    public void burn()
    {
        // if the object can burn, reset their position to be at their spawn point
        if (CanBurn)
        {
            transform.position = spawnPoint.position;
        }
    } 
}
