using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;

public class CircleEnemy : MonoBehaviour
{
    NavMeshAgent agentTrackerSmarter;
    public Transform target;
    public int enemyHealth = 10;
    public ShooterFire shootFire; // needs to be hooked up in Inspector

    public RoomCheckScript rc;
    public RoomBoxScript rb;

    public bool singleCheck;
    public GameManager manager;

    public GameObject pointer;
    Rigidbody rigid;

    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody>();
        agentTrackerSmarter = GetComponent<NavMeshAgent>();
        singleCheck = true;
        enemyHealth = 10;
    }

    void Update()
    {

        transform.LookAt(pointer.transform.position);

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
            //enemyHealth = enemyHealth * manager.lvlCount;
        }

        agentTrackerSmarter.acceleration = 10000;
        agentTrackerSmarter.speed = 50f;


        if (agentTrackerSmarter.remainingDistance < 10)
        {
            transform.LookAt(pointer.transform.position);

            this.transform.Translate(0.1f,0f,-1f);
        }

        if (enemyHealth > 0)
        {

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
