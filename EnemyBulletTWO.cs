using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletTWO : MonoBehaviour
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
            other.GetComponent<PlayerHealth>().takeDamage((2 * manager.lvlCount));
            Destroy(this.gameObject);
        }
    }
}
