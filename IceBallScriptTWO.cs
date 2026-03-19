using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceBallScriptTWO : MonoBehaviour
{

    public GameManager manager;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            other.GetComponent<PlayerHealth>().takeDamage((5 * manager.lvlCount));

            other.GetComponent<FirstPersonMovement>().iceCount = 3;

            Destroy(this.gameObject);
        }
    }
}