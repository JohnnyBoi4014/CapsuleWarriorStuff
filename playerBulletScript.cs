using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerBulletScript : MonoBehaviour
{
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
        if (other.gameObject.tag == "enemy")
        {
            other.GetComponent<RunnerEnemy>().damage(5);
            Destroy(this.gameObject);
        }
        if (other.gameObject.tag == "shooterEnemy")
        {
            other.GetComponent<ShooterEnemy>().damage(5);
            Destroy(this.gameObject);
        }
        if (other.gameObject.tag == "mafia")
        {
            other.GetComponent<MafiaBoss>().damage(5);
            Destroy(this.gameObject);
        }
        if (other.gameObject.tag == "poisonEnemy")
        {
            other.GetComponent<PoisonEnemyScript>().damage(5);
            Destroy(this.gameObject);
        }
        if (other.gameObject.tag == "flyingEnemy")
        {
            other.GetComponent<CircleEnemy>().damage(5);
            Destroy(this.gameObject);
        }
        if (other.gameObject.tag == "Turret")
        {
            other.GetComponent<TurretScript>().damage(5);
            Destroy(this.gameObject);
        }
        if (other.gameObject.tag == "TurretMaker")
        {
            other.GetComponent<TurretMaker>().damage(5);
            Destroy(this.gameObject);
        }
    }
}
