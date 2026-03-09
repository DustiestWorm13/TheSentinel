using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    //Values to be changed
    public float maxHealth = 100.0f;
    public float currentHealth;
    public int resources;

    //Values that will not be changed
    public int treeValue = 1;
    public int platformValue = 3;
    public int rampValue = 2;

    //Vector for when the Sentinel is defeated
    public Vector3 sentinelLastLocation;

    void Start()
    {
        //Set up health and resources
        currentHealth = maxHealth;
        resources = 10;
    }

    public void loseHealth(float damageAmount)
    {
        //Check if the player will die on the next hit
        if (currentHealth - damageAmount <= 0)
        {
            //Die function
            die();
        }
        else
        {
            //Reduce the player's health by a set amount
            currentHealth -= damageAmount;
            Debug.Log(currentHealth);
        }
    }

    public void gainHealth(float healthAmount)
    {
        //Check if the player's health will go above maximum value when healing
        if (currentHealth > maxHealth - healthAmount)
        {
            //Max out the player's health
            currentHealth = maxHealth;
        }
        else
        {
            //Increase the player's current health by a set amount
            currentHealth += healthAmount;
        }
    }

    public void useResources(int resourceAmount)
    {
        //Reduce the amount of resources by a set amount
        resources -= resourceAmount;
    }

    public void gainResources(int resourceAmount)
    {
        //Increase the amount of resources by a set amount
        resources += resourceAmount;
    }

    private void die()
    {
        //Load into the defeat scene
        SceneManager.LoadScene(1);
    }

    public void defeatSentinel(Vector3 sentinel)
    {
        //Set the Sentinel's location before it is defeated - required in cases where the Sentinel would move
        sentinelLastLocation = sentinel;
    }
}
