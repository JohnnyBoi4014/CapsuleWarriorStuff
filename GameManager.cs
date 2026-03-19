using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    public PlayerHealth player;
    public TextMeshProUGUI playerHP;
    public TextMeshProUGUI playerDEF;

    public TextMeshProUGUI enemyCounter;
    public RoomCheckScript rc;

    public int lvlCount = 1;
    
    // Start is called before the first frame update
    void Start()
    {
        lvlCount = 1;
    }

    // Update is called once per frame
    void Update()
    {
        playerHP.text = "HP: " + player.playerHP + " / " + player.playerMaxHP;
        playerDEF.text = "Def: " + player.playerShield + " / " + player.playerMaxShield;

        enemyCounter.text = "Enemies: " + rc.enemyCount;

        if (rc.enemyCount <= 0)
        {
            enemyCounter.gameObject.SetActive(false);
        }
        else
        {
            enemyCounter.gameObject.SetActive(true);
        }
    }
}
