using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{

    public int playerHP = 0;
    public int playerShield = 0;

    public int playerMaxHP = 6;
    public int playerMaxShield = 5;
    // Start is called before the first frame update
    void Start()
    {
        playerHP = 6;
        playerShield = 5;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerHP <= 0)
        {
            print("YouDied!");

            SceneManager.LoadScene(3);
        }

        if (this.transform.position.y < -100)
        {
            takeDamage(1000);
        }
    }

    public void takeDamage(int a)
    {
        if (playerShield > 0)
        {
            int b = a - playerShield;
            if (b > 0)
            {
                playerShield = 0;
                playerHP -= b;
            }
            else
            {
                playerShield -= a;
            }
        }
        else
        {
            playerHP -= a;
        }
    }
}
