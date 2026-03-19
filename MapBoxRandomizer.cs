using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapBoxRandomizer : MonoBehaviour
{
    // Start is called before the first frame update

    public LocationScript location1;
    public LocationScript location2;
    public LocationScript location3;

    public GameObject player;

    public int ranGenerator = 1;
    void Start()
    {
        ranGenerator = Random.Range(1, 4);
        if (ranGenerator == 1)
        {
            player.transform.position = location1.gameObject.transform.position;
            location1.isUsed = true;
        }
        if (ranGenerator == 2)
        {
            player.transform.position = location2.gameObject.transform.position;
            location2.isUsed = true;
        }
        if (ranGenerator == 3)
        {
            player.transform.position = location3.gameObject.transform.position;
            location3.isUsed = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
