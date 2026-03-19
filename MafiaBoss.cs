using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class MafiaBoss : MonoBehaviour
{
    NavMeshAgent agentTrackerSmarter;
    public Transform target;
    public int enemyHealth = 100;
    public MafiaBossFire bossFire; // needs to be hooked up in Inspector

    public RoomCheckScript rc;
    public BossBoxScript bb;

    public GameObject potionPrefab;

    // Start is called before the first frame update
    void Start()
    {
        agentTrackerSmarter = GetComponent<NavMeshAgent>();
    }

    void Update()
    {

        if (bb.isTHISroom)
        {
            DoSomethingSmart();
        }

        if (enemyHealth <= 0)
        {
            rc.enemyCount--;

            GameObject SpawnItem;
            SpawnItem = Instantiate(potionPrefab, new Vector3(this.transform.position.x + 1, this.transform.position.y + 5, this.transform.position.z), this.transform.rotation) as GameObject;

            Destroy(gameObject);
        }
    }

    void DoSomethingSmart()
    {
        if (enemyHealth > 0)
        {
            // slow and steady advance
            agentTrackerSmarter.speed = 6f;

            bossFire.fireRate = 0.50f;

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
