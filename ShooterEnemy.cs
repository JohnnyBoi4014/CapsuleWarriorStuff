using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ShooterEnemy : MonoBehaviour
{
    NavMeshAgent agentTrackerSmarter;
    public Transform target;
    public int enemyHealth = 10;
    public ShooterFire shootFire; // needs to be hooked up in Inspector

    public RoomCheckScript rc;
    public RoomBoxScript rb;

    public bool singleCheck;
    public GameManager manager;

    // Start is called before the first frame update
    void Start()
    {
        agentTrackerSmarter = GetComponent<NavMeshAgent>();
        singleCheck = true;
        enemyHealth = 10;
    }

    void Update()
    {

        if (rb.isTHISroom)
        {
            DoSomethingSmart();
        }

        if (enemyHealth <= 0)
        {
            rc.enemyCount--;
            Destroy(gameObject);
        }
    }

    void DoSomethingSmart()
    {
        if (singleCheck)
        {
            singleCheck = false;
            enemyHealth = enemyHealth * manager.lvlCount;
        }


        if (enemyHealth > 0)
        {
            // slow and steady advance
            agentTrackerSmarter.speed = 6f;

            shootFire.fireRate = 1f;

            // go attack player
            Vector3 targetVector = target.transform.position;
            agentTrackerSmarter.SetDestination(targetVector);
        }
        else
        {
            // we dead
            //SceneManager.LoadScene(2);
            Destroy(gameObject);
        }
    }
    public void damage(int a)
    {
        enemyHealth -= a;
    }
}
