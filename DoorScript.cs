using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorScript : MonoBehaviour
{

    public RoomCheckScript cs;
    // Start is called before the first frame update
    void Start()
    {
        transform.position = new Vector3(transform.position.x, -20, transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        if (cs.isRoom && cs.enemyCount > 0)
        {
            transform.position = new Vector3(transform.position.x, 0, transform.position.z);
        }
        else
        {
            transform.position = new Vector3(transform.position.x, -20, transform.position.z);
        }
    }
}
