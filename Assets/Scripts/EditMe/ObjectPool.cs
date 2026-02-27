using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class ObjectPool : MonoBehaviour
{
    // create a field for the prefab GameObject. 

    [SerializeField] GameObject bullet;

    // create a field for the number of GameObjects to spawn

    [SerializeField] int poolSize = 15;

    // create a list of GameObjects called _pool which will hold references to all spawned GameObjects

    List<GameObject> _pool = new List<GameObject>();

    // in Awake, spawn the appropriate amount of bullets. 
    // be sure to disable them and add them to your list as you go. 

    private void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject currentBullet = Instantiate(bullet);
            currentBullet.SetActive(false);
            _pool.Add(currentBullet);
        }
    }

    // create a method called GetGameObject which returns a GameObject. 
    // It should look for a GameObject which is not active, returning the first one that it finds. 
    // If there is no inactive one, return null. 

    public GameObject GetGameObject()
    {
        foreach (GameObject currentBullet in _pool)
        {
            if (currentBullet.activeInHierarchy == false)
            {
                return currentBullet;
            }
            else continue;
        }

        return null;
    }
}
