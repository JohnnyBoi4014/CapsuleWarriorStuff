using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class RunnerEnemy : MonoBehaviour
{
    NavMeshAgent agentTrackerSmarter;
    public Transform target;

    public int enemyHP = 0;

    //public bool lockIn = false;

    public float ranSpeed = 10.0f;

    public RoomCheckScript rc;
    public RoomBoxScript rb;

    public GameManager manager;

    public bool singleCheck;

    // Start is called before the first frame update
    void Start()
    {
        //lockIn = false;
        agentTrackerSmarter = GetComponent<NavMeshAgent>();

        ranSpeed = Random.Range(2.0f, 6.51f);

        enemyHP = 10;

        singleCheck = true;
    }

    void Update()
    {
        DoSomethingSmart();
    }

    void DoSomethingSmart()
    {
        if (rb.isTHISroom)
        {

            if (singleCheck)
            {
                singleCheck = false;
                enemyHP = enemyHP * manager.lvlCount;
            }
            
            // slow and steady advance
            agentTrackerSmarter.speed = (ranSpeed * manager.lvlCount);
            agentTrackerSmarter.acceleration = (15 * manager.lvlCount);
            agentTrackerSmarter.angularSpeed = (1200 * manager.lvlCount);

            // go attack player
            Vector3 targetVector = target.transform.position;
            agentTrackerSmarter.SetDestination(targetVector);
        }
        else
        {
            agentTrackerSmarter.speed = 0;
            agentTrackerSmarter.acceleration = 1000;
        }

        if (enemyHP <= 0)
        {
            rc.enemyCount--;
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Player")
        {
            other.gameObject.GetComponent<PlayerHealth>().takeDamage((2*manager.lvlCount));
        }
    }

    public void damage(int a)
    {
        enemyHP -= a;
    }
}
