using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomBoxScript : MonoBehaviour
{

    public RoomCheckScript cs;

    public bool isDone;

    public bool isTHISroom;

    public PlayerHealth player;
    
    // Start is called before the first frame update
    void Start()
    {
        isDone = false;
        isTHISroom = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (isTHISroom == true && cs.enemyCount <= 0)
        {
            isDone = true;
            player.playerShield = player.playerMaxShield;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && isDone == false)
        {
            cs.enemyCount = 10;
            cs.isRoom = true;
            
            isTHISroom = true;
        }
        if (other.gameObject.tag == "PlayerBullet" && isTHISroom == false)
        {
            Destroy(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            cs.isRoom = false;

            isTHISroom = false;
        }
    }
}
